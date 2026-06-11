using Microsoft.Maui.Controls;
using zd4_Melekhova_Marina;

namespace zd4_Melekhova_Marina
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Создаём контейнер с вкладками
            var tabbedPage = new TabbedPage();

            // Добавляем первую вкладку "Кредитный калькулятор"
            tabbedPage.Children.Add(new CreditCalculatorPage() { Title = "Кредитный калькулятор" });

            // Добавляем вторую вкладку "Курсы валют"
            tabbedPage.Children.Add(new CurrencyRatesPage() { Title = "Курсы валют" });

            // Показываем наше окно с вкладками на экране
            MainPage = tabbedPage;
        }
    }
}