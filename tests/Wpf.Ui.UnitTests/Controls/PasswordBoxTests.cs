// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Data;
using System.Windows.Threading;
using UiPasswordBox = Wpf.Ui.Controls.PasswordBox;

namespace Wpf.Ui.UnitTests.Controls;

public class PasswordBoxTests
{
    [Fact]
    public void Password_SetFromCode_WhenRevealed_UpdatesTextAndPreservesPassword() =>
        RunSta(() =>
        {
            var passwordBox = new UiPasswordBox { Password = "secret" };
            passwordBox.TemplateButtonCommand.Execute("reveal");

            Assert.True(passwordBox.IsPasswordRevealed);
            Assert.Equal("secret", passwordBox.Text);

            int passwordChangedCount = 0;
            passwordBox.PasswordChanged += (_, _) => passwordChangedCount++;

            passwordBox.Password = string.Empty;

            Assert.Equal(string.Empty, passwordBox.Password);
            Assert.Equal(string.Empty, passwordBox.Text);
            Assert.Equal(0, passwordBox.CaretIndex);
            Assert.True(passwordBox.CurrentPlaceholderEnabled);
            Assert.Equal(1, passwordChangedCount);

            passwordBox.Password = "new-secret";

            Assert.Equal("new-secret", passwordBox.Password);
            Assert.Equal("new-secret", passwordBox.Text);
            Assert.Equal("new-secret".Length, passwordBox.CaretIndex);
            Assert.False(passwordBox.CurrentPlaceholderEnabled);
            Assert.Equal(2, passwordChangedCount);
        });

    [Fact]
    public void Password_UpdatedFromTwoWayBinding_WhenRevealed_UpdatesControlAndKeepsSourceInSync() =>
        RunSta(() =>
        {
            var viewModel = new PasswordViewModel { Password = "hunter2" };
            var passwordBox = new UiPasswordBox();
            passwordBox.SetBinding(
                UiPasswordBox.PasswordProperty,
                new Binding(nameof(PasswordViewModel.Password))
                {
                    Source = viewModel,
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                }
            );

            passwordBox.TemplateButtonCommand.Execute("reveal");

            Assert.True(passwordBox.IsPasswordRevealed);
            Assert.Equal("hunter2", passwordBox.Text);
            Assert.Equal("hunter2", passwordBox.Password);

            viewModel.Password = string.Empty;

            Assert.Equal(string.Empty, viewModel.Password);
            Assert.Equal(string.Empty, passwordBox.Password);
            Assert.Equal(string.Empty, passwordBox.Text);

            viewModel.Password = "updated";

            Assert.Equal("updated", viewModel.Password);
            Assert.Equal("updated", passwordBox.Password);
            Assert.Equal("updated", passwordBox.Text);
        });

    [Fact]
    public void Text_EditedWhileRevealed_UpdatesPasswordAndTwoWayBindingSource() =>
        RunSta(() =>
        {
            var viewModel = new PasswordViewModel();
            var passwordBox = new UiPasswordBox();
            passwordBox.SetBinding(
                UiPasswordBox.PasswordProperty,
                new Binding(nameof(PasswordViewModel.Password))
                {
                    Source = viewModel,
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                }
            );

            passwordBox.TemplateButtonCommand.Execute("reveal");
            Assert.True(passwordBox.IsPasswordRevealed);

            int passwordChangedCount = 0;
            passwordBox.PasswordChanged += (_, _) => passwordChangedCount++;

            passwordBox.Text = "typed-secret";

            Assert.Equal("typed-secret", passwordBox.Password);
            Assert.Equal("typed-secret", viewModel.Password);
            Assert.Equal(1, passwordChangedCount);

            passwordBox.TemplateButtonCommand.Execute("clear");

            Assert.Equal(string.Empty, passwordBox.Text);
            Assert.Equal(string.Empty, passwordBox.Password);
            Assert.Equal(string.Empty, viewModel.Password);
            Assert.Equal(2, passwordChangedCount);
        });

    [Fact]
    public void Password_SetToNull_WhenRevealed_ClearsTextWithoutThrowing() =>
        RunSta(() =>
        {
            var passwordBox = new UiPasswordBox { Password = "secret" };
            passwordBox.TemplateButtonCommand.Execute("reveal");

            Assert.True(passwordBox.IsPasswordRevealed);
            Assert.Equal("secret", passwordBox.Text);

            passwordBox.Password = null!;

            Assert.Equal(string.Empty, passwordBox.Text);
            Assert.Equal(0, passwordBox.CaretIndex);
        });

    [Fact]
    public void Password_SetFromCode_WhenHidden_MasksTextAndTogglesReveal() =>
        RunSta(() =>
        {
            var passwordBox = new UiPasswordBox { Password = "secret" };

            Assert.False(passwordBox.IsPasswordRevealed);
            Assert.Equal("secret", passwordBox.Password);
            Assert.Equal("******", passwordBox.Text);

            passwordBox.Password = string.Empty;

            Assert.Equal(string.Empty, passwordBox.Password);
            Assert.Equal(string.Empty, passwordBox.Text);

            passwordBox.Password = "abc";
            Assert.Equal("***", passwordBox.Text);

            passwordBox.TemplateButtonCommand.Execute("reveal");
            Assert.True(passwordBox.IsPasswordRevealed);
            Assert.Equal("abc", passwordBox.Text);

            passwordBox.TemplateButtonCommand.Execute("reveal");
            Assert.False(passwordBox.IsPasswordRevealed);
            Assert.Equal("***", passwordBox.Text);
        });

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
                Dispatcher.CurrentDispatcher.InvokeShutdown();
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

    private sealed class PasswordViewModel : INotifyPropertyChanged
    {
        private string _password = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Password
        {
            get => _password;
            set
            {
                if (_password == value)
                {
                    return;
                }

                _password = value;
                OnPropertyChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
