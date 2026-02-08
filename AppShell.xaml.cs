using DemoApp.Pages;
namespace DemoApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(BillingPage), typeof(BillingPage));
            Routing.RegisterRoute(nameof(LoadingPage), typeof(LoadingPage));

        }
    }
}
