using Microsoft.EntityFrameworkCore;
using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.Auditory;
using StockFlowAPI.Application.DTOs.ProductDTOs;
using StockFlowAPI.Application.Interfaces;
using StockFlowAPI.Domain.Entities;
using StockFlowAPI.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockFlowAPI.Persistence.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IAuditLogService _auditLogService;

        public ProductService(ApplicationDbContext dbContext, IAuditLogService auditLogService)
        {
            _dbContext = dbContext;
            _auditLogService = auditLogService;
        }

        public async Task<ResponseModel<bool>> CreateProduct(CreateProductDTO createProduct)
        {
            var product = new Product
            {
                ProductId = Guid.NewGuid(),
                Name = createProduct.Name,
                Description = createProduct.Description,
                Price = createProduct.Price,
                StockQuantity = createProduct.StockQuantity,
            };

            await _dbContext.Products.AddAsync(product);

            await _auditLogService.LogAsync(new AuditLogDTO
            {
                UserName = $"Name: {product.Name}",
                Action = "Create",
                TableName = "Products",
                RecordId = product.Id,
                NewValues = $"Name: {product.Name}, Price: {product.Price}"
            });

            if (await _dbContext.SaveChangesAsync() > 0)
            {
                return ResponseModel<bool>.Success(true, "Product Created Successfully");
            }
            return ResponseModel<bool>.Failure("Failed to add product");
        }

        public async Task<ResponseModel<bool>> DeleteProduct(Guid id)
        {
            var getProduct = await _dbContext.Products.FindAsync(id);

            if (getProduct == null)
            {
                return ResponseModel<bool>.Success(false, "Product not found.");
            }

            _dbContext.Products.Remove(getProduct);

            await _auditLogService.LogAsync(new AuditLogDTO
            {
                UserName = $"Name: {getProduct.Name}",
                Action = "Delete",
                TableName = "Products",
                RecordId = getProduct.Id,
                NewValues = $"Name: {getProduct.Name}, Price: {getProduct.Price}"
            });

            if (await _dbContext.SaveChangesAsync() > 0)
            {
                return ResponseModel<bool>.Success(true, "Product deleted Successfully");
            }
            return ResponseModel<bool>.Failure("Failed to delete product");
        }

        public async Task<ResponseModel<ProductDTO>> GetProduct(Guid id)
        {

            var getProduct = await _dbContext.Products.FindAsync(id);

            if (getProduct == null)
            {
                return ResponseModel<ProductDTO>.Success(new ProductDTO(), "Product not found.");
            }

            var product = await _dbContext.Products
                .Where(x => x.Id == id)
                .Select(x => new ProductDTO
                {
                    ProductId = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price,
                    StockQuantity = x.StockQuantity
                }).FirstOrDefaultAsync();

            if (product == null)
            {
                return ResponseModel<ProductDTO>.Failure("Failed to get product");
            }

            return ResponseModel<ProductDTO>.Success(product);
        }

        public async Task<ResponseModel<IEnumerable<ProductDTO>>> GetProducts()
        {

            var products = await _dbContext.Products
                .Select(x => new ProductDTO
                {
                    ProductId = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price,
                    StockQuantity = x.StockQuantity
                }).ToListAsync();

            if (products.Count > 0)
                return ResponseModel<IEnumerable<ProductDTO>>.Success(products);

            return ResponseModel<IEnumerable<ProductDTO>>.Failure("No product found");
        }

        public async Task<ResponseModel<bool>> UpdateProduct(UpdateProductDTO updateProduct)
        {
            if (updateProduct == null)
            {
                return ResponseModel<bool>.Failure("Invalid request");
            }

            var getProduct = await _dbContext.Products.FindAsync(updateProduct.ProductId);

            if (getProduct == null)
            {
                return ResponseModel<bool>.Success(false, "Product not found.");
            }

            getProduct.Name = updateProduct.Name;
            getProduct.Price = updateProduct.Price;
            getProduct.Description = updateProduct.Description;
            getProduct.StockQuantity = updateProduct.StockQuantity;

            _dbContext.Products.Update(getProduct);

            await _auditLogService.LogAsync(new AuditLogDTO
            {
                UserName = $"Name: {getProduct.Name}",
                Action = "Update",
                TableName = "Products",
                RecordId = getProduct.Id,
                NewValues = $"Name: {getProduct.Name}, Price: {getProduct.Price}"
            });

            if (await _dbContext.SaveChangesAsync() > 0)
            {
                return ResponseModel<bool>.Success(true, "Product updated Successfully");
            }

            return ResponseModel<bool>.Failure("Failed to update product");
        }
    }
}
