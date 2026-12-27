using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session02_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = ProductCatalog.Create();

            RunSmartProductSearch(catalog);
            RunCustomReportGenerator(catalog);
        }

        // -------------------------------------------------------
        // Task 01 : Smart Product Search
        // One method, many searches. Each lambda is a different rule.
        // -------------------------------------------------------
        static void RunSmartProductSearch(List<Product> catalog)
        {
            Console.WriteLine("--- Electronics ---");
            // Func<Product, bool>: keep the product when Category is Electronics.
            List<Product> electronics = ProductProcessor.SearchProducts(
                catalog,
                product => product.Category == "Electronics");
            PrintSearchResults(electronics);

            Console.WriteLine();
            Console.WriteLine("--- Under $50 ---");
            List<Product> under50 = ProductProcessor.SearchProducts(
                catalog,
                product => product.Price < 50);
            PrintSearchResults(under50);

            Console.WriteLine();
            Console.WriteLine("--- In Stock ---");
            List<Product> inStock = ProductProcessor.SearchProducts(
                catalog,
                product => product.Stock > 0);
            PrintSearchResults(inStock);

            Console.WriteLine();
            Console.WriteLine("--- Clothing Under $100 ---");
            List<Product> clothingUnder100 = ProductProcessor.SearchProducts(
                catalog,
                product => product.Category == "Clothing" && product.Price < 100);
            PrintSearchResults(clothingUnder100);
        }

        // -------------------------------------------------------
        // Task 03 : Custom Report Generator
        // The reporting methods stay the same. Only the lambda changes.
        // -------------------------------------------------------
        static void RunCustomReportGenerator(List<Product> catalog)
        {
            Console.WriteLine();
            Console.WriteLine("--- Short Report ---");
            // Action<Product>: print a short line and return nothing.
            ProductProcessor.PrintReport(
                catalog,
                product => Console.WriteLine($"{product.Name} - ${product.Price}"));

            Console.WriteLine();
            Console.WriteLine("--- Detailed Report ---");
            ProductProcessor.PrintReport(
                catalog,
                product => Console.WriteLine(
                    $"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock: {product.Stock}"));

            Console.WriteLine();
            Console.WriteLine("--- Summary List ---");
            // Func<Product, string>: turn each product into a short summary string.
            List<string> summaryList = ProductProcessor.TransformProducts(
                catalog,
                product => $"{product.Name} (${product.Price})");

            foreach (string summary in summaryList)
            {
                Console.WriteLine(summary);
            }

            Console.WriteLine();
            Console.WriteLine("--- Price Labels ---");
            // Another Func<Product, string>: turn each product into a price label.
            List<string> priceLabels = ProductProcessor.TransformProducts(
                catalog,
                product => product.Price > 100 ? "Expensive!" : "Affordable");

            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}: {priceLabels[i]}");
            }

            Console.WriteLine();
            Console.WriteLine("--- Low-Stock Alert ---");
            // Predicate<Product>: keep products whose Stock is less than 20.
            List<Product> lowStockProducts = ProductProcessor.FilterProducts(
                catalog,
                product => product.Stock < 20);

            foreach (Product product in lowStockProducts)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            }
        }

        static void PrintSearchResults(List<Product> products)
        {
            foreach (Product product in products)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} (Stock: {product.Stock})");
            }
        }
    }
}
