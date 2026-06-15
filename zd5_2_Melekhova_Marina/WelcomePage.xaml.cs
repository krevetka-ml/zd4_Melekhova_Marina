using System;
using Microsoft.Maui.Controls;

namespace zd4_Melekhova_Marina
{
    public partial class WelcomePage : ContentPage
    {
        // конструктор
        public WelcomePage()
        {
            InitializeComponent();
        }

        // обработчик нажатия на кнопку sign in
        private async void OnSignInClicked(object sender, EventArgs e)
        {
            // скрываем прошлое сообщение об ошибке
            errorLabel.IsVisible = false;
            errorLabel.Text = "";

            // проверка: поле имени пользователя не должно быть пустым
            if (string.IsNullOrWhiteSpace(usernameEntry.Text))
            {
                errorLabel.Text = "Введите имя пользователя";
                errorLabel.IsVisible = true;
                return;
            }

            // проверка: поле пароля не должно быть пустым
            if (string.IsNullOrWhiteSpace(passwordEntry.Text))
            {
                errorLabel.Text = "Введите пароль";
                errorLabel.IsVisible = true;
                return;
            }

            // сохраняем имя пользователя для передачи на другие страницы
            string userName = usernameEntry.Text;

            // если чекбокс remember me отмечен, показываем сообщение
            if (rememberCheckBox.IsChecked == true)
            {
                await DisplayAlert("Remember me", "Ваши данные сохранены", "OK");
            }

            // диалог подтверждения входа
            bool isConfirmed = await DisplayAlert(
                "Добро пожаловать",
                $"Привет, {userName}!",
                "Продолжить",
                "Отмена"
            );

            // если пользователь подтвердил вход
            if (isConfirmed)
            {
                // создаём страницу с вкладками
                var tabbedPage = new TabbedPage();

                // создаём страницу калькулятора и передаём имя пользователя
                var calculatorPage = new CreditCalculatorPage();
                calculatorPage.SetUserName(userName);

                // создаём страницу курсов валют и передаём имя пользователя
                var currencyPage = new CurrencyRatesPage();
                currencyPage.SetUserName(userName);

                // добавляем страницы в TabbedPage
                tabbedPage.Children.Add(calculatorPage);
                tabbedPage.Children.Add(currencyPage);

                // переход на главный экран с вкладками
                await Navigation.PushAsync(tabbedPage);
            }
        }

        // обработчик нажатия на ссылку i forgot
        private async void OnForgotTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Напоминание", "Свяжитесь с администратором", "OK");
        }
    }
}