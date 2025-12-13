using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.Auditory;
using StockFlowAPI.Domain.Entities;

namespace StockFlowAPI.Application.Interfaces
{
    public interface IAuditLogService
    {
        Task<ResponseModel<List<AuditLog>>> GetAllAuditLogsAsync();
        Task LogAsync(AuditLogDTO auditLogDto);
    }
}
