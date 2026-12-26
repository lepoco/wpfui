// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Runtime.ExceptionServices;
using System.Threading;
using Wpf.Ui.Controls;

namespace Wpf.Ui.UnitTests.Controls;

public class BreadcrumbBarTests
{
    [Fact]
    public void Loaded_DoesNotThrow_WhenContainersAreNotGenerated() =>
        RunSta(() =>
        {
            BreadcrumbBar breadcrumbBar = new() { Visibility = Visibility.Collapsed };
            breadcrumbBar.Items.Add("Home");
            breadcrumbBar.Items.Add("Documents");

            Assert.Equal(2, breadcrumbBar.ItemContainerGenerator.Items.Count);
            Assert.Null(breadcrumbBar.ItemContainerGenerator.ContainerFromItem("Documents"));

            breadcrumbBar.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        });

    [Fact]
    public void LastItem_IsMarkedLast_WhenContainersAreGenerated() =>
        RunSta(() =>
        {
            BreadcrumbBar breadcrumbBar = CreateBar();
            breadcrumbBar.Items.Add("Home");
            breadcrumbBar.Items.Add("Documents");

            Window window = new()
            {
                Content = breadcrumbBar,
                Width = 480,
                Height = 160,
                ShowInTaskbar = false,
                ShowActivated = false,
                WindowStyle = WindowStyle.ToolWindow,
            };

            try
            {
                window.Show();
                window.UpdateLayout();

                BreadcrumbBarItem firstItem = Assert.IsType<BreadcrumbBarItem>(
                    breadcrumbBar.ItemContainerGenerator.ContainerFromItem("Home")
                );
                BreadcrumbBarItem lastItem = Assert.IsType<BreadcrumbBarItem>(
                    breadcrumbBar.ItemContainerGenerator.ContainerFromItem("Documents")
                );

                Assert.False(firstItem.IsLast);
                Assert.True(lastItem.IsLast);
            }
            finally
            {
                window.Close();
            }
        });

    private static BreadcrumbBar CreateBar()
    {
        BreadcrumbBar breadcrumbBar = new();
        breadcrumbBar.Resources.MergedDictionaries.Add(
            new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/Wpf.Ui;component/Resources/Theme/Light.xaml"),
            }
        );
        breadcrumbBar.Resources.MergedDictionaries.Add(
            new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/Wpf.Ui;component/Resources/Wpf.Ui.xaml"),
            }
        );
        return breadcrumbBar;
    }

    private static void RunSta(Action action)
    {
        Exception? error = null;
        Thread thread = new(() =>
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
}
