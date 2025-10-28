namespace PI.tests;

using PI.Managers;
using PI.Models;
using NUnit.Framework;

[TestFixture]
public class ProductManagerTests
{

   private ProductManager _manager;


   [SetUp]
   public void SetUp()
   {
      _manager = new ProductManager();
   }

   [Test]
   public void Product_Creation_IsCorrectWithValidData()
   {
      int expectedId = 101;
      string expectedName = "Smartphone X";
      decimal expectedPrice = 500.00m;
      string expectedCategory = "Electrónica";

      var product = new Product(expectedId, expectedName, expectedPrice, expectedCategory);

      Assert.That(product.Id, Is.EqualTo(expectedId), "El Id no coincide.");
      Assert.That(product.Name, Is.EqualTo(expectedName), "El nombre no coincide.");
      Assert.That(product.Price, Is.EqualTo(expectedPrice), "El precio no coincide.");
      Assert.That(product.Category, Is.EqualTo(expectedCategory), "La categoría no coincide.");
   }

   [Test]
   public void Product_Creation_ThrowsException_WhenPriceIsNegative()
   {
      decimal invalidPrice = -10.00m;

      Assert.Throws<ArgumentException>(() => new Product(2, "Leche", invalidPrice, "Alimentos"), "Debe lanzarse una excepción si el precio es negativo.");
   }

   [Test]
   public void Product_Creation_ThrowsException_WhenCategoryIsInvalid()
   {
      string invalidCategory = "Hogar";

      Assert.Throws<ArgumentException>(() => new Product(3, "Ventilador", 100.00m, invalidCategory), "Debe lanzarse una excepción si la categoría no es 'Electrónica' o 'Alimentos'.");
   }

   [Test]
   public void AddProduct_AddsProductToInternalList_Successfully()
   {
      var product = new Product(1, "Laptop", 1200.00m, "Electrónica");
      int initialCount = _manager.GetAllProducts().Count;

      _manager.AddProduct(product);
      int finalCount = _manager.GetAllProducts().Count;

      Assert.That(finalCount, Is.EqualTo(initialCount + 1), "El producto no se agregó a la lista.");
      Assert.That(_manager.GetAllProducts().Contains(product), Is.True, "La lista no contiene el producto agregado.");
   }

   [Test]
   public void CalculateTotalPrice_CalculatesCorrectlyForElectronics_With10PercentTax()
   {
      var electronicProduct = new Product(10, "Televisor", 500.00m, "Electrónica");
      decimal expectedPrice = 550.00m;

      decimal actualPrice = _manager.CalculateTotalPrice(electronicProduct);

      Assert.That(actualPrice, Is.EqualTo(expectedPrice).Within(0.0001m), "El cálculo del precio para Electrónica (10%) es incorrecto.");
   }

   [Test]
   public void CalculateTotalPrice_CalculatesCorrectlyForFood_With5PercentTax()
   {
      var foodProduct = new Product(11, "Pan Integral", 20.00m, "Alimentos");
      decimal expectedPrice = 21.00m;

      decimal actualPrice = _manager.CalculateTotalPrice(foodProduct);

      Assert.That(actualPrice, Is.EqualTo(expectedPrice).Within(0.0001m), "El cálculo del precio para Alimentos (5%) es incorrecto.");
   }

   [Test]
   public void FindProductByName_FindsProduct_WhenNameMatchesExactly()
   {
      var p1 = new Product(20, "Monitor 4K", 300.00m, "Electrónica");
      _manager.AddProduct(p1);
      _manager.AddProduct(new Product(21, "Café", 15.00m, "Alimentos"));

      var foundProduct = _manager.FindProductByName("Monitor 4K");

      Assert.That(foundProduct, Is.Not.Null, "El producto no fue encontrado.");
      Assert.That(foundProduct?.Id, Is.EqualTo(20), "El producto encontrado no es el correcto.");
   }

   [Test]
   public void FindProductByName_FindsProduct_WhenNameMatchIsCaseInsensitive()
   {
      var p1 = new Product(22, "Mouse Gamer", 50.00m, "Electrónica");
      _manager.AddProduct(p1);

      var foundProduct = _manager.FindProductByName("mouse gamer");

      Assert.That(foundProduct, Is.Not.Null, "El producto no fue encontrado con búsqueda insensible a mayúsculas.");
      Assert.That(foundProduct?.Id, Is.EqualTo(22));
   }

   [Test]
   public void FindProductByName_ReturnsNull_WhenProductDoesNotExist()
   {
      _manager.AddProduct(new Product(23, "Fideos", 1.50m, "Alimentos"));

      var foundProduct = _manager.FindProductByName("Harina");

      Assert.That(foundProduct, Is.Null, "Debe devolver null si el producto no existe.");
   }
}