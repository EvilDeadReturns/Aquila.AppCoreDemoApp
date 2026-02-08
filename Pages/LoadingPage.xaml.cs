using DemoApp.ViewModels;
using Microsoft.Maui.Controls;

namespace DemoApp.Pages;

public partial class LoadingPage : ContentPage
{
    private readonly BillingPage _billingPage;

    public LoadingPage(BillingPage billingPage)
    {
        InitializeComponent();
        _billingPage = billingPage;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 🔹 Wait a small delay to simulate loading / preloading
        await Task.Delay(500); // optional: simulate splash

        // 🔹 Navigate to BillingPage after "preloading"
        Application.Current.MainPage = new NavigationPage(_billingPage);
    }
}
