using EstoqueApi.Data;
using EstoqueApi.DTOs;
using EstoqueApi.Models;
using EstoqueApi.Services.Products;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueApi.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;

        }

        [HttpGet("api/products")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProducts()
        {
            var products =  await _productService.GetAllAsync();
            return Ok(products);

        }

        [HttpGet("api/products/{id}")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProductById(int id)
        {
            var products = await _productService.GetByIdAsync(id);
            return Ok(products);
        }

        [HttpPost("api/products")]
        public async Task<ActionResult> RegisterProduct([FromBody] RegisterProductDto registerProductDto)
        {
            var result = await _productService.RegisterProductAsync(registerProductDto);
            return Ok(result);
        }

        [HttpPut("api/products/{id}")]
        public async Task<ActionResult> UpdateProduct(int id, [FromBody] ProductUpdateDto productUpdateDto)
        {
            var result = await _productService.UpdateProductAsync(id, productUpdateDto);
            return Ok(result);
        }

        [HttpDelete("api/products/{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            return Ok(result);
        }

    }
}
