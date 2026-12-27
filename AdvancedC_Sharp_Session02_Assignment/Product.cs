using System;

namespace AdvancedC_Sharp_Session02_Assignment
{
    // Starter model from the assignment.
    // One Product object stores the data of a single item in the store.
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // "Electronics", "Clothing", "Food", "Books"
        public double Price { get; set; }
        public int Stock { get; set; }
    }
}
