using DesignPattern.DAL.Entities;

namespace DesignPattern.DAL.Repositories.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default);
}
