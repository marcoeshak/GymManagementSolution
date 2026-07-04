using GymManagement.BLL.ViewModels.Plans;
using GymManagement.Models;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct);
        Task<Plan?> GetPlanByIdAsync(int planId, CancellationToken ct);
        Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int planId, PlanToUpdateViewModel model, CancellationToken ct);
        Task<bool> ToggleActivationAsync(int planId, CancellationToken ct);
    }
}
