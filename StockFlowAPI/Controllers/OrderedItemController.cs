using Microsoft.AspNetCore.Mvc;
using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.OrderDTOs;
using StockFlowAPI.Application.Interfaces;

namespace StockFlowAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderedItemController : ControllerBase
    {
        private readonly IOrderedItemService _orderedItemService;

        public OrderedItemController(IOrderedItemService orderedItemService)
        {
            _orderedItemService = orderedItemService;
        }

        [HttpDelete("delete-ordered-item")]
        [ProducesResponseType(typeof(ResponseModel<bool>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> DeleteOrderedItemAsync([FromQuery] Guid id)
        {
            var result = await _orderedItemService.DeleteOrderedItem(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResponseModel<OrderedItemDTO>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> GetItemById([FromRoute] Guid id)
        {
            var result = await _orderedItemService.GetItemById(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("order-items/{orderId}")]
        [ProducesResponseType(typeof(ResponseModel<IEnumerable<OrderedItemDTO>>), 200)]
        [ProducesResponseType(typeof(ResponseModel), 400)]
        public async Task<IActionResult> GetItemsByOrderId([FromRoute] Guid orderId)
        {
            var result = await _orderedItemService.GetItemsByOrderId(orderId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
