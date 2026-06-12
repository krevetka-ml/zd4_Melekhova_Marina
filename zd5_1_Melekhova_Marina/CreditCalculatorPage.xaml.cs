using System;
using Microsoft.Maui.Controls;

namespace zd4_Melekhova_Marina
{
    public partial class CreditCalculatorPage : ContentPage
    {
        // переменная для хранения имени пользователя
        private string userName = "";

        public CreditCalculatorPage()
        {
            InitializeComponent();

            // подписываемся на события
            rateSlider.ValueChanged += OnSliderValueChanged;
            calcButton.Clicked += OnCalculateClicked;
        }

        // вызывается из welcomepage для передачи имени
        public void SetUserName(string name)
        {
            userName = name;
            // отображаем username в заголовке
            this.Title = $"Кредитный калькулятор - {userName}";
        }

        // движение ползунка
        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            rateLabel.Text = e.NewValue.ToString("F1") + "%";
        }

        // нажатие на кнопку рассчитать
        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // проверка суммы
            if (string.IsNullOrWhiteSpace(sumEntry.Text) ||
                !double.TryParse(sumEntry.Text, out double sum) || sum <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректную сумму кредита", "OK");
                return;
            }

            // проверка срока
            if (string.IsNullOrWhiteSpace(termEntry.Text) ||
                !int.TryParse(termEntry.Text, out int months) || months <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректный срок кредита", "OK");
                return;
            }

            // проверка типа платежа
            string paymentType = paymentTypePicker.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(paymentType))
            {
                await DisplayAlert("Ошибка", "Выберите вид платежа", "OK");
                return;
            }

            // расчёт месячной ставки
            double ratePercent = rateSlider.Value;
            double monthlyRate = ratePercent / 100 / 12;

            double totalPayment;
            double overpayment;

            // аннуитетный платёж
            if (paymentType == "Аннуитетный")
            {
                // если ставка 0%
                if (monthlyRate == 0)
                {
                    double monthlyPayment = sum / months;
                    monthlyPaymentLabel.Text = monthlyPayment.ToString("N2") + " руб.";
                    totalPayment = sum;
                    overpayment = 0;
                }
                else
                {
                    // формула аннуитетного платежа
                    double annuity = monthlyRate * Math.Pow(1 + monthlyRate, months) /
                                    (Math.Pow(1 + monthlyRate, months) - 1);
                    double monthlyPayment = sum * annuity;
                    monthlyPaymentLabel.Text = monthlyPayment.ToString("N2") + " руб.";
                    totalPayment = monthlyPayment * months;
                    overpayment = totalPayment - sum;
                }
            }
            // дифференцированный платёж
            else
            {
                monthlyPaymentLabel.Text = "Платёж меняется каждый месяц";
                double mainDebtPart = sum / months;
                totalPayment = 0;
                double remainingDebt = sum;

                for (int i = 1; i <= months; i++)
                {
                    double percentPart = remainingDebt * monthlyRate;
                    totalPayment += mainDebtPart + percentPart;
                    remainingDebt -= mainDebtPart;
                }
                overpayment = totalPayment - sum;
            }

            // вывод результатов
            totalPaymentLabel.Text = totalPayment.ToString("N2") + " руб.";
            overpaymentLabel.Text = overpayment.ToString("N2") + " руб.";
        }
    }
}