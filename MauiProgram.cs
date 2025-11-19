using Microsoft.Extensions.Logging;
using ExamenSQLite23020058.Services;
using ExamenSQLite23020058.MVVM.ViewModels;
using ExamenSQLite23020058.MVVM.Views;
using CommunityToolkit.Maui; // Ojo: Agrega el using si usas el toolkit visual

namespace ExamenSQLite23020058
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit() // Inicializa toolkit
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // 1. Registrar Servicio de Base de Datos
            builder.Services.AddSingleton<DatabaseService>();

            // 2. Registrar ViewModel
            builder.Services.AddTransient<Alum23020058VM>();

            // 3. Registrar Vista
            builder.Services.AddTransient<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}