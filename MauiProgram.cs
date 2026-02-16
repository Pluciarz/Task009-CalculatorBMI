using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

namespace Kalkulator_BMI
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
                }).UseMauiCommunityToolkit();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<Views.ResultsPage>();
            builder.Services.AddTransient<Views.SettingsPage>();
            builder.Services.AddTransient<ViewModels.CalculatorViewModel>();

            Routing.RegisterRoute("result", typeof(Views.ResultsPage));

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
