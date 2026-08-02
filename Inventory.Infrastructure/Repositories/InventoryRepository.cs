using System;
using System.Collections.Generic;
using System.Text;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly InventoryContext _context;

        public InventoryRepository(InventoryContext context)
        {
            _context = context;
        }

        public async Task AddAsync(InventoryTransactions transaction)
        {
            await _context.InventoryTransaction.AddAsync(transaction);
                await _context.SaveChangesAsync();
        }

        public async Task<List<InventoryTransactions>> GetByProductIdAsync(int productId)
        {
            return await _context.InventoryTransaction
                .Where(t => t.ProductId == productId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
