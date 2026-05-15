using DesignPattern.BLL.DTOs;
using DesignPattern.BLL.DTOs.Requests;

namespace DesignPattern.BLL.Services.Interfaces;

public interface IOrderService
{
    Task<IReadOnlyCollection<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default);

    Task<OrderDto> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default);

    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
}
