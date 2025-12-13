using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.OrderDTO;
using StockFlowAPI.Application.DTOs.OrderDTOs;
using StockFlowAPI.Application.Interfaces;
using StockFlowAPI.Domain.Entities;
using StockFlowAPI.Persistence.Context;

namespace StockFlowAPI.Persistence.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderService(ApplicationDbContext dbContext, ILogger<OrderService> logger)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseModel<bool>> CreateOrder(CreateOrderDTO createOrder)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var order = new Order
                {
                    OrderId = Guid.NewGuid(),
                    CreatedAt = DateTime.UtcNow,
                    Items = new List<OrderedItem>()
                };

                decimal totalAmount = 0;

                foreach (var item in createOrder.Items)
                {
                    var product = await _dbContext.Products
                        .FirstOrDefaultAsync(p => p.ProductId == item.ProductId);

                    if (product == null)
                        return ResponseModel<bool>.Failure("One or more products do not exist.");

                    if (product.StockQuantity < item.Quantity)
                        return ResponseModel<bool>.Failure(
                            $"Insufficient stock for product: {product.Name}");

                    product.StockQuantity -= item.Quantity;

                    var orderedItem = new OrderedItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    };

                    totalAmount += orderedItem.Quantity * orderedItem.UnitPrice;
                    order.Items.Add(orderedItem);
                }

                order.TotalAmount = totalAmount;

                await _dbContext.Orders.AddAsync(order);
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return ResponseModel<bool>.Success(true, "Order placed successfully");
            }
            catch
            {
                await transaction.RollbackAsync();
                return ResponseModel<bool>.Failure("Order failed. Please try again.");
            }
        }


        public async Task<ResponseModel<bool>> DeleteOrder(Guid Orderid)
        {
            var order = await _dbContext.Orders.FindAsync(Orderid);

            if (order == null)
                return ResponseModel<bool>.Success(false, "Order not found");

            _dbContext.Orders.Remove(order);

            if (await _dbContext.SaveChangesAsync() > 0)
                return ResponseModel<bool>.Success(true, "Order deleted successfully");

            return ResponseModel<bool>.Failure("Failed to delete order");
        }

        public async Task<ResponseModel<OrderDTO>> GetOrder(Guid Orderid)
        {
            var order = await _dbContext.Orders
                .Where(x => x.Id == Orderid)
                .Select(x => new OrderDTO
                {
                    OrderId = x.OrderId,
                    Items = x.Items,
                    Quantity = x.Quantity,
                    TotalAmount = x.TotalAmount,
                }).FirstOrDefaultAsync();

            if (order == null)
                return ResponseModel<OrderDTO>.Failure("Order not found");

            return ResponseModel<OrderDTO>.Success(order);
        }

        public async Task<ResponseModel<bool>> UpdateOrder(UpdateOrderDTO updateOrder)
        {
            var order = await _dbContext.Orders.FindAsync(updateOrder.OrderId);

            if (order == null)
                return ResponseModel<bool>.Success(false, "Order not found");

            order.Items = updateOrder.Items;
            order.Quantity = updateOrder.Quantity;
            order.TotalAmount = updateOrder.TotalAmount;

            _dbContext.Orders.Update(order);

            if (await _dbContext.SaveChangesAsync() > 0)
                return ResponseModel<bool>.Success(true, "Order updated successfully");

            return ResponseModel<bool>.Failure("Failed to update order");
        }
    }
}
