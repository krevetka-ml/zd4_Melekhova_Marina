using Microsoft.Maui.Controls;
using zd4_Melekhova_Marina;

namespace zd4_Melekhova_Marina
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }
        // создаём окно приложения
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // первая страница - приветствие
            var welcomePage = new WelcomePage();
            // оборачиваем для навигации
            var navigationPage = new NavigationPage(welcomePage);
            return new Window(navigationPage);
        }
    }
}