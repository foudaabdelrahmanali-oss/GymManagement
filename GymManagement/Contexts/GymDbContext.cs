
using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;


namespace GymManagement.Contexts
{
    public class GymDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());
        }
        public GymDbContext(DbContextOptions<GymDbContext> options): base(options)
        {
            
        }

        public DbSet <Member> Members { get; set; }
        public DbSet <Session> Sessions { get; set; }
        public DbSet <Trainer> Trainers { get; set; }
        public DbSet <Plan> Plans { get; set; }
        public DbSet <MemberShip> MemberShips { get; set; }
    }
}
