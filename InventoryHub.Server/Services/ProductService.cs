using InventoryHub.Shared;
using System.Text.Json;

namespace InventoryHub.Server.Services;

public class ProductService
{
    private readonly string _dataPath;
    private List<Product> _products;
    private readonly object _lock = new object();

    public ProductService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        if (!Directory.Exists(dataDir))
            Directory.CreateDirectory(dataDir);

        _dataPath = Path.Combine(dataDir, "products.json");
        _products = LoadData();
    }

    private List<Product> LoadData()
    {
        if (!File.Exists(_dataPath))
        {
            return new List<Product>
            {
                new() { Id = 1, Name = "Ноутбук Pro", Category = "Электроника", Quantity = 15, Price = 1200 },
                new() { Id = 2, Name = "Беспроводная мышь", Category = "Электроника", Quantity = 50, Price = 25 },
                new() { Id = 3, Name = "Офисный стол", Category = "Мебель", Quantity = 8, Price = 300 }
            };
        }

        var json = File.ReadAllText(_dataPath);
        return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
    }

    private void SaveData()
    {
        lock (_lock)
        {
            var json = JsonSerializer.Serialize(_products, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_dataPath, json);
        }
    }

    public IEnumerable<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public Product Add(ProductCreateDto dto)
    {
        lock (_lock)
        {
            var newProduct = new Product
            {
                Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1,
                Name = dto.Name,
                Category = dto.Category,
                Quantity = dto.Quantity,
                Price = dto.Price
            };

            _products.Add(newProduct);
            SaveData();
            return newProduct;
        }
    }

    public Product? Update(int id, ProductUpdateDto dto)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return null;

            if (!string.IsNullOrEmpty(dto.Name)) product.Name = dto.Name;
            if (!string.IsNullOrEmpty(dto.Category)) product.Category = dto.Category;
            if (dto.Quantity.HasValue) product.Quantity = dto.Quantity.Value;
            if (dto.Price.HasValue) product.Price = dto.Price.Value;

            SaveData();
            return product;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return false;

            _products.Remove(product);
            SaveData();
            return true;
        }
    }

    public StatsResponse GetStats()
    {
        var totalProducts = _products.Count;
        var totalValue = _products.Sum(p => p.Price * p.Quantity);
        var lowStock = _products.Count(p => p.Quantity < 10);

        var categoryStats = _products
            .GroupBy(p => p.Category)
            .ToDictionary(
                g => g.Key,
                g => new CategoryStats
                {
                    Count = g.Count(),
                    Value = g.Sum(p => p.Price * p.Quantity)
                }
            );

        return new StatsResponse
        {
            TotalProducts = totalProducts,
            TotalValue = totalValue,
            LowStock = lowStock,
            CategoryStats = categoryStats
        };
    }
}