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
    }
}