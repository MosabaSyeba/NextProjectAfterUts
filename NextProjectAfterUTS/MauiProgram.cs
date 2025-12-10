using Microsoft.Extensions.Logging;
using NextProjectAfterUTS.Services;
using NextProjectAfterUTS.Shared.Services;
using Microsoft.Extensions.DependencyInjection; 
using System; 

namespace NextProjectAfterUTS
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
                });

            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            builder.Services.AddHttpClient("API", client =>
            {
                client.BaseAddress = new Uri("http://10.0.2.2:5219/");
            });


            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}