using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using GymManagement.Servieces.Interfaces;
using GymManagement.ViewModel.Member;
using System.Linq;
 

namespace GymManagement.Servieces.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if(await _memberRepository.AnyAsync(m => m.Email == createMember.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == createMember.Phone, ct)) return false;

            var member = new Member()
            {
                Name = createMember.Name,
                Email = createMember.Email,
                Phone = createMember.Phone,
                Gender = createMember.Gender,
                DateOfBirth = createMember.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                Address = new Address()
                {
                    BuildingNumber = createMember.BuildingNumber,
                    Street = createMember.Street,
                    City = createMember.City
                },
            };

           return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
          var members = await _memberRepository.GetAllAsync(ct);

           var memberViewModels = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
           var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;
            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
                DateOfBirth = member.DateOfBirth.ToString(),
                
            };
            return memberViewModel;
        }
    }
}
