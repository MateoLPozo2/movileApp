using Microsoft.Extensions.Logging;

namespace MaestroDetalle;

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

		// Datos: una conexión compartida + un repositorio por entidad
		builder.Services.AddSingleton<Data.Database>();
		builder.Services.AddSingleton<Data.CategoriaRepository>();
		builder.Services.AddSingleton<Data.ProductoRepository>();
		builder.Services.AddTransient<Views.CategoriasPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
