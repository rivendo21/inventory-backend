using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.DTO
{
    public class UpdateProductDTO
    {
        public string Name {  get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int MinimumStock { get; set; }
    }
}
