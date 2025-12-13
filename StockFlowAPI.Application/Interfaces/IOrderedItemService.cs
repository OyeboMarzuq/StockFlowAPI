using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.OrderDTOs;

namespace StockFlowAPI.Application.Interfaces
{
    public interface IOrderedItemService
    {
        Task<ResponseModel<IEnumerable<OrderedItemDTO>>> GetItemsByOrderId(Guid orderId);
        Task<ResponseModel<OrderedItemDTO>> GetItemById(Guid orderedItemId);
        Task<ResponseModel<bool>> DeleteOrderedItem(Guid orderedItemId);
    }
}
