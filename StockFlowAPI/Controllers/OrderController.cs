using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockFlowAPI.Application.DTOs.OrderDTO;
using StockFlowAPI.Application.DTOs.OrderDTOs;
using StockFlowAPI.Application.Interfaces;

namespace StockFlowAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO request)
        {
            var result = await _orderService.CreateOrder(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("update-order/{id}")]
        public async Task<IActionResult> UpdateOrder([FromBody] UpdateOrderDTO request)
        {
            var result = await _orderService.UpdateOrder(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("delete-order")]
        public async Task<IActionResult> DeleteOrder([FromQuery] Guid Orderid)
        {
            var result = await _orderService.DeleteOrder(Orderid);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder([FromRoute] Guid Orderid)
        {
            var result = await _orderService.GetOrder(Orderid);
            return StatusCode(result.StatusCode, result);
        }
    }
}
