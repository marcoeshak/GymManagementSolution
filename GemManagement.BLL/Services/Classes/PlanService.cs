using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Plans;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.Models;

namespace GymManagement.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;

        public PlanService(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct)
            => await _planRepository.GetAllAsync(ct: ct);

        public async Task<Plan?> GetPlanByIdAsync(int planId, CancellationToken ct)
            => await _planRepository.GetByIdAsync(planId, ct);

        public async Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);

            if (plan is null) return null;

            return new PlanToUpdateViewModel
            {
                PlanName     = plan.Name,
                DurationDays = plan.DurationDays,
                Price        = plan.Price,
                Description  = plan.Description
            };
        }

        public async Task<bool> UpdatePlanAsync(int planId, PlanToUpdateViewModel model, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);

            if (plan is null) return false;

            plan.DurationDays = model.DurationDays;
            plan.Price        = model.Price;
            plan.Description  = model.Description;
            plan.UpdatedAt    = DateTime.UtcNow;

            var count = await _planRepository.UpdateAsync(plan, ct);
            return count > 0;
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);

            if (plan is null) return false;

            plan.IsActive  = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            var count = await _planRepository.UpdateAsync(plan, ct);
            return count > 0;
        }
    }
}
