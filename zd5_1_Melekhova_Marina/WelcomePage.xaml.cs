using System;
using Microsoft.Maui.Controls;

namespace zd4_Melekhova_Marina
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            // скрываем прошлую ошибку
            errorLabel.IsVisible = false;
            errorLabel.Text = "";

            // проверка: пустое имя
            if (string.IsNullOrWhiteSpace(usernameEntry.Text))
            {
                errorLabel.Text = "Введите имя пользователя";
                errorLabel.IsVisible = true;
                return;
            }

            // проверка: пустой пароль
            if (string.IsNullOrWhiteSpace(passwordEntry.Text))
            {
                errorLabel.Text = "Введите пароль";
                errorLabel.IsVisible = true;
                return;
            }

            // сохраняем username
            string userName = usernameEntry.Text;

            // если чекбокс отмечен
            if (rememberCheckBox.IsChecked == true)
            {
                await DisplayAlert("Remember me", "Ваши данные сохранены", "OK");
            }

            // подтверждение входа
            bool isConfirmed = await DisplayAlert(
                "Добро пожаловать",
                $"Привет, {userName}!",
                "Продолжить",
                "Отмена"
            );

            if (isConfirmed)
            {
                // создаём страницу с вкладками
                var tabbedPage = new TabbedPage();

                // создаём калькулятор и передаём username
                var calculatorPage = new CreditCalculatorPage();
                calculatorPage.SetUserName(userName);

                // создаём страницу курсов и передаём username
                var currencyPage = new CurrencyRatesPage();
                currencyPage.SetUserName(userName);

                tabbedPage.Children.Add(calculatorPage);
                tabbedPage.Children.Add(currencyPage);

                // переход на главный экран
                await Navigation.PushAsync(tabbedPage);
            }
        }

        private async void OnForgotTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Напоминание", "Свяжитесь с администратором", "OK");
        }
    }
}