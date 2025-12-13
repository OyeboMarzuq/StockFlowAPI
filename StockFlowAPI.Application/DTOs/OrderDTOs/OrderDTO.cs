using StockFlowAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockFlowAPI.Application.DTOs.OrderDTOs
{
    public class OrderDTO
    {
        public Guid OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public int Quantity { get; set; }

        public List<OrderedItem> Items { get; set; }
    }
}
