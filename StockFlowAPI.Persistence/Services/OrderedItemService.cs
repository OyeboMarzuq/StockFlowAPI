using Microsoft.EntityFrameworkCore;
using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.OrderDTOs;
using StockFlowAPI.Application.Interfaces;
using StockFlowAPI.Persistence.Context;

namespace StockFlowAPI.Persistence.Services
{
    public class OrderedItemService : IOrderedItemService
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderedItemService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseModel<IEnumerable<OrderedItemDTO>>> GetItemsByOrderId(Guid orderId)
        {
            var items = await _dbContext.OrderedItems
                .Where(x => x.OrderId == orderId)
                .Select(x => new OrderedItemDTO
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice
                })
                .ToListAsync();

            if (!items.Any())
                return ResponseModel<IEnumerable<OrderedItemDTO>>
                    .Failure("No ordered items found for this order");

            return ResponseModel<IEnumerable<OrderedItemDTO>>.Success(items);
        }

        public async Task<ResponseModel<OrderedItemDTO>> GetItemById(Guid orderedItemId)
        {
            var item = await _dbContext.OrderedItems
                .Where(x => x.Id == orderedItemId)
                .Select(x => new OrderedItemDTO
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice
                })
                .FirstOrDefaultAsync();

            if (item == null)
                return ResponseModel<OrderedItemDTO>.Failure("Ordered item not found");

            return ResponseModel<OrderedItemDTO>.Success(item);
        }

        public async Task<ResponseModel<bool>> DeleteOrderedItem(Guid orderedItemId)
        {
            var item = await _dbContext.OrderedItems.FindAsync(orderedItemId);

            if (item == null)
                return ResponseModel<bool>.Failure("Ordered item not found");

            _dbContext.OrderedItems.Remove(item);

            if (await _dbContext.SaveChangesAsync() > 0)
                return ResponseModel<bool>.Success(true, "Ordered item deleted");

            return ResponseModel<bool>.Failure("Failed to delete ordered item");
        }
    }
}
