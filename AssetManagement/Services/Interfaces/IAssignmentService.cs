using System;
using System.Threading.Tasks;

namespace AssetManagement.Services.Interfaces
{
    public interface IAssignmentService
    {
        Task AssignAssetAsync(int assetId, int assignedToUserId, DateTime assignedDate, string location);
        Task ReturnAssetAsync(int assignmentId, DateTime returnDate);
    }
}
