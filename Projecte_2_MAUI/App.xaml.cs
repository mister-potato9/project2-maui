using Microsoft.Extensions.DependencyInjection;

namespace Projecte_2_MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            Application.Current.UserAppTheme = AppTheme.Light;
            Preferences.Default.Set("ApiUrl", "https://project2.cupcakehy.com/api/");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}