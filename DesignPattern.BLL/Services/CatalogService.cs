using DesignPattern.BLL.DTOs.Requests;
using DesignPattern.BLL.DTOs;
using DesignPattern.BLL.Exceptions;
using DesignPattern.BLL.Services.Interfaces;
using DesignPattern.DAL.Entities;
using DesignPattern.DAL.Repositories.Interfaces;

namespace DesignPattern.BLL.Services;

public class CatalogService(
    ICategoryRepository categoryRepository,
    IProductRepository productRepository) : ICatalogService
{
    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExistsAsync(request.CategoryId, cancellationToken);

        var product = new Product
        {
            Sku = request.Sku.Trim(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CategoryId = request.CategoryId
        };

        await productRepository.AddAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);

        var createdProduct = await productRepository.GetByIdAsync(product.Id, cancellationToken)
            ?? throw new NotFoundException("Khong tim thay san pham vua tao.");

        return MapProduct(createdProduct);
    }

    public async Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new NotFoundException($"Khong tim thay san pham id = {productId}.");

        if (await productRepository.HasOrderItemsAsync(productId, cancellationToken))
        {
            throw new BusinessRuleException("San pham da phat sinh don hang, khong the xoa.");
        }

        productRepository.Remove(product);
        await productRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProductDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new NotFoundException($"Khong tim thay san pham id = {productId}.");

        return MapProduct(product);
    }

    public async Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(int? categoryId, string? keyword, CancellationToken cancellationToken = default)
    {
        var products = await productRepository.GetAllAsync(categoryId, keyword, cancellationToken);
        return products.Select(MapProduct).ToList();
    }

    public async Task<ProductDto> UpdateProductAsync(int productId, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExistsAsync(request.CategoryId, cancellationToken);

        var product = await productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new NotFoundException($"Khong tim thay san pham id = {productId}.");

        product.Sku = request.Sku.Trim();
        product.Name = request.Name.Trim();
        product.Description = request.Description.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.CategoryId = request.CategoryId;

        await productRepository.SaveChangesAsync(cancellationToken);

        var updatedProduct = await productRepository.GetByIdAsync(product.Id, cancellationToken)
            ?? throw new NotFoundException($"Khong tim thay san pham id = {productId}.");

        return MapProduct(updatedProduct);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken cancellationToken)
    {
        if (!await categoryRepository.ExistsAsync(categoryId, cancellationToken))
        {
            throw new BusinessRuleException($"Category id = {categoryId} khong ton tai.");
        }
    }

    private static ProductDto MapProduct(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty
        };
    }
}
