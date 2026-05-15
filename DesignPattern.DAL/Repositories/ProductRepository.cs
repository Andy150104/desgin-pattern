using DesignPattern.DAL.Entities;
using DesignPattern.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DesignPattern.DAL.Repositories;

public class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await dbContext.Products.AddAsync(product, cancellationToken);
    }

    public Task<List<Product>> GetAllAsync(int? categoryId, string? keyword, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalizedKeyword = keyword.Trim().ToLower();
            query = query.Where(x =>
                x.Name.ToLower().Contains(normalizedKeyword) ||
                x.Sku.ToLower().Contains(normalizedKeyword));
        }

        return query
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        return dbContext.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == productId, cancellationToken);
    }

    public Task<List<Product>> GetByIdsAsync(IEnumerable<int> productIds, CancellationToken cancellationToken = default)
    {
        var ids = productIds.Distinct().ToList();

        return dbContext.Products
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasOrderItemsAsync(int productId, CancellationToken cancellationToken = default)
    {
        return dbContext.OrderItems.AnyAsync(x => x.ProductId == productId, cancellationToken);
    }

    public void Remove(Product product)
    {
        dbContext.Products.Remove(product);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
