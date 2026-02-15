using System.Threading.Tasks;

namespace AssetManagement.Services.Interfaces
{
    public interface IReportService
    {
        Task GenerateReportAsync(string scope);
    }
}
