namespace PI.Managers;

using PI.Models;
using System;

public class ProductManager
{
    private List<Product> Products { get; set; } = new List<Product>();

    public void AddProduct(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product), "El producto a agregar no puede ser nulo.");
        }
        Products.Add(product);
    }

    public decimal CalculateTotalPrice(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product), "El producto no puede ser nulo para calcular el precio.");
        }

        decimal taxRate;

        if (product.Category == "Electrónica")
        {
            taxRate = 0.10m; 
        }
        else if (product.Category == "Alimentos")
        {
            taxRate = 0.05m; 
        }
        else
        {
            throw new InvalidOperationException($"Categoría de producto no soportada: {product.Category}");
        }

        decimal totalPrice = product.Price * (1m + taxRate);

        return totalPrice;
    }

    public Product? FindProductByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }
        return Products.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    // Método para obtener todos los productos (se crea para pruebas)
    public IReadOnlyList<Product> GetAllProducts()
    {
        return Products.AsReadOnly();
    }
}