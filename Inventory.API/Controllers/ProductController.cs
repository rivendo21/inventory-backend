using Inventory.Application.DTO;
using Inventory.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;


namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDTO dto)
        {
            await _service.CreateProductAsync(dto);
            return Ok("product Created Successfully");
        }

        [HttpGet]

        public async Task<IActionResult> GetAll() { 
        return Ok(await _service.GetProductsAsync());
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id) {
            var product = await _service.GetProductAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteProductAsync(id);

            return Ok("product deleted successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductDTO dto)
        {
            await _service.UpdateProductAsync(id, dto);

            return Ok("Product updated successfully");
        }
    }
}
