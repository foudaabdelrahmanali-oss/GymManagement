using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Congigrution
{
    public class PlanConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_DurationDays", "DurationDays Between 1 And 365");


            });
        }
    



    }
}
