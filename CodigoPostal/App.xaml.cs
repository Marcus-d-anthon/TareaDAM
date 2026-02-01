using CodigoPostal.Views;

namespace CodigoPostal
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new CodigoPostalPage());
        }
    }
}