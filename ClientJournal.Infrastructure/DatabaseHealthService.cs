using Microsoft.EntityFrameworkCore;

namespace ClientJournal.Infrastructure;

public sealed record DatabaseHealthResult(bool Success, string Message);

public sealed class DatabaseHealthService
{
   private readonly IDbContextFactory<AppDbContext> _factory;
   
   public DatabaseHealthService(IDbContextFactory<AppDbContext> factory)
   {  
      _factory = factory;
   }
   public async Task<DatabaseHealthResult> AsyncCheck(CancellationToken cancellationToken = default)
   {
      try
      {
         await using var db = await _factory.CreateDbContextAsync(cancellationToken);

         if (!await db.Database.CanConnectAsync(cancellationToken))
         {
            return new(false, "Не могу подключиться к базе данных");
         }
         _ = await db.Clients.AnyAsync(cancellationToken);
         return new(true, "Таблица Clients в БД существует");
      }
      catch (Exception ex)
      {
         return new(false, $"EFCore/SQLite error: {ex.Message}");
      }
   }
}