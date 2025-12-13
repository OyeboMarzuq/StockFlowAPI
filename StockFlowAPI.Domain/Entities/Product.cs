using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockFlowAPI.Domain.Entities
{
    public class Product: BaseEntity
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public Decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
