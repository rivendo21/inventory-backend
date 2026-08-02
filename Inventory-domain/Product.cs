using System; //data types
using System.Collections.Generic; // lists and dictionaries
using System.Text; //encoding,string concatenation , json , regularexpressions


namespace Inventory.Domain.Entities
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

        public string SKU { get; private set; } = string.Empty;

        public decimal Price {  get; private set; } 

        public int Quantity { get; private set; }

        public int MinimumStock { get; private set; }

        public Product(string name, string sKU, decimal price , int quantity , int minimumStock)
        {
            if(name == null) throw new ArgumentNullException("name is required");
            if (sKU == null) throw new ArgumentNullException("sku is required");
            if (price < 0) throw new ArgumentOutOfRangeException("price cant be negative");
            if (quantity < 0) throw new ArgumentOutOfRangeException("quantity cant be negative");
            if (minimumStock < 0) throw new ArgumentOutOfRangeException("minimum stock cannot be negative");
            
            Name = name;
            SKU = sKU;
            Price = price;
            Quantity = quantity;
            MinimumStock = minimumStock;
        }

        public void Update(string name,string sKU,decimal price,int minimumStock) {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(sKU))
                throw new ArgumentException("SKU is required.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (minimumStock < 0)
                throw new ArgumentException("Minimum stock cannot be negative.");

            Price = price;
            Name = name;
            SKU = sKU;
            MinimumStock=minimumStock;
        }

        public void Rename(string newName)
        {
            if (newName == null) throw new ArgumentNullException("name cant be empty");

            Name = newName;
        }

        public void IncreaseStock(int quantity) {
            if (quantity < 0) throw new ArgumentException("quantity cant be increased by negative");

            Quantity += quantity;
        }

        public void DecreaseStock(int quantity) {
            if (quantity < 0) throw new ArgumentException("quantity cant be decreased by negative");

            if (quantity > Quantity) throw new ArgumentException("not enough stock");

            Quantity -= quantity; 
        }
    }
}
