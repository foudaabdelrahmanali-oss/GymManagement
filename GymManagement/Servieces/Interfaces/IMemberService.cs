using GymManagement.Entities;
using GymManagement.ViewModel.Member;

namespace GymManagement.Servieces.Interfaces
{
    public interface IMemberService
    {
       Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?>GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);

    }
}
