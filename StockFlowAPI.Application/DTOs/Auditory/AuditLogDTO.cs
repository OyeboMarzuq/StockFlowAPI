using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockFlowAPI.Application.DTOs.Auditory
{
    public class AuditLogDTO
    {
        public string UserName { get; set; }
        public string Action { get; set; }
        public string TableName { get; set; }
        public Guid RecordId { get; set; }
        public string NewValues { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
