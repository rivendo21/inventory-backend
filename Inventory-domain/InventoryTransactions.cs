using Inventory.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Entities
{
    public class InventoryTransactions
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }

        public Product Product { get; private set; }
        public int Quantity { get; private set; }

        public TransactionType Type { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public InventoryTransactions(int productId,int quantity,TransactionType type) {

            if (quantity == 0) throw new ArgumentException("quantity cannot be zero");

            ProductId = productId;
            Quantity = quantity;
            Type = type;
            CreatedAt = DateTime.UtcNow;
            
        }
    }
}
