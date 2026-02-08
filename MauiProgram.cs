using Microsoft.Extensions.Logging;
using Aquila.AppCore.Core;
using Aquila.AppCore.Services;
using DemoApp.ViewModels;   
using DemoApp.Pages;    
namespace DemoApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            // 🔹 AppCore registrations
            builder.Services.AddSingleton<IDataStore, DataStoreService>();
            builder.Services.AddSingleton<IPreloader, PreloaderService>();
            builder.Services.AddSingleton<IStateManager, StateManagerService>();

            // 🔹 ViewModels
            builder.Services.AddSingleton<LoadingPage>();
            builder.Services.AddTransient<LoadingViewModel>();
            builder.Services.AddTransient<BillingPage>();
            builder.Services.AddTransient<BillingViewModel>();
            builder.Services.AddSingleton<App>();



#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
