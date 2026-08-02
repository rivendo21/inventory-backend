using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.DTO
{
    public class ProductDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public int MinimumStock { get; set; }
    }
}
