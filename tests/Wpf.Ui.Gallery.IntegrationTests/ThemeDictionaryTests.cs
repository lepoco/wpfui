// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Wpf.Ui.Appearance;

namespace Wpf.Ui.Gallery.IntegrationTests;

public sealed class ThemeDictionaryTests
{
    [Fact]
    public Task GalleryTheme_ShouldReuseTheCurrentDictionaryAndStillAllowThemeChanges()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var app = new App();
                app.InitializeComponent();

                ResourceDictionary original = app.Resources.MergedDictionaries[0];
                var originalBackground = Assert.IsType<SolidColorBrush>(app.Resources["ApplicationBackgroundBrush"]);
                Assert.EndsWith("/Light.xaml", original.Source.AbsoluteUri);

                ApplicationThemeManager.Apply(ApplicationTheme.Light, updateAccent: false);
                Assert.Same(original, app.Resources.MergedDictionaries[0]);

                ApplicationThemeManager.Apply(ApplicationTheme.Dark, updateAccent: false);
                var darkBackground = Assert.IsType<SolidColorBrush>(app.Resources["ApplicationBackgroundBrush"]);
                Assert.NotEqual(originalBackground.Color, darkBackground.Color);

                ApplicationThemeManager.Apply(ApplicationTheme.Light, updateAccent: false);
                var lightBackground = Assert.IsType<SolidColorBrush>(app.Resources["ApplicationBackgroundBrush"]);
                Assert.Equal(originalBackground.Color, lightBackground.Color);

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
        thread.Start();

        return completion.Task;
    }
}
