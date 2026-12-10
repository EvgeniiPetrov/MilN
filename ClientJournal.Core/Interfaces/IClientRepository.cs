namespace ClientJournal.Core.Interfaces;

public interface IClientRepository<T> where T: class
{
    Task AddAsync(T entity);
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task UpdateAsync(T updatedEntity);
    Task DeleteAsync(int id);
}