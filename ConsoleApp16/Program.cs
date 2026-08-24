using ConsoleApp16;
using System;
using System.Collections.Generic;
using System.Linq;

// =========================================
// ProductList
// =========================================

List<Product> ProductList = new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
                new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
                new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
                new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22, UnitsInStock = 53 },
                new Product { ProductID = 5, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25, UnitsInStock = 0 },
                new Product { ProductID = 6, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 31 },
                new Product { ProductID = 7, ProductName = "Queso Cabrales", Category = "Dairy Products", UnitPrice = 21, UnitsInStock = 22 },
                new Product { ProductID = 8, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 },
                new Product { ProductID = 9, ProductName = "Tofu", Category = "Produce", UnitPrice = 23, UnitsInStock = 35 },
                new Product { ProductID = 10, ProductName = "Pavlova", Category = "Confections", UnitPrice = 17, UnitsInStock = 29 },
                new Product { ProductID = 11, ProductName = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62.5m, UnitsInStock = 42 },
                new Product { ProductID = 12, ProductName = "Chocolade", Category = "Confections", UnitPrice = 12.75m, UnitsInStock = 15 },
                new Product { ProductID = 13, ProductName = "Raclette Courdavault", Category = "Dairy Products", UnitPrice = 55, UnitsInStock = 79 },
                new Product { ProductID = 14, ProductName = "Guaraná Fantástica", Category = "Beverages", UnitPrice = 4.5m, UnitsInStock = 20 },
                new Product { ProductID = 15, ProductName = "Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
                new Product { ProductID = 16, ProductName = "Alice Mutton", Category = "Meat/Poultry", UnitPrice = 39, UnitsInStock = 0 },
                new Product { ProductID = 17, ProductName = "Queso Manchego La Pastora", Category = "Dairy Products", UnitPrice = 38, UnitsInStock = 86 },
                new Product { ProductID = 18, ProductName = "Pâté chinois", Category = "Meat/Poultry", UnitPrice = 24, UnitsInStock = 0 }
            };


// =========================================
// CustomerList
// =========================================

List<Customer> CustomerList = new List<Customer>
            {
                new Customer
                {
                    CustomerID = "ALFKI",
                    CompanyName = "Alfreds Futterkiste",
                    Country = "Germany"
                },

                new Customer
                {
                    CustomerID = "ANATR",
                    CompanyName = "Ana Trujillo Emparedados y helados",
                    Country = "Mexico"
                },

                new Customer
                {
                    CustomerID = "ANTON",
                    CompanyName = "Antonio Moreno Taquería",
                    Country = "Mexico"
                },

                new Customer
                {
                    CustomerID = "AROUT",
                    CompanyName = "Around the Horn",
                    Country = "UK"
                },

                new Customer
                {
                    CustomerID = "BERGS",
                    CompanyName = "Berglunds snabbköp",
                    Country = "Sweden"
                }
            };


// =========================================
// 1. Top 3 most expensive products
// =========================================

var q1 = ProductList
    .OrderByDescending(p => p.UnitPrice)
    .Take(3);

foreach (var product in q1)
{
    Console.WriteLine(
        $"{product.ProductName} - {product.UnitPrice}"
    );
}


// =========================================
// 2. Page 2, Page Size = 5
// =========================================

var q2 = ProductList
    .Skip(5)
    .Take(5);

foreach (var product in q2)
{
    Console.WriteLine(product.ProductName);
}


// =========================================
// 3. TakeWhile UnitPrice < 25
// =========================================

var q3 = ProductList
    .OrderBy(p => p.UnitPrice)
    .TakeWhile(p => p.UnitPrice < 25);

foreach (var product in q3)
{
    Console.WriteLine(
        $"{product.ProductName} - {product.UnitPrice}"
    );
}


// =========================================
// 4. ALL Seafood products are in stock
// =========================================

var q4 = ProductList
    .Where(p => p.Category == "Seafood")
    .All(p => p.UnitsInStock > 0);

Console.WriteLine(
    $"All Seafood products in stock: {q4}"
);


// =========================================
// 5. IDs contains 9
// =========================================

int[] ids = { 3, 9, 13, 18 };

bool q5 = ids.Contains(9);

Console.WriteLine(
    $"Contains 9: {q5}"
);


// =========================================
// 6. Group products by Category
// =========================================

var q6 = ProductList
    .GroupBy(p => p.Category);

foreach (var group in q6)
{
    Console.WriteLine(
        $"{group.Key} - {group.Count()}"
    );
}


// =========================================
// 7. Group by Category
// Project Product Names
// =========================================

