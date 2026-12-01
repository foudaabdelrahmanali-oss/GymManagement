using GymManagement.Entities.Enums;

namespace GymManagement.Entities
{
    public class Member : GymUser
    {  
       public string? Photo { get; set; }
        public ICollection<Member> Plans { get; set; }

    }
}
