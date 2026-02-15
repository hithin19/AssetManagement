using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AssetManagement.Data;
using AssetManagement.Services.Interfaces;

namespace AssetManagement.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _db;

        public ReportService(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task GenerateReportAsync(string scope)
        {
            var p = new[]
            {
                new SqlParameter("@Scope", (object?)scope ?? DBNull.Value)
            };

            return _db.Database.ExecuteSqlRawAsync("EXEC sp_GenerateReport @Scope", p);
        }
    }
}
