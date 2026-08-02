using Inventory.Domain.Enums;

namespace Inventory.Application.DTO
{
    public class InventoryTransactionDTO
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public TransactionType Type { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}