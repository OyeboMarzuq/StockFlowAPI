using StockFlowAPI.Application.DTOs.OrderDTOs;
using StockFlowAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockFlowAPI.Application.DTOs.OrderDTO
{
    public class CreateOrderDTO
    {
        public Guid OrderId { get; set; }
        [Required(ErrorMessage = "Order items are required.")]
        public List<OrderedItem> Items { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }

    }
}
