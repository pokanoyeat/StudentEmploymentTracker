using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudentEmploymentTracker
{
    /// <summary>
    /// Форма авторизации (ПР №1.10). Работает в stub-режиме без подключения к БД.
    /// Учётные записи: admin/123, specialist/123, petrov/123
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetupPlaceholders();
            // Устанавливаем чёрный текст на кнопке "Войти"
            LoginButton.Foreground = Brushes.Black;
        }

        private void SetupPlaceholders()
        {
            // Placeholder для логина
            LoginBox.GotFocus += (s, e) =>
            {
                if (LoginBox.Text == "Логин")
                    LoginBox.Text = "";
            };
            LoginBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(LoginBox.Text))
                    LoginBox.Text = "Логин";
            };

            // Placeholder для пароля
            PasswordBox.GotFocus += (s, e) =>
            {
                if (PasswordBox.Password == "Пароль")
                    PasswordBox.Password = "";
            };
            PasswordBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(PasswordBox.Password))
                    PasswordBox.Password = "Пароль";
            };
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password.Trim();

            // Очистка от placeholder-ов
            if (login == "Логин") login = "";
            if (password == "Пароль") password = "";

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowStatus("⚠ Заполните логин и пароль!", Brushes.OrangeRed);
                return;
            }

            // Stub-авторизация (данные из nestrukturirovanie.xlsx)
            string? role = null;
            if (login == "admin" && password == "123")
                role = "admin";
            else if (login == "specialist" && password == "123")
                role = "specialist";
            else if (login == "petrov" && password == "123")
                role = "student";

            if (role != null)
            {
                ShowStatus($"✅ Вход выполнен!\nРоль: {role}", Brushes.Green);

                // Переход к главному окну
                var mainView = new Views.MainView(role);
                mainView.Show();
                this.Hide();
            }
            else
            {
                ShowStatus("❌ Неверный логин или пароль.", Brushes.Red);
            }
        }

        private void ShowStatus(string message, Brush color)
        {
            StatusText.Text = message;
            StatusText.Foreground = color;
        }
    }
}