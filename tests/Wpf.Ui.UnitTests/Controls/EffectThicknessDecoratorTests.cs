// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Runtime.ExceptionServices;
using System.Windows.Controls;
using System.Windows.Media;
using Wpf.Ui.Controls;

namespace Wpf.Ui.UnitTests.Controls;

public sealed class EffectThicknessDecoratorTests
{
    [Fact]
    public void VisualChildren_AreEmpty_WhenChildIsNull() =>
        RunSta(() =>
        {
            EffectThicknessDecorator decorator = new();

            VisualTreeHelper.GetChildrenCount(decorator).Should().Be(0);
            AssertOutOfRange(decorator, 0);
        });

    [Fact]
    public void VisualChildren_ContainOnlyChild_WhenChildIsSet() =>
        RunSta(() =>
        {
            Border child = new();
            EffectThicknessDecorator decorator = new() { Child = child };

            VisualTreeHelper.GetChildrenCount(decorator).Should().Be(1);
            VisualTreeHelper.GetChild(decorator, 0).Should().BeSameAs(child);
            AssertOutOfRange(decorator, 1);
        });

    [Fact]
    public void VisualChildren_AreEmpty_WhenChildIsCleared() =>
        RunSta(() =>
        {
            EffectThicknessDecorator decorator = new() { Child = new Border() };

            decorator.Child = null;

            VisualTreeHelper.GetChildrenCount(decorator).Should().Be(0);
            AssertOutOfRange(decorator, 0);
        });

    private static void AssertOutOfRange(EffectThicknessDecorator decorator, int index)
    {
        Action getChild = () => VisualTreeHelper.GetChild(decorator, index);

        getChild.Should().Throw<ArgumentOutOfRangeException>();
    }

    private static void RunSta(Action action)
    {
        Exception? exception = null;
        Thread thread = new(() =>
        {
            try
            {
                action();
            }
            catch (Exception caught)
            {
                exception = caught;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (exception is not null)
        {
            ExceptionDispatchInfo.Capture(exception).Throw();
        }
    }
}
