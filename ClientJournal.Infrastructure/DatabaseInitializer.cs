using Microsoft.EntityFrameworkCore;
using ClientJournal.Infrastructure; // Убедитесь, что namespace правильный!

namespace ClientJournal.Infrastructure;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync()
    {
        // 1. Создаем опции подключения. 
        // ВАЖНО: Здесь укажите путь к файлу базы данных.
        var connectionString = "Data Source=clientjournal_local.db"; // <--- Ваш локальный файл!

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite(connectionString); 
        // Используйте .UseSqlServer() или другой провайдер, если вы его установили офлайн

        // 2. Создаем новый контекст с этими опциями
        using (var context = new AppDbContext(optionsBuilder.Options))
        {
            Console.WriteLine("Проверка и создание схемы базы данных...");

            try
            {
                // ***** ЭТО ВАШ ГЛАВНЫЙ ШАГ ОФЛАЙН *****
                // Метод MigrateAsync() проверит, какие миграции требуются, 
                // и применит их последовательно. Он не требует подключения к сети.
                await context.Database.MigrateAsync(); 
                
                Console.WriteLine("✅ База данных успешно инициализирована или обновлена.");
            }
            catch (InvalidOperationException ex)
            {
                // Этот блок может поймать ошибки, если что-то сломано в коде модели
                Console.WriteLine($"❌ Ошибка при миграции: {ex.Message}");
            }
        }
    }
}

// Как это вызвать в Main():
// public static async Task Main(string[] args)
// {
//     await DatabaseInitializer.InitializeDatabaseAsync();
//     // Теперь можно работать с данными, используя контекст
// }