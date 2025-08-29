using System;
using ASPCRUDTEMPLATES.Models;

namespace ASPCRUDTEMPLATES.Store;

public class ProductStore
{
    private readonly List<Products> _products = new()
    {
        new Products { Id = Guid.NewGuid(), Name = "Product 1", Price = 10.0m, Description = "Description for Product 1" },
        new Products { Id = Guid.NewGuid(), Name = "Product 2", Price = 20.0m, Description = "Description for Product 2" },
        new Products { Id = Guid.NewGuid(), Name = "Product 3", Price = 30.0m, Description = "Description for Product 3" }
    };

    public IEnumerable<Products> GetAll() => _products;

    public Products? GetById(Guid id) => _products.FirstOrDefault(p => p.Id == id);
    public void Add(Products product) => _products.Add(product);
    public void Update(Products product)
    {
        var existingProduct = GetById(product.Id);
        if (existingProduct != null)
        {
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Description = product.Description;
        }
    }
    public void Delete(Guid id)
    {
        var product = GetById(id);
        if (product != null)
        {
            _products.Remove(product);
        }
    }
    
}
