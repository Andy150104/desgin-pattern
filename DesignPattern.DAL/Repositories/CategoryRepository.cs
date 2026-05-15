using DesignPattern.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DesignPattern.DAL.Repositories;

public class CategoryRepository(AppDbContext dbContext) : ICategoryRepository
{
    public Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        return dbContext.Categories.AnyAsync(x => x.Id == categoryId, cancellationToken);
    }
}
