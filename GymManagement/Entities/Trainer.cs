using GymManagement.Entities.Enums;

namespace GymManagement.Entities
{
    public class Trainer : GymUser
    {
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; }
    }
}
