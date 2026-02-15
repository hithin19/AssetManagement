using System.Threading.Tasks;

namespace AssetManagement.Services.Interfaces
{
    public interface IIssueService
    {
        Task LogIssueAsync(int assetId, int reportedByUserId, string description, bool requiresRepair);
    }
}
