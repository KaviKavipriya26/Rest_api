using ProductApi.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace ProductApi.Services;

public class ProductService
{
    private readonly List<Product> _products;
    private readonly string _filePath;

    private int _nextId = 1;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public ProductService(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(
            environment.ContentRootPath,
            "Data",
            "products.json"
        );

        Directory.CreateDirectory(
            Path.GetDirectoryName(_filePath)!
        );

        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);

            _products = JsonSerializer.Deserialize<List<Product>>(json)
                        ?? new List<Product>();
        }
        else
        {
            _products = new List<Product>();
            SaveToFile();
        }

        if (_products.Count > 0)
        {
            _nextId = _products.Max(p => p.Id) + 1;
        }
    }

    private void SaveToFile()
    {
        string json = JsonSerializer.Serialize(_products, _jsonOptions);

        File.WriteAllText(_filePath, json);
    }

    public List<Product> GetAll()
    {
        return _products;
    }

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public Product Create(ProductRequest request)
    {
        var product = new Product
        {
            Id = _nextId++,
            Name = request.Name,
            Category = request.Category,
            Price = request.Price,
            SKU = request.SKU
        };

        _products.Add(product);

        SaveToFile();

        return product;
    }

    public bool Update(int id, ProductRequest request)
    {
        var product = GetById(id);

        if (product == null)
        {
            return false;
        }

        product.Name = request.Name;
        product.Category = request.Category;
        product.Price = request.Price;
        product.SKU = request.SKU;

        SaveToFile();

        return true;
    }

    public bool Patch(int id, string? name, decimal? price)
    {
        var product = GetById(id);

        if (product == null)
        {
            return false;
        }

        if (name != null)
        {
            product.Name = name;
        }

        if (price.HasValue)
        {
            product.Price = price.Value;
        }

        SaveToFile();

        return true;
    }

    public bool Delete(int id)
    {
        var product = GetById(id);

        if (product == null)
        {
            return false;
        }

        _products.Remove(product);

        SaveToFile();

        return true;
    }

    public bool SKUExists(string sku, int? exceptId = null)
    {
        return _products.Any(p =>
            p.SKU == sku &&
            p.Id != exceptId);
    }
}