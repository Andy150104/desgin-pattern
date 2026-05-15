using System.ComponentModel.DataAnnotations;

namespace DesignPattern.BLL.DTOs.Requests;

public class CreateOrderItemRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }
}

public class CreateOrderRequest
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}
