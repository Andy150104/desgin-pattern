using DesignPattern.DAL.Entities;

namespace DesignPattern.DAL.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(int? categoryId, string? keyword, CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

    Task<List<Product>> GetByIdsAsync(IEnumerable<int> productIds, CancellationToken cancellationToken = default);

    Task<bool> HasOrderItemsAsync(int productId, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    void Remove(Product product);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
