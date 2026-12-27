using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session02_Assignment
{
    // These methods stay generic on purpose.
    // The caller plugs in the behavior (search rule, print format, transform, filter)
    // so we can add new rules later without editing these methods.
    public static class ProductProcessor
    {
        // Task 01
        // Func<Product, bool> means: take one Product, return true or false.
        // SearchProducts does not know the rule. It only asks the delegate:
        // "Does this product match?" If yes, the product is kept.
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> matchedProducts = new List<Product>();

            foreach (Product product in products)
            {
                if (filter(product))
                {
                    matchedProducts.Add(product);
                }
            }

            return matchedProducts;
        }

        // Task 03.1
        // Action<Product> means: take one Product and do something with it.
        // Action does not return a value. Here the caller decides what to print.
        public static void PrintReport(List<Product> products, Action<Product> printAction)
        {
            foreach (Product product in products)
            {
                printAction(product);
            }
        }

        // Task 03.2
        // Func<Product, string> means: take one Product and return a new string.
        // The method itself does not decide the text. The caller does.
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
        {
            List<string> transformedValues = new List<string>();

            foreach (Product product in products)
            {
                transformedValues.Add(transformer(product));
            }

            return transformedValues;
        }

        // Task 03.3
        // Predicate<Product> also means: take one Product, return true or false.
        // It is the older built-in filter delegate. List<T>.FindAll uses this type.
        // Func<Product, bool> and Predicate<Product> do the same job,
        // but they are different types, so the assignment asks for Predicate here.
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> matchedProducts = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    matchedProducts.Add(product);
                }
            }

            return matchedProducts;
        }
    }
}
