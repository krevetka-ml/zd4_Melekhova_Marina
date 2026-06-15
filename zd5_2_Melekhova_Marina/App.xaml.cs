using Microsoft.Maui.Controls;

namespace zd4_Melekhova_Marina
{
    public partial class App : Application
    {
        // конструктор приложения
        public App()
        {
            InitializeComponent();
        }

        // создание главного окна приложения
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // создаём страницу приветствия
            var welcomePage = new WelcomePage();
            // оборачиваем в навигацию для возможности перехода назад
            var navigationPage = new NavigationPage(welcomePage);
            return new Window(navigationPage);
        }
    }
}