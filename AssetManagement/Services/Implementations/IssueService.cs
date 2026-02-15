using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AssetManagement.Data;
using AssetManagement.Services.Interfaces;

namespace AssetManagement.Services.Implementations
{
    public class IssueService : IIssueService
    {
        private readonly ApplicationDbContext _db;

        public IssueService(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task LogIssueAsync(int assetId, int reportedByUserId, string description, bool requiresRepair)
        {
            var p = new[]
            {
                new SqlParameter("@AssetID", assetId),
                new SqlParameter("@ReportedByUserID", reportedByUserId),
                new SqlParameter("@Description", (object?)description ?? DBNull.Value),
                new SqlParameter("@RequiresRepair", requiresRepair)
            };

            return _db.Database.ExecuteSqlRawAsync("EXEC sp_LogIssue @AssetID, @ReportedByUserID, @Description, @RequiresRepair", p);
        }
    }
}
