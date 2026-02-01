using Premios.Views;

namespace Premios
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new ConfiguracionPage());
        }
    }
}