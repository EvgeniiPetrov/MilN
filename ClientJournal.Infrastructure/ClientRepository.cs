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
        var db  =await  _factory.CreateDbContextAsync();
        await db.Clients.AddAsync(value);
        await db.SaveChangesAsync();
    }

    public async Task<Client?> GetByIdAsync(int value)
    {
        // throw new NotImplementedException();
        var db = await _factory.CreateDbContextAsync();
        return await db.Clients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == value);
    }

    public async Task<List<Client>> GetAllAsync()
    {
        // throw new NotImplementedException();
        var db = await _factory.CreateDbContextAsync();
        return await db.Clients.AsNoTracking().OrderBy(x => x.Name).ToListAsync();

    }

    public async Task UpdateAsync(Client updatedEntity)
    {
        // throw new NotImplementedException();
        var existingClient
            = await GetByIdAsync(updatedEntity.Id);
        if (existingClient == null)
        {
            throw new KeyNotFoundException($"Клиент с id {updatedEntity.Id} не найден");
        }

        var db = await _factory.CreateDbContextAsync();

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

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}