using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockFlowAPI.Application.Interfaces
{
    public interface IProductService
    {
        Task<ResponseModel<IEnumerable<ProductDTO>>> GetProducts();
        Task<ResponseModel<ProductDTO>> GetProduct(Guid id);
        Task<ResponseModel<bool>> CreateProduct(CreateProductDTO createProduct);
        Task<ResponseModel<bool>> UpdateProduct(UpdateProductDTO updateProduct);
        Task<ResponseModel<bool>> DeleteProduct(Guid id);
    }
}