var q7 = ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        ProductNames = g.Select(p => p.ProductName)
    });

foreach (var group in q7)
{
    Console.WriteLine($"Category: {group.Category}");

    foreach (var name in group.ProductNames)
    {
        Console.WriteLine($"  {name}");
    }
}


// =========================================
// 8. Categories with more than 3 products
// =========================================

var q8 = ProductList
    .GroupBy(p => p.Category)
    .Where(g => g.Count() > 3)
    .Select(g => g.Key);

foreach (var category in q8)
{
    Console.WriteLine(category);
}


// =========================================
// 9. QUERY SYNTAX
// Group Customers by Country
// =========================================

var q9 =
    from customer in CustomerList
    group customer by customer.Country into countryGroup
    select new
    {
        Country = countryGroup.Key,
        Count = countryGroup.Count(),
        TotalOrderValue = 0
    };

foreach (var country in q9)
{
    Console.WriteLine(
        $"{country.Country} - {country.Count} - {country.TotalOrderValue}"
    );
}


// =========================================
// 10. Total Units In Stock
// =========================================

var q10 = ProductList
    .Sum(p => p.UnitsInStock);

Console.WriteLine(
    $"Total Units In Stock: {q10}"
);


// =========================================
// 11. Cheapest and Most Expensive
// =========================================

var cheapest = ProductList
    .Min(p => p.UnitPrice);

var expensive = ProductList
    .Max(p => p.UnitPrice);

Console.WriteLine(
    $"Cheapest: {cheapest}"
);

Console.WriteLine(
    $"Most Expensive: {expensive}"
);


// =========================================
// 12. Distinct Categories
// =========================================

var q12 = ProductList
    .Select(p => p.Category)
    .Distinct();

foreach (var category in q12)
{
    Console.WriteLine(category);
}


// =========================================
// 13. SetA NOT in SetB
// =========================================

int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
int[] setB = { 3, 6, 9, 12, 15, 13 };

var q13 = setA
    .Except(setB);

foreach (var id in q13)
{
    Console.WriteLine(id);
}


// =========================================
// 14. Countries in list1 NOT in list2
// Case-insensitive
// =========================================

string[] list1 =
{
                "Germany",
                "France",
                "UK",
                "Spain"
            };

string[] list2 =
{
                "france",
                "SPAIN",
                "Italy"
            };

var q14 = list1
    .Except(
        list2,
        StringComparer.OrdinalIgnoreCase
    );

foreach (var country in q14)
{
    Console.WriteLine(country);
}


// =========================================
// 15. Dictionary
// =========================================

var q15 = ProductList
    .ToDictionary(p => p.ProductID);

if (q15.TryGetValue(18, out Product product18))
{
    Console.WriteLine(
        $"{product18.ProductID} - {product18.ProductName}"
    );
}


// =========================================
// 16. First product price > 50
// =========================================

var q16 = ProductList
    .First(p => p.UnitPrice > 50);

Console.WriteLine(
    $"{q16.ProductName} - {q16.UnitPrice}"
);


// =========================================
// 17. First product price > 500
// FirstOrDefault
// =========================================

var q17 = ProductList
    .FirstOrDefault(p => p.UnitPrice > 500);

if (q17 == null)
{
    Console.WriteLine("No product found.");
}
else
{
    Console.WriteLine(
        $"{q17.ProductName} - {q17.UnitPrice}"
    );
}


// =========================================
// 18. Multiplication table for 7
// =========================================

var q18 = Enumerable
    .Range(1, 10)
    .Select(x => 7 * x);

foreach (var number in q18)
{
    Console.WriteLine(number);
}


// =========================================
// 19. Even numbers 1 to 30
// =========================================

var q19 = Enumerable
    .Range(1, 30)
    .Where(x => x % 2 == 0);

foreach (var number in q19)
{
    Console.WriteLine(number);
}


// =========================================
// 20. First 3 Product Names
// + First 3 Company Names
// =========================================

var productNames = ProductList
    .Take(3)
    .Select(p => p.ProductName);

var companyNames = CustomerList
    .Take(3)
    .Select(c => c.CompanyName);

var q20 = productNames
    .Concat(companyNames);

foreach (var item in q20)
{
    Console.WriteLine(item);
}


// =========================================
// 21. Pair Product + Customer by position
// =========================================

var q21 = ProductList
    .Take(3)
    .Zip(
        CustomerList.Take(3),
        (product, customer) =>
            $"{product.ProductName} sold to {customer.CompanyName}"
    );

foreach (var item in q21)
{
    Console.WriteLine(item);
}


Console.ReadKey();