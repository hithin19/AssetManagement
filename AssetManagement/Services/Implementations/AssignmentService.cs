using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AssetManagement.Data;
using AssetManagement.Services.Interfaces;

namespace AssetManagement.Services.Implementations
{
    public class AssignmentService : IAssignmentService
    {
        private readonly ApplicationDbContext _db;

        public AssignmentService(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task AssignAssetAsync(int assetId, int assignedToUserId, DateTime assignedDate, string location)
        {
            var p = new[]
            {
                new SqlParameter("@AssetID", assetId),
                new SqlParameter("@AssignedToUserID", assignedToUserId),
                new SqlParameter("@AssignedDate", assignedDate),
                new SqlParameter("@Location", (object?)location ?? DBNull.Value)
            };

            return _db.Database.ExecuteSqlRawAsync("EXEC sp_AssignAsset @AssetID, @AssignedToUserID, @AssignedDate, @Location", p);
        }

        public Task ReturnAssetAsync(int assignmentId, DateTime returnDate)
        {
            var p = new[]
            {
                new SqlParameter("@AssignmentID", assignmentId),
                new SqlParameter("@ReturnDate", returnDate)
            };

            return _db.Database.ExecuteSqlRawAsync("EXEC sp_ReturnAsset @AssignmentID, @ReturnDate", p);
        }
    }
}
