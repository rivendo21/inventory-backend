using Inventory.Application.DTO;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

namespace Inventory.Application.Services
{
    public class InventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductRepository _productRepository;

        public InventoryService(
            IInventoryRepository inventoryRepository,
            IProductRepository productRepository)
        {
            _inventoryRepository = inventoryRepository;
            _productRepository = productRepository;
        }


        public async Task StockInAsync(StockTransactionDTO dto)
        {
            var product = await _productRepository.GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                return;
            }


            product.IncreaseStock(dto.Quantity);


            var transaction = new InventoryTransactions(
                dto.ProductId,
                dto.Quantity,
                TransactionType.StockIn
            );


            await _inventoryRepository.AddAsync(transaction);
        }

        public async Task StockOutAsync(StockTransactionDTO dto)
        {
            var product = await _productRepository.GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                return;
            }

            product.DecreaseStock(dto.Quantity);

            await _productRepository.UpdateAsync(product);


            var transaction = new InventoryTransactions(
                dto.ProductId,
                -dto.Quantity,
                TransactionType.StockOut
            );


            await _inventoryRepository.AddAsync(transaction);
        }
        public async Task<List<InventoryTransactionDTO>> GetProductTransactionsAsync(int productId)
        {
            var transactions = await _inventoryRepository.GetByProductIdAsync(productId);

            return transactions.Select(t => new InventoryTransactionDTO
            {
                Id = t.Id,
                ProductId = t.ProductId,
                Quantity = t.Quantity,
                Type = t.Type,
                CreatedAt = t.CreatedAt
            }).ToList();
        }
    }
}