using Microsoft.Extensions.Logging;
using TheSnake.Controls;
using TheSnake.Platforms.Android;
using TheSnake.Services;

namespace TheSnake;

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
            })
            .ConfigureMauiHandlers(handlers => handlers.AddHandler<AdBannerView, AdBannerHandler>());

        builder.Services.AddSingleton<AppSettings>();
        builder.Services.AddSingleton<ProgressStore>();
        builder.Services.AddSingleton<Feedback>();
        builder.Services.AddSingleton<ISoundService, AndroidSoundService>();
        builder.Services.AddSingleton<IAdService, AdMobService>();
        builder.Services.AddSingleton<IStoreService, PlayBillingService>();
        builder.Services.AddTransient<IFrameTicker, ChoreographerTicker>();
        builder.Services.AddSingleton<IGamesService, PlayGamesService>();
        builder.Services.AddSingleton<INearbyService, NearbyConnectionsService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
