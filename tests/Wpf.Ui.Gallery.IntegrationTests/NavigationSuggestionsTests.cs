// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using Wpf.Ui.Gallery.ViewModels.Windows;

namespace Wpf.Ui.Gallery.IntegrationTests;

public sealed class NavigationSuggestionsTests
{
    [Fact]
    public Task GalleryMenuSources_ShouldIncludeNestedAndFooterSuggestions()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var viewModel = App.GetRequiredService<MainWindowViewModel>();
                var searchBox = new Wpf.Ui.Controls.AutoSuggestBox();
                var navigationView = new Wpf.Ui.Controls.NavigationView { AutoSuggestBox = searchBox };
                navigationView.MenuItemsSource = viewModel.MenuItems;
                navigationView.FooterMenuItemsSource = viewModel.FooterMenuItems;

                Assert.Contains("NumberBox", searchBox.OriginalItemsSource.Cast<string>());
                Assert.Contains("Settings", searchBox.OriginalItemsSource.Cast<string>());

                completion.SetResult();
            }
            catch (Exception exception)
            {
                completion.SetException(exception);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        return completion.Task;
    }
}
