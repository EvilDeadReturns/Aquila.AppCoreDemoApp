using DemoApp.Pages;
namespace DemoApp
{
    public partial class App : Application
    {
        //public App()
        //{
        //    InitializeComponent();
        //    //MainPage = loadingPage;
        //}
        public App(LoadingPage loadingPage)
        {
            InitializeComponent();
            MainPage = loadingPage;
        }
        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new AppShell());
        //}
    }
}