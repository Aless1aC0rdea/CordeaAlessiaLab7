using Microsoft.Extensions.Logging;
using CordeaAlessiaLab7.Data;

namespace CordeaAlessiaLab7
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

            // pasul 25 - baza de date si paginile noi in containerul de dependente
            builder.Services.AddSingleton<ShoppingListDatabase>();
            builder.Services.AddSingleton<ListEntryPage>();
            builder.Services.AddTransient<ListPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
