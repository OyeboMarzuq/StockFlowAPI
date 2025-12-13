using StockFlowAPI.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace StockFlowAPI.Application.DTOs.OrderDTOs
{
    public class UpdateOrderDTO
    {
        [Required(ErrorMessage = "Order ID is required.")]
        public Guid OrderId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Order items are required.")]
        public List<OrderedItem> Items { get; set; }
    }
}
