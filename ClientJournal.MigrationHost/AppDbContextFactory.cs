using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design; // Важно!
using ClientJournal.Infrastructure; // <-- Измените на ваш реальный namespace проекта с DbContext


// dotnet ef migrations add InitialCreate --project ClientJournal.Infrastructure --startup-project ClientJournal.MigrationHost 


namespace ClientJournal.MigrationHost; 

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // ВНИМАНИЕ: Это должна быть ваша учебная база, НЕ реальная!
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>(); 
        optionsBuilder.UseSqlite("Data Source=clientjournal-design.db"); // Используйте SQLite для примера!
        return new AppDbContext(optionsBuilder.Options);
    }
}