using ClientJournal.Infrastructure;
using ClientJournal.Core;
using ClientJournal.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace ClientJournal.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "client_journal.db");
            Console.WriteLine(dbPath);
            if (File.Exists(dbPath))
            {
                Console.WriteLine($"DB file already exists: {dbPath} ");
            }
            else
            {
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
                using (var tempContext = new AppDbContext(optionsBuilder.Options))
                {
                    try
                    {
                        // Вызываем здесь (в CreateMauiApp), чтобы гарантировать запуск до сервисов.
                        tempContext.Database.EnsureCreatedAsync().Wait(); 
                        Console.WriteLine("DB created success.");
                    }
                    catch (Exception ex)
                    {
                        // Если ошибка, значит миграция сломана или пакеты не найдены!
                        Console.WriteLine($"DB creation error: {ex.Message}");
                        // Здесь можно либо выйти из приложения, либо продолжить с предупреждением.
                    }
                }    
            }
            
            // -------------------------------------------------------------
            var builder = MauiApp.CreateBuilder();
            builder.Services.AddDbContextFactory<AppDbContext>(options
                => options.UseSqlite($"Data Source = {dbPath}"));
            builder.Services.AddTransient<DatabaseHealthService>();
            builder.Services.AddTransient<IClientRepository<Client>, ClientRepository>();  
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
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
