using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagement.Congigrution
{
    public class MemberConfigrution : GymUserConfigruation<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            
            builder.Property(M => M.CreatedAt).HasColumnName("JoinDate").HasDefaultValueSql("GetDate()"); 


            base.Configure(builder);
        }

    }
}
