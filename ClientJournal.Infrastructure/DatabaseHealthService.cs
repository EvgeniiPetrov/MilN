using Microsoft.EntityFrameworkCore;

namespace ClientJournal.Infrastructure;

public sealed class DatabaseHealthService(IDbContextFactory<AppDbContext> factory)
{
   public async Task<(bool Success, string Message)> AsyncCheck()
   {
      try
      {
         await using var db = await factory.CreateDbContext();
      }
      catch
      {
         
      }
   }
}