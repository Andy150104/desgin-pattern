using DesignPattern.DAL.Entities;

namespace DesignPattern.DAL.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken = default);
}
