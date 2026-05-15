namespace DesignPattern.DAL.Entities;

public class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public DateTime OrderedAtUtc { get; set; }

    public OrderStatus Status { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
