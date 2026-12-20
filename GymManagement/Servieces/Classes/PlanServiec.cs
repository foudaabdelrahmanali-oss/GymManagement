using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using GymManagement.Servieces.Interfaces;
using GymManagement.ViewModel.Plans;

namespace GymManagement.Servieces.Classes
{
    public class PlanServiec : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanServiec(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<bool> EditPlanAsync(int Id, EditPlanViewModel ViewModel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(Id, ct);

            if (plan == null || !plan.IsActive) return false;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now, ct);

            if (flag) return false;
            plan.Price = ViewModel.Price;
            plan.DurationDays = ViewModel.DurationDays;
            plan.Description = ViewModel.Description;
            plan.UpdatAt = DateTime.Now;
           var result = await _planRepository.UpdateAsync(ct);
            if(result > 0) return true;
            return false;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,
            });
            return planViewModel;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int Id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(Id, ct);

            if (plan == null || !plan.IsActive) return null;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now, ct);

            if (flag) return null;

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

            return planViewModel;
        }

        public async Task<bool> ToggelActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan == null) return false;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (flag) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatAt = DateTime.Now;
           return await _planRepository.UpdateAsync(ct) > 0;
        }
    }

}
