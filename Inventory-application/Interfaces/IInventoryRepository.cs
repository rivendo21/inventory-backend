using System;
using System.Collections.Generic;
using System.Text;
using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces
{
    public interface IInventoryRepository
    {
        Task AddAsync(InventoryTransactions transaction);
        Task<List<InventoryTransactions>> GetByProductIdAsync(int productId);
    }
}
