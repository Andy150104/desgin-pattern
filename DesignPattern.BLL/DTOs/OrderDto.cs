namespace DesignPattern.BLL.DTOs;

public class OrderItemDto
{
    public int ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public int Quantity { get; init; }

    public decimal UnitPrice { get; init; }

    public decimal LineTotal { get; init; }
}

public class OrderDto
{
    public int Id { get; init; }

    public string OrderNumber { get; init; } = string.Empty;

    public DateTime OrderedAtUtc { get; init; }

    public string Status { get; init; } = string.Empty;

    public int CustomerId { get; init; }

    public string CustomerName { get; init; } = string.Empty;

    public string CustomerEmail { get; init; } = string.Empty;

    public decimal TotalAmount { get; init; }

    public IReadOnlyCollection<OrderItemDto> Items { get; init; } = [];
}
