using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.ProductDTOs;
using StockFlowAPI.Application.Interfaces;

namespace StockFlowAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IAuditLogService _auditLogService;
    

    public ProductController(IProductService productService, IAuditLogService auditLogService)
        {
            _productService = productService;
            _auditLogService = auditLogService;
        }

        [HttpPost("create-product")]
        [ProducesResponseType(typeof(ResponseModel<bool>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> AddProductAsync([FromBody] CreateProductDTO request)
        {
            var result = await _productService.CreateProduct(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("update-product/{id}")]
        [ProducesResponseType(typeof(ResponseModel<bool>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> UpdateProductAsync([FromBody] UpdateProductDTO request)
        {
            var result = await _productService.UpdateProduct(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-product")]
        [ProducesResponseType(typeof(ResponseModel<bool>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> DeleteProductAsync([FromQuery] Guid id)
        {
            var result = await _productService.DeleteProduct(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResponseModel<ProductDTO>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> GetProductAsync([FromRoute] Guid id)
        {
            var result = await _productService.GetProduct(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("products")]
        [ProducesResponseType(typeof(ResponseModel<IEnumerable<ProductDTO>>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> GetProductsAsync()
        {
            var result = await _productService.GetProducts();
            return StatusCode(result.StatusCode, result);
        }
    }
}
