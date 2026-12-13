using ClientJournal.Core;
using Microsoft.EntityFrameworkCore;

namespace ClientJournal.Infrastructure;

public sealed class AppointmentRepository
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    private Client? _client;

    public AppointmentRepository(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<int> AddAsync(
        int clientId,
        DateTime startsAt,
        int duration,
        string? notes
    )
    {
        if (clientId < 0)
        {
            throw new ArgumentException("ID клиента должно быть больше 0");
        }

        if (startsAt < DateTime.Now)
        {
            throw new ArgumentException("Дата и время должны быть больше текущего момента");
        }

        if (duration < 0)
        {
            throw new ArgumentException("Продолжительность сеанса наращивания не может быть отрицательной");
        }
        
        await using var db = await _factory.CreateDbContextAsync();

        _client = await db.Clients.FindAsync(clientId);
        if (_client == null)
        {
            throw new ArgumentException($"Клиента с id {clientId} для создания наращивания не найдено");
        }

        var newAppointment = new Appointment
        {
            ClientId = clientId,
            Client = _client,
            StartAt = startsAt,
            DurationMin = duration,
            Notes = notes
            };

        await db.Appointments.AddAsync(newAppointment);
        await db.SaveChangesAsync();
        
        return  newAppointment.Id;
    }

    public async Task FindAllAsync()
    {
        throw new NotImplementedException();
    }
}