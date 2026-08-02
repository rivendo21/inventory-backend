using Inventory.Application.DTO;
using Inventory.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly InventoryService _inventoryService;

        public InventoryController(InventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }


        [HttpPost("stock-in")]
        public async Task<IActionResult> StockIn(StockTransactionDTO dto)
        {
            await _inventoryService.StockInAsync(dto);

            return Ok("Stock added successfully.");
        }

        [HttpPost("stock-out")]
        public async Task<IActionResult> StockOut(StockTransactionDTO dto)
        {
            await _inventoryService.StockOutAsync(dto);

            return Ok("Stock removed successfully.");
        }

        [HttpGet("transactions/{productId}")]
        public async Task<IActionResult> GetTransactions(int productId)
        {
            var transactions = await _inventoryService
                .GetProductTransactionsAsync(productId);

            return Ok(transactions);
        }
    }
}