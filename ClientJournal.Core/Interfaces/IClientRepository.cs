namespace ClientJournal.Core.Interfaces;

public interface IClientRepository<T> where T: class
{   
    Task AddAsync { get; set; }
    Task<T?> GetByIdAsync(int id);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}