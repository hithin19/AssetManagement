using System;
using System.Threading.Tasks;

namespace AssetManagement.Services.Interfaces
{
    public interface IMaintenanceService
    {
        Task CompleteMaintenanceAsync(int maintenanceId, DateTime completedDate);
    }
}
