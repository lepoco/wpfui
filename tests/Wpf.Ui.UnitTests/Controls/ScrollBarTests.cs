// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using DynamicScrollBar = Wpf.Ui.Controls.DynamicScrollBar;

namespace Wpf.Ui.UnitTests.Controls;

public class ScrollBarTests
{
    [Theory]
    [InlineData(false, Orientation.Vertical)]
    [InlineData(false, Orientation.Horizontal)]
    [InlineData(true, Orientation.Vertical)]
    [InlineData(true, Orientation.Horizontal)]
    public Task HoverAt125Percent_KeepsThumbCenteredOnBothArrows(bool dynamicBar, Orientation orientation)
    {
        TaskCompletionSource completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Thread thread = new(() =>
        {
            try
            {
                CheckAlignment(dynamicBar ? new DynamicScrollBar() : new ScrollBar(), orientation);
                completion.SetResult();
            }
            catch (Exception exception)
            {
                completion.SetException(exception);
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        return completion.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
    }

    private static void CheckAlignment(ScrollBar bar, Orientation orientation)
    {
        string name = bar.GetType().Name;
        ResourceDictionary resources = new()
        {
            Source = new Uri($"pack://application:,,,/Wpf.Ui;component/Controls/{name}/{name}.xaml"),
        };
        bar.Resources["ScrollBarThumbFill"] = Brushes.Black;
        bar.Resources["ScrollBarButtonArrowForeground"] = Brushes.Black;
        bar.UseLayoutRounding = true;
        bar.Style = (Style)resources[bar.GetType()];
        bar.Orientation = orientation;
        bar.Maximum = 100;
        bar.ViewportSize = 50;
        bool vertical = orientation == Orientation.Vertical;
        Size size = vertical ? new Size(14, 160) : new Size(160, 14);
        bar.ApplyTemplate();
        VisualTreeHelper.SetRootDpi(bar, new DpiScale(1.25, 1.25));
        Layout();
        Track track = (Track)bar.Template.FindName("PART_Track", bar);
        track.Opacity = 1; // Keep the dynamic thumb visible without starting the interaction timer.
        (double start, double end) = Bounds(track.Thumb);

        Trigger hover = bar
            .Template.Triggers.OfType<Trigger>()
            .Single(t => t.Property == UIElement.IsMouseOverProperty);
        Storyboard storyboard = hover.EnterActions.OfType<BeginStoryboard>().Single().Storyboard;
        storyboard.Begin(bar, bar.Template, true);
        storyboard.SeekAlignedToLastTick(bar, TimeSpan.FromSeconds(1), TimeSeekOrigin.BeginTime);
        Layout();

        (double expandedStart, double expandedEnd) = Bounds(track.Thumb);
        Assert.True(expandedEnd - expandedStart > end - start);
        Assert.Equal((start + end) / 2, (expandedStart + expandedEnd) / 2, 5);

        foreach (string direction in vertical ? new[] { "Up", "Down" } : new[] { "Left", "Right" })
        {
            RepeatButton button = (RepeatButton)bar.Template.FindName("PART_ButtonScroll" + direction, bar);
            (double arrowStart, double arrowEnd) = Bounds(button);
            Assert.Equal(expandedStart, arrowStart, 5);
            Assert.Equal(expandedEnd, arrowEnd, 5);
        }

        void Layout()
        {
            bar.Measure(size);
            bar.Arrange(new Rect(size));
            bar.UpdateLayout();
        }

        (double, double) Bounds(FrameworkElement element)
        {
            Rect ink = VisualTreeHelper.GetDescendantBounds(element);
            Assert.False(ink.IsEmpty);
            Rect bounds = element.TransformToAncestor(bar).TransformBounds(ink);
            return vertical ? (bounds.Left, bounds.Right) : (bounds.Top, bounds.Bottom);
        }
    }
}
