using Microsoft.Extensions.Logging;
using Shaunebu.MAUI.LocalizationManager.Client.Resources.Localization;
using Shaunebu.MAUI.LocalizationManager.Extensions;

namespace Shaunebu.MAUI.LocalizationManager.Client
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                 .UseLocalizationResourceManager(settings =>
                 {
                     settings.AddResource(AppResources.ResourceManager);
                     settings.RestoreLatestCulture(true);
                 })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
