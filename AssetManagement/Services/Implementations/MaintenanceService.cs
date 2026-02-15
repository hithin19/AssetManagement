using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AssetManagement.Data;
using AssetManagement.Services.Interfaces;

namespace AssetManagement.Services.Implementations
{
    public class MaintenanceService : IMaintenanceService
    {
        private readonly ApplicationDbContext _db;

        public MaintenanceService(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task CompleteMaintenanceAsync(int maintenanceId, DateTime completedDate)
        {
            var p = new[]
            {
                new SqlParameter("@MaintenanceID", maintenanceId),
                new SqlParameter("@CompletedDate", completedDate)
            };

            return _db.Database.ExecuteSqlRawAsync("EXEC sp_CompleteMaintenance @MaintenanceID, @CompletedDate", p);
        }
    }
}
