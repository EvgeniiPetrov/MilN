using ClientJournal.Core;
using ClientJournal.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClientJournal.Infrastructure;

public class ClientRepository : IClientRepository<Client>
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public ClientRepository(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task AddAsync(Client  value)
    {
        // throw new NotImplementedException();
        {
            if (string.IsNullOrWhiteSpace(value.Name))
            {
                throw new ArgumentException("Имя клиента обязательно.");
            }

            if (value.Name.Length > 50)
            {
                throw new ArgumentException("Имя клиента должно быть не более 50 символов.");
            }

            if (string.IsNullOrWhiteSpace(value.PhoneNumber))
            {
                throw new ArgumentException("Номер телефона клиента обязателен.");
            }

            if (value.PhoneNumber.Length > 20)
            {
                throw new ArgumentException("Длинна номера телефона должна быть не более 20 символов.");
            }

            if ((value.Notes != null) && (value.Notes.Length > 500))
            {
                throw new ArgumentException("Заметка должна быть равна или менее 500 символов.");
            }
            await using var db  = await _factory.CreateDbContextAsync();
            try
            {
                await db.Clients.AddAsync(value);
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new  InvalidOperationException($"Ошибка при обращении к БД {ex.Message}");
            }

        }
        
    }

    public async Task<Client?> GetByIdAsync(int value)
    {
        // throw new NotImplementedException();
        await using var db = await _factory.CreateDbContextAsync();
        return await 
            db
                .Clients
                // .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == value);
    }

    public async Task<List<Client>> GetAllAsync()
    {
        // throw new NotImplementedException();
        await using var db = await _factory.CreateDbContextAsync();
        return await 
            db
                .Clients
                .AsNoTracking().OrderBy(x => x.Name).ToListAsync();

    }

    public async Task UpdateAsync(Client updatedEntity)
    {
        // throw new NotImplementedException();
        if (string.IsNullOrWhiteSpace(updatedEntity.Name))
        {
            throw new ArgumentException("Имя клиента обязательно.");
        }

        if (updatedEntity.Name.Length > 50)
        {
            throw new ArgumentException("Имя клиента должно быть не более 50 символов.");
        }

        if (string.IsNullOrWhiteSpace(updatedEntity.PhoneNumber))
        {
            throw new ArgumentException("Номер телефона клиента обязателен.");
        }

        if (updatedEntity.PhoneNumber.Length > 20)
        {
            throw new ArgumentException("Длинна номера телефона должна быть не более 20 символов.");
        }

        if ((updatedEntity.Notes != null) && (updatedEntity.Notes.Length > 500))
        {
            throw new ArgumentException("Заметка должна быть равна или менее 500 символов.");
        }

        await using var db = await _factory.CreateDbContextAsync();
        var existingClient
            = await db.Clients.FindAsync(updatedEntity.Id);
        if (existingClient == null)
        {
            throw new KeyNotFoundException($"Клиент с id {updatedEntity.Id} не найден");
        }

        // var db = await _factory.CreateDbContextAsync();

        if (existingClient.Name != updatedEntity.Name)
        {
            existingClient.Name = updatedEntity.Name;
        }

        if (existingClient.DateOfBirth != updatedEntity.DateOfBirth)
        {
            existingClient.DateOfBirth = updatedEntity.DateOfBirth;
        }
        if (existingClient.Notes != updatedEntity.Notes)
        {
            existingClient.Notes = updatedEntity.Notes;
        }

        if (existingClient.PhoneNumber != updatedEntity.PhoneNumber)
        {
            existingClient.PhoneNumber = updatedEntity.PhoneNumber;
        }

        if (existingClient.SmsConsent != updatedEntity.SmsConsent)
        {
            existingClient.SmsConsent = updatedEntity.SmsConsent;
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        // throw new NotImplementedException();
        await using var db = await _factory.CreateDbContextAsync();
        try
        {
            var fClient = await db.Clients.FindAsync(id);
            if (fClient != null)
            {
                db.Clients.Remove(fClient);
                await db.SaveChangesAsync();    
            }
            else
            {
                throw new($"Клиент с id = {id} не найден.");
            }
            
        }
        catch (Exception ex)
        {
            var error = "Ошибка удаления клиента (Client Repository). " 
                        + "Не возможно удалить клиента, у которого не удалены встречи";
            System.Diagnostics.Debug.WriteLine(error, ex);
            throw;
        }
    }
}