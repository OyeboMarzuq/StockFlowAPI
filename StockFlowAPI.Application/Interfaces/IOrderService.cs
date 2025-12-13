using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.OrderDTO;
using StockFlowAPI.Application.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockFlowAPI.Application.Interfaces
{
    public interface IOrderService
    {
        Task<ResponseModel<OrderDTO>> GetOrder(Guid Orderid);
        Task<ResponseModel<bool>> CreateOrder(CreateOrderDTO createOrder);
        Task<ResponseModel<bool>> UpdateOrder(UpdateOrderDTO updateOrder);
        Task<ResponseModel<bool>> DeleteOrder(Guid Orderid);
    }
}
