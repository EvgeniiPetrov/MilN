using ClientJournal.Infrastructure;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace ClientJournal.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            // await DatabaseInitializer.InitializeDatabaseAsync();
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "client_journal.db");
            Console.WriteLine(dbPath);
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
            using (var tempContext = new AppDbContext(optionsBuilder.Options))
            {
                // ⭐️ САМАЯ БЕЗОПАСНАЯ ТЕСТОВАЯ КОМАНДА:
                // Просто вызываем MigrateAsync(). Он проверит и обновит схему, не теряя данные.
                // ВНИМАНИЕ: Это нужно делать ОДИН РАЗ при первом запуске после добавления миграции!
                try
                {
                    // Вызываем здесь (в CreateMauiApp), чтобы гарантировать запуск до сервисов.
                    tempContext.Database.MigrateAsync().Wait(); 
                    Console.WriteLine("✅ База данных успешно инициализирована/обновлена.");
                }
                catch (Exception ex)
                {
                    // Если ошибка, значит миграция сломана или пакеты не найдены!
                    Console.WriteLine($"❌ ОШИБКА ПРИ МИГРАЦИИ: {ex.Message}");
                    // Здесь можно либо выйти из приложения, либо продолжить с предупреждением.
                }
            }
            // -------------------------------------------------------------
            var builder = MauiApp.CreateBuilder();
            builder.Services.AddDbContextFactory<AppDbContext>(options
                => options.UseSqlite($"Data Source = {dbPath}"));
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
