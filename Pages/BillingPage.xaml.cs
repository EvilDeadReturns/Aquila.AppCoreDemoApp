using Aquila.AppCore.Core;
using DemoApp.ViewModels;
namespace DemoApp.Pages;

public partial class BillingPage : ContentPage
{
    public BillingPage(BillingViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm; // DI injected ViewModel
    }
}