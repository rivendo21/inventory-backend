using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Entities;

namespace Inventory.Infrastructure.Data
{
    public class InventoryContext : DbContext
    {
        
        public InventoryContext(DbContextOptions<InventoryContext> options)
            : base(options)
        {
        }

        
        public DbSet<Product> Products { get; set; }
        public DbSet<InventoryTransactions> InventoryTransaction { get; set; }
    }
}