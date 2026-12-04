// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Windows.Markup;
using Wpf.Ui.Appearance;

namespace Wpf.Ui.Markup;

/// <summary>
/// Loads the requested theme dictionary for a XAML resource collection.
/// </summary>
[MarkupExtensionReturnType(typeof(ThemesDictionary))]
public class ThemeDictionaryExtension : MarkupExtension
{
    /// <summary>Gets or sets the theme to load.</summary>
    public ApplicationTheme Theme { get; set; } = ApplicationTheme.Light;

    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        // XAML sets Theme before creating the dictionary, so only the selected theme is loaded.
        return new ThemesDictionary(Theme);
    }
}
