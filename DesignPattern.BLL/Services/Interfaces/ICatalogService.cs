using DesignPattern.BLL.DTOs.Requests;
using DesignPattern.BLL.DTOs;

namespace DesignPattern.BLL.Services.Interfaces;

public interface ICatalogService
{
    Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(int? categoryId, string? keyword, CancellationToken cancellationToken = default);

    Task<ProductDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken = default);

    Task<ProductDto> UpdateProductAsync(int productId, UpdateProductRequest request, CancellationToken cancellationToken = default);

    Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
}
