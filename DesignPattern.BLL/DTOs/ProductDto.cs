namespace DesignPattern.BLL.DTOs;

public class ProductDto
{
    public int Id { get; init; }

    public string Sku { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public int StockQuantity { get; init; }

    public int CategoryId { get; init; }

    public string CategoryName { get; init; } = string.Empty;
}
