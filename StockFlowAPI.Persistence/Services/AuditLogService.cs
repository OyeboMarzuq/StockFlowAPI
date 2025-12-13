using Microsoft.EntityFrameworkCore;
using StockFlowAPI.Application.Common.Responses;
using StockFlowAPI.Application.DTOs.Auditory;
using StockFlowAPI.Application.Interfaces;
using StockFlowAPI.Domain.Entities;
using StockFlowAPI.Persistence.Context;

namespace StockFlowAPI.Persistence.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly ApplicationDbContext _context;

        public AuditLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(AuditLogDTO auditLogDto)
        {
            var log = new AuditLog
            {
                UserName = auditLogDto.UserName,
                Action = auditLogDto.Action,
                TableName = auditLogDto.TableName,
                RecordId = auditLogDto.RecordId,
                NewValues = auditLogDto.NewValues,
                Timestamp = DateTime.UtcNow
            };

            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task<ResponseModel<List<AuditLog>>> GetAllAuditLogsAsync()
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(x => x.Timestamp)
                .ToListAsync();

            return new ResponseModel<List<AuditLog>>
            {
                IsSuccessful = true,
                Message = "Audit logs fetched successfully",
                Data = logs,
                StatusCode = 200
            };
        }
    }
}