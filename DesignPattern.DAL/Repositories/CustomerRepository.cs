using DesignPattern.DAL.Entities;
using DesignPattern.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DesignPattern.DAL.Repositories;

public class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return dbContext.Customers
            .FirstOrDefaultAsync(x => x.Id == customerId, cancellationToken);
    }
}
