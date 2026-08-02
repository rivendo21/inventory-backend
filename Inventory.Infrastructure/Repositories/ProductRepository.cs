using System;
using System.Collections.Generic;
using System.Text;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Inventory.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly InventoryContext _context;

        public ProductRepository(InventoryContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product product)
        {
           await  _context.Products.AddAsync(product);
           await  _context.SaveChangesAsync();
        }

        public async Task<List<Product>> GetAllAsync()
        {
          return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id) {
            return await _context.Products.FindAsync(id);
        }

        public async Task UpdateAsync(Product product) {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product) { 
             _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
