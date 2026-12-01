using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagement.Congigrution
{
    public class SessionConfigrution : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_Capacity", "Capacity Between 1 And 25");
                X.HasCheckConstraint("CK_StartEndDate", "EndDate > StartDate");

            });

            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
