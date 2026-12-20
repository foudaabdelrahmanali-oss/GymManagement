using GymManagement.Entities;
using GymManagement.ViewModel.Plans;

namespace GymManagement.Servieces.Interfaces
{
    public interface IPlanService
    {

        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int Id, CancellationToken ct = default);
       Task<bool> EditPlanAsync(int Id, EditPlanViewModel ViewModel, CancellationToken ct = default);

        Task<bool> ToggelActivationAsync(int id, CancellationToken ct = default);

    }
}
