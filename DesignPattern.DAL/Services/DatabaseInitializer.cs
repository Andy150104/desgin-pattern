using DesignPattern.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesignPattern.DAL.Services;

public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}

public class DatabaseInitializer(AppDbContext dbContext) : IDatabaseInitializer
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (await dbContext.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var laptopCategory = new Category
        {
            Name = "Laptops",
            Description = "Laptop cho hoc tap, van phong va lap trinh."
        };

        var accessoryCategory = new Category
        {
            Name = "Accessories",
            Description = "Phu kien bo tro cho setup lam viec."
        };

        var audioCategory = new Category
        {
            Name = "Audio",
            Description = "Thiet bi am thanh cho lam viec va giai tri."
        };

        var thinkPad = new Product
        {
            Sku = "LAP-THINKPAD-E14",
            Name = "Lenovo ThinkPad E14 Gen 5",
            Description = "Ryzen 7, RAM 16GB, SSD 512GB.",
            Price = 22990000m,
            StockQuantity = 7,
            Category = laptopCategory
        };

        var zenbook = new Product
        {
            Sku = "LAP-ZENBOOK-14",
            Name = "Asus Zenbook 14 OLED",
            Description = "Core Ultra 7, man hinh OLED 2.8K.",
            Price = 28990000m,
            StockQuantity = 4,
            Category = laptopCategory
        };

        var mxKeys = new Product
        {
            Sku = "ACC-MX-KEYS-S3",
            Name = "Logitech MX Keys S",
            Description = "Ban phim khong day cho workflow da thiet bi.",
            Price = 2890000m,
            StockQuantity = 15,
            Category = accessoryCategory
        };

        var dock = new Product
        {
            Sku = "ACC-UGREEN-DOCK",
            Name = "Ugreen USB-C Dock 9 in 1",
            Description = "Dock mo rong HDMI, LAN, USB cho laptop.",
            Price = 1590000m,
            StockQuantity = 11,
            Category = accessoryCategory
        };

        var sonyHeadphone = new Product
        {
            Sku = "AUD-SONY-CH720N",
            Name = "Sony WH-CH720N",
            Description = "Tai nghe chong on cho lam viec hybrid.",
            Price = 3190000m,
            StockQuantity = 9,
            Category = audioCategory
        };

        var customers = new[]
        {
            new Customer
            {
                FullName = "Nguyen Minh Anh",
                Email = "minhanh@example.com",
                PhoneNumber = "0901002001",
                City = "Ha Noi"
            },
            new Customer
            {
                FullName = "Tran Quoc Bao",
                Email = "quocbao@example.com",
                PhoneNumber = "0901002002",
                City = "Da Nang"
            },
            new Customer
            {
                FullName = "Le Hoang My",
                Email = "hoangmy@example.com",
                PhoneNumber = "0901002003",
                City = "Ho Chi Minh"
            }
        };

        var seededAt = DateTime.UtcNow.Date.AddDays(-6);

        var orders = new[]
        {
            new Order
            {
                OrderNumber = "ORD-SEED-0001",
                OrderedAtUtc = seededAt,
                Status = OrderStatus.Completed,
                Customer = customers[0],
                Items =
                [
                    new OrderItem
                    {
                        Product = thinkPad,
                        Quantity = 1,
                        UnitPrice = thinkPad.Price
                    },
                    new OrderItem
                    {
                        Product = mxKeys,
                        Quantity = 1,
                        UnitPrice = mxKeys.Price
                    }
                ]
            },
            new Order
            {
                OrderNumber = "ORD-SEED-0002",
                OrderedAtUtc = seededAt.AddDays(2),
                Status = OrderStatus.Processing,
                Customer = customers[1],
                Items =
                [
                    new OrderItem
                    {
                        Product = sonyHeadphone,
                        Quantity = 2,
                        UnitPrice = sonyHeadphone.Price
                    }
                ]
            },
            new Order
            {
                OrderNumber = "ORD-SEED-0003",
                OrderedAtUtc = seededAt.AddDays(4),
                Status = OrderStatus.Pending,
                Customer = customers[2],
                Items =
                [
                    new OrderItem
                    {
                        Product = zenbook,
                        Quantity = 1,
                        UnitPrice = zenbook.Price
                    },
                    new OrderItem
                    {
                        Product = dock,
                        Quantity = 1,
                        UnitPrice = dock.Price
                    }
                ]
            }
        };

        dbContext.AddRange(laptopCategory, accessoryCategory, audioCategory);
        dbContext.AddRange(thinkPad, zenbook, mxKeys, dock, sonyHeadphone);
        dbContext.AddRange(customers);
        dbContext.AddRange(orders);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
