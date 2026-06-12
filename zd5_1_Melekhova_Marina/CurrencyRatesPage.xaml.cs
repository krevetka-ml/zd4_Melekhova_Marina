using System;
using Microsoft.Maui.Controls;

namespace zd4_Melekhova_Marina
{
    public partial class CurrencyRatesPage : ContentPage
    {
        public CurrencyRatesPage()
        {
            InitializeComponent();
            // Устанавливаем сегодняшнюю дату в DatePicker
            datePicker.Date = DateTime.Now;
        }
        // метод для получения имени пользователя из welcomepage
        public void SetUserName(string name)
        {
            // отображаем username в заголовке (как в калькуляторе)
            this.Title = $"Курсы валют - {name}";
        }
    }
}