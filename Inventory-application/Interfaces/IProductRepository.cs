using System;
using System.Collections.Generic;
using System.Text;

using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);

    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
}
