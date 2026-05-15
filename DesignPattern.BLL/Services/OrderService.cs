using DesignPattern.BLL.DTOs;
using DesignPattern.BLL.DTOs.Requests;
using DesignPattern.BLL.Exceptions;
using DesignPattern.BLL.Services.Interfaces;
using DesignPattern.DAL.Entities;
using DesignPattern.DAL.Repositories.Interfaces;

namespace DesignPattern.BLL.Services;

public class OrderService(
    ICustomerRepository customerRepository,
    IProductRepository productRepository,
    IOrderRepository orderRepository) : IOrderService
{
    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new BusinessRuleException($"Customer id = {request.CustomerId} khong ton tai.");

        var requestedProductIds = request.Items.Select(x => x.ProductId).ToList();
        var products = await productRepository.GetByIdsAsync(requestedProductIds, cancellationToken);

        if (products.Count != requestedProductIds.Distinct().Count())
        {
            throw new BusinessRuleException("Co san pham trong don hang khong ton tai.");
        }

        var productsById = products.ToDictionary(x => x.Id);

        foreach (var item in request.Items)
        {
            var product = productsById[item.ProductId];
            if (product.StockQuantity < item.Quantity)
            {
                throw new BusinessRuleException($"San pham '{product.Name}' khong du ton kho.");
            }
        }

        var order = new Order
        {
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Random.Shared.Next(100, 1000)}",
            OrderedAtUtc = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            CustomerId = customer.Id,
            Items = request.Items.Select(item =>
            {
                var product = productsById[item.ProductId];
                product.StockQuantity -= item.Quantity;

                return new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };
            }).ToList()
        };

        await orderRepository.AddAsync(order, cancellationToken);
        await orderRepository.SaveChangesAsync(cancellationToken);

        var createdOrder = await orderRepository.GetByIdAsync(order.Id, cancellationToken)
            ?? throw new NotFoundException("Khong tim thay don hang vua tao.");

        return MapOrder(createdOrder);
    }

    public async Task<OrderDto> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException($"Khong tim thay don hang id = {orderId}.");

        return MapOrder(order);
    }

    public async Task<IReadOnlyCollection<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
        return orders.Select(MapOrder).ToList();
    }

    private static OrderDto MapOrder(Order order)
    {
        var items = order.Items
            .Select(x => new OrderItemDto
            {
                ProductId = x.ProductId,
                ProductName = x.Product?.Name ?? string.Empty,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                LineTotal = x.UnitPrice * x.Quantity
            })
            .ToList();

        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderedAtUtc = order.OrderedAtUtc,
            Status = order.Status.ToString(),
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.FullName ?? string.Empty,
            CustomerEmail = order.Customer?.Email ?? string.Empty,
            TotalAmount = items.Sum(x => x.LineTotal),
            Items = items
        };
    }
}
