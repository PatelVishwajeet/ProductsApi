using ProductsApi.Models;

namespace ProductsApi.Services;

public class ProductService
{
    private readonly List<Product> _products =
    [
        new() { Id = 1, Name = "Laptop", Price = 55000m, Stock = 10 },
        new() { Id = 2, Name = "Wireless Mouse", Price = 799m, Stock = 35 }
    ];

    private int _nextId = 3;

    public List<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public Product Add(Product product)
    {
        product.Id = _nextId++;
        _products.Add(product);
        return product;
    }

    public bool Update(int id, Product updatedProduct)
    {
        var existing = GetById(id);
        if (existing is null)
        {
            return false;
        }

        existing.Name = updatedProduct.Name;
        existing.Price = updatedProduct.Price;
        existing.Stock = updatedProduct.Stock;
        return true;
    }

    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing is null)
        {
            return false;
        }

        _products.Remove(existing);
        return true;
    }
}