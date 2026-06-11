using System;
using Microsoft.Maui.Controls;

namespace zd4_Melekhova_Marina
{
    public partial class CreditCalculatorPage : ContentPage
    {
        public CreditCalculatorPage()
        {
            InitializeComponent();

            // Когда ползунок двигается
            rateSlider.ValueChanged += OnSliderValueChanged;

            // Когда кнопку нажали
            calcButton.Clicked += OnCalculateClicked;
        }

        // Двигаем ползунок
        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            rateLabel.Text = e.NewValue.ToString("F1") + "%";
        }

        // Кнопку "Рассчитать"
        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // Проверяем сумму
            if (string.IsNullOrEmpty(sumEntry.Text) ||
                !double.TryParse(sumEntry.Text, out double sum) || sum <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректную сумму кредита", "OK");
                return;
            }

            // Проверяем срок
            if (string.IsNullOrEmpty(termEntry.Text) ||
                !int.TryParse(termEntry.Text, out int months) || months <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректный срок (месяцев)", "OK");
                return;
            }

            // Проверяем, выбран ли тип платежа 
            string paymentType = paymentTypePicker.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(paymentType))
            {
                await DisplayAlert("Ошибка", "Выберите вид платежа", "OK");
                return;
            }

            // РАСЧЁТ 
            double ratePercent = rateSlider.Value; // Годовая процентная ставка
            double monthlyRate = ratePercent / 100 / 12; // Переводим в месячную ставку

            double totalPayment = 0;   // Сколько всего заплатим
            double overpayment = 0;    // Сколько переплатим

            // АННУИТЕТНЫЙ ПЛАТЁЖ
            if (paymentType == "Аннуитетный")
            {
                if (monthlyRate == 0)  // Если ставка 0%
                {
                    double monthlyPayment = sum / months;   // Платёж = сумма / срок
                    monthlyPaymentLabel.Text = monthlyPayment.ToString("N2") + " ₽";
                    totalPayment = sum;
                    overpayment = 0;
                }
                else
                {
                    // Формула аннуитетного платежа
                    double annuity = monthlyRate * Math.Pow(1 + monthlyRate, months) /
                                    (Math.Pow(1 + monthlyRate, months) - 1);
                    double monthlyPayment = sum * annuity;
                    monthlyPaymentLabel.Text = monthlyPayment.ToString("N2") + " ₽";
                    totalPayment = monthlyPayment * months;
                    overpayment = totalPayment - sum;
                }
            }
            // ДИФФЕРЕНЦИРОВАННЫЙ ПЛАТЁЖ
            else
            {
                // Для дифференцированного — показываем прочерк
                monthlyPaymentLabel.Text = "—";

                double mainDebtPart = sum / months;
                totalPayment = 0;
                double remainingDebt = sum;

                // Считаем платёж за каждый месяц
                for (int i = 1; i <= months; i++)
                {
                    double percentPart = remainingDebt * monthlyRate;
                    totalPayment += mainDebtPart + percentPart;
                    remainingDebt -= mainDebtPart;
                }
                overpayment = totalPayment - sum;
            }

            // Показываем результаты на экране (N2 = 2 знака после запятой)
            totalPaymentLabel.Text = totalPayment.ToString("N2") + " ₽";
            overpaymentLabel.Text = overpayment.ToString("N2") + " ₽";
        }
    }
}