// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Wpf.Ui.Controls;

namespace Wpf.Ui.UnitTests.Controls;

public class DropDownButtonTests
{
    [Fact]
    public void Click_KeepsPlacementSetOnFlyout() =>
        RunSta(() =>
        {
            var menu = new NeverOpenContextMenu { Placement = PlacementMode.Top };
            var button = new DropDownButton { Flyout = menu };

            Click(button);

            Assert.Equal(PlacementMode.Top, menu.Placement);
        });

    [Fact]
    public void Click_KeepsPlacementSetByFlyoutStyle() =>
        RunSta(() =>
        {
            var style = new Style(typeof(ContextMenu));
            style.Setters.Add(new Setter(ContextMenu.PlacementProperty, PlacementMode.Right));
            var menu = new NeverOpenContextMenu { Style = style };
            var button = new DropDownButton { Flyout = menu };

            Click(button);

            Assert.Equal(PlacementMode.Right, menu.Placement);
        });

    [Fact]
    public void Click_PlacesFlyoutAtBottomByDefault() =>
        RunSta(() =>
        {
            var menu = new NeverOpenContextMenu();
            var button = new DropDownButton { Flyout = menu };

            Click(button);
            Click(button);

            Assert.Equal(PlacementMode.Bottom, menu.Placement);
            Assert.Same(button, menu.PlacementTarget);
        });

    private static void Click(UIElement element) =>
        element.RaiseEvent(
            new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
            {
                RoutedEvent = UIElement.PreviewMouseLeftButtonUpEvent,
            }
        );

    private static void RunSta(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                error = e;
            }
            finally
            {
                System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error != null)
        {
            ExceptionDispatchInfo.Capture(error).Throw();
        }
    }

    // Keeps the tests from opening a real popup window
    private sealed class NeverOpenContextMenu : ContextMenu
    {
        static NeverOpenContextMenu() =>
            IsOpenProperty.OverrideMetadata(
                typeof(NeverOpenContextMenu),
                new FrameworkPropertyMetadata(false, null, (_, _) => false)
            );
    }
}
