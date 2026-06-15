using System;
using Microsoft.Maui.Controls;

namespace zd4_Melekhova_Marina
{
    public partial class CurrencyRatesPage : ContentPage
    {
        // переменная для хранения имени пользователя
        private string userName = "";
        // переменная для хранения выбранной опции
        private string selectedOption = "";
        // текущее значение слайдера
        private double currentSliderValue = 50;
        // максимальное значение (лимит) в зависимости от опции
        private double maxLimit = 100;

        // конструктор
        public CurrencyRatesPage()
        {
            InitializeComponent();

            // устанавливаем сегодняшнюю дату в DatePicker
            datePicker.Date = DateTime.Now;

            // устанавливаем курс валют
            usdRateLabel.Text = "80.00 ₽";
            eurRateLabel.Text = "86.00 ₽";

            // подписываемся на события
            optionPicker.SelectedIndexChanged += OnOptionSelected;
            mainSlider.ValueChanged += OnSliderValueChanged;
        }

        // метод для получения имени пользователя из welcomepage
        public void SetUserName(string name)
        {
            userName = name;
            // отображаем username в заголовке
            this.Title = $"Курсы валют - {name}";
        }

        // обработчик выбора опции - меняем максимальный лимит слайдера
        private void OnOptionSelected(object sender, EventArgs e)
        {
            // проверяем, выбран ли элемент
            if (optionPicker.SelectedIndex != -1)
            {
                selectedOption = optionPicker.SelectedItem.ToString();

                // при выборе опции меняем максимальный лимит
                switch (selectedOption)
                {
                    case "Базовый":
                        maxLimit = 50;
                        break;
                    case "Расширенный":
                        maxLimit = 75;
                        break;
                    case "Профессиональный":
                        maxLimit = 100;
                        break;
                }

                // если текущее значение больше нового лимита, сбрасываем
                if (currentSliderValue > maxLimit)
                {
                    currentSliderValue = maxLimit;
                    mainSlider.Value = currentSliderValue;
                    sliderValueLabel.Text = currentSliderValue.ToString("F0");
                }

                // показываем текущий лимит
                sliderValueLabel.Text = $"{currentSliderValue:F0} (макс: {maxLimit:F0})";
            }
        }

        // обработчик изменения значения слайдера
        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            double newValue = e.NewValue;

            // проверяем, не превышает ли новое значение лимит
            if (newValue > maxLimit)
            {
                newValue = maxLimit;
                mainSlider.Value = maxLimit;
            }

            currentSliderValue = newValue;
            sliderValueLabel.Text = $"{currentSliderValue:F0} (макс: {maxLimit:F0})";
        }

        // обработчик нажатия на кнопку (для 3 варианта)
        private async void OnButtonClicked(object sender, EventArgs e)
        {
            // проверка: выбран ли элемент из списка
            if (string.IsNullOrEmpty(selectedOption) && optionPicker.SelectedIndex == -1)
            {
                await DisplayAlert("Ошибка", "Выберите опцию из списка DROPDOWN", "OK");
                return;
            }

            // получаем расшифровку для выбранной опции
            string optionDescription = GetOptionDescription(selectedOption);

            // для варианта 3: показать значение из выбранного списка 
            // с расшифровкой информации и передачей максимального значения из слайдера
            string result = $"Выбрано: {selectedOption}\n" +
                           $"{optionDescription}\n" +
                           $"Значение слайдера: {currentSliderValue:F0}\n" +
                           $"Максимальное значение (лимит): {maxLimit:F0}\n" +
                           $"Пользователь: {userName}";

            // выводим результат
            resultLabel.Text = result;

            // показываем всплывающее окно
            await DisplayAlert("Результат", result, "OK");
        }

        // метод для получения расшифровки опции
        private string GetOptionDescription(string option)
        {
            switch (option)
            {
                case "Базовый":
                    return "Расшифровка: Стандартный режим работы (лимит 50)";
                case "Расширенный":
                    return "Расшифровка: Расширенный режим работы (лимит 75)";
                case "Профессиональный":
                    return "Расшифровка: Профессиональный режим работы (лимит 100)";
                default:
                    return "Расшифровка: Режим не выбран";
            }
        }

        // обработчик изменения размера шрифта (LARGE/NORMAL/SMALL)
        private void OnSizeChanged(object sender, EventArgs e)
        {
            Button clicked = sender as Button;
            string size = clicked.Text;

            // меняем размер шрифта
            if (size == "LARGE")
            {
                resultLabel.FontSize = 20;
            }
            else if (size == "NORMAL")
            {
                resultLabel.FontSize = 16;
            }
            else if (size == "SMALL")
            {
                resultLabel.FontSize = 12;
            }
        }
    }
}