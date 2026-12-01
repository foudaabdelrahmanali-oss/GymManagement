using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagement.Congigrution
{
    public class GymUserConfigruation <TUser>: IEntityTypeConfiguration<TUser> where TUser : GymUser
    {

        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(u => u.Name).HasColumnType("varchar(50)");
            builder.Property(u => u.Email).HasColumnType("varchar(50)");
            builder.Property(u => u.Phone).HasColumnType("varchar(11)");
            builder.ComplexProperty(u => u.Address);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Phone).IsUnique();

            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_Email", "Email LIKE '_%@_%._%'");

                X.HasCheckConstraint("CK_Phone", "Len(Phone) = 11 And (Phone LIKE '011%' Or Phone LIKE '012%' Or Phone LIKE '015%' or Phone LIKE '010%')");
            });
        }

    }
}
