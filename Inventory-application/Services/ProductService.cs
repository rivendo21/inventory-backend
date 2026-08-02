using System;
using System.Collections.Generic;
using System.Text;
using Inventory.Application.DTO;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
namespace Inventory.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productrepository;

        public ProductService(IProductRepository productrepository)
        {
            _productrepository = productrepository;
        }

        public async Task CreateProductAsync(CreateProductDTO dto)
        {
            Product product = new Product(dto.Name,dto.SKU,dto.Price,dto.Quantity,dto.MinimumStock);
            await _productrepository.AddAsync(product);
        }

        public async Task<List<ProductDTO>> GetProductsAsync() { 
           var products = await _productrepository.GetAllAsync();
            return products.Select(p => new ProductDTO { 
            Id = p.Id,
            Name = p.Name,
            SKU = p.SKU,
            Price = p.Price,
            Quantity = p.Quantity,
            MinimumStock = p.MinimumStock,
            }).ToList();
        }

        public async Task<ProductDTO?> GetProductAsync(int id) { 
          var product = await _productrepository.GetByIdAsync(id);

            if (product == null) { 
            return null;
            }


            return new ProductDTO
            {

                Name = product.Name,
                SKU = product.SKU,
                Price = product.Price,
                Quantity = product.Quantity,
                MinimumStock = product.MinimumStock,
            };
        }

        public async Task UpdateProductAsync(int id , UpdateProductDTO dto)
        {
            var product = await _productrepository.GetByIdAsync(id);

            if (product == null)
            {
                return;
            }

            product.Update(dto.Name, dto.SKU, dto.Price, dto.MinimumStock);

            await _productrepository.UpdateAsync(product);
        }


        public async Task DeleteProductAsync(int id) {

            var product = await _productrepository.GetByIdAsync(id);

            if(product == null)
            {
                return;
            }

            await _productrepository.DeleteAsync(product);
        }

     
    }
}
