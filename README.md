# 📦 Sistema de Gestión de Productos (Metodología de Pruebas)

Este proyecto fue desarrollado como parte de la asignatura "Metodología de Pruebas de Sistemas" de la carrera de Tecnicatura Superior en Desarrollo de Software. El objetivo principal es implementar y probar las reglas de negocio de un sistema de gestión de productos utilizando C# y el framework de pruebas NUnit.

## 🎯 Objetivos del Proyecto

1.  Modelar las entidades principales del sistema (`Product`).
2.  Implementar la lógica de negocio y gestión (`ProductManager`).
3.  Desarrollar pruebas unitarias que verifiquen las reglas de negocio y la funcionalidad de los métodos implementados, utilizando NUnit.

## 🛠️ Tecnologías Utilizadas

* **Lenguaje:** C\#
* **Entorno:** .NET (Compatible con Visual Studio Code)
* **Framework de Pruebas:** NUnit

## 📋 Clases y Funcionalidades Implementadas

### 1. Clase `Product` (Ubicación: `src/Models/Product.cs`)

Define la entidad básica del sistema.

| Propiedad | Tipo | Descripción |
| :--- | :--- | :--- |
| `Id` | `int` | Identificador único del producto. |
| `Name` | `string` | Nombre del producto. |
| `Price` | `decimal` | Precio base sin impuestos (Regla: No puede ser negativo). |
| `Category` | `string` | Categoría del producto (`"Electrónica"` o `"Alimentos"`). |

### 2. Clase `ProductManager` (Ubicación: `src/Managers/ProductManager.cs`)

Contiene la lógica y la gestión de la colección de productos.

| Método | Descripción |
| :--- | :--- |
| `AddProduct(Product)` | Agrega un nuevo producto a la lista interna. |
| `CalculateTotalPrice(Product)` | Calcula el precio final aplicando el impuesto según la categoría. |
| `FindProductByName(string)` | Busca un producto por su nombre (búsqueda insensible a mayúsculas/minúsculas). |

### ⚖️ Reglas de Negocio Implementadas

* **Precio Base:** El precio de un producto no puede ser negativo.
* **Impuestos:**
    * Categoría **"Electrónica"**: 10% de impuesto.
    * Categoría **"Alimentos"**: 5% de impuesto.

## ✅ Pruebas Unitarias (NUnit)

La clase `ProductManagerTests.cs` (ubicación: `tests/`) contiene las siguientes verificaciones para garantizar el cumplimiento de los requisitos:

| Caso de Prueba | Descripción |
| :--- | :--- |
| **`Product_Creation_IsCorrectWithValidData`** | Verifica la correcta instanciación de un producto. |
| **`Product_Creation_ThrowsException_WhenPriceIsNegative`** | Verifica la regla de que el precio no puede ser negativo. |
| **`AddProduct_AddsProductToInternalList_Successfully`** | Confirma que el producto se agrega a la colección interna. |
| **`CalculateTotalPrice_CalculatesCorrectlyForElectronics_With10PercentTax`** | Prueba el cálculo de impuestos del 10%. |
| **`CalculateTotalPrice_CalculatesCorrectlyForFood_With5PercentTax`** | Prueba el cálculo de impuestos del 5%. |
| **`FindProductByName_FindsProduct_WhenNameMatchesExactly`** | Verifica la búsqueda por nombre con coincidencia exacta. |
| **`FindProductByName_FindsProduct_WhenNameMatchIsCaseInsensitive`** | Verifica que la búsqueda funcione sin distinguir mayúsculas/minúsculas. |
| **`FindProductByName_ReturnsNull_WhenProductDoesNotExist`** | Asegura que se devuelve `null` si el producto no se encuentra. |

## 🚀 Cómo Ejecutar el Proyecto y las Pruebas

### Requisitos

Asegúrate de tener instalado el **.NET SDK** en tu sistema.

### Ejecutar las Pruebas

Desde la terminal, navega a la raíz del proyecto y usa el comando de `dotnet` para ejecutar los tests.

1.  **Navegar a la carpeta de tests:**
    ```bash
    cd tests
    ```
2.  **Ejecutar las pruebas:**
    ```bash
    dotnet test
    ```
    El resultado en la consola debería mostrar el estado de todas las pruebas (Passed).

### Ejecutar la Aplicación (Opcional)

Si deseas crear una aplicación de consola simple para interactuar con las clases:

1.  **Navegar a la carpeta del proyecto principal (e.g., `src` o una carpeta `app`):**
    ```bash
    cd [ruta a tu proyecto principal]
    ```
2.  **Ejecutar la aplicación:**
    ```bash
    dotnet run
    ```