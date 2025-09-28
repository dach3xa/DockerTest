using DockerTest.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace  DockerTest.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Firstname)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            builder.Property(x => x.Lastname)
                .IsRequired()
                .HasMaxLength(80)
                .IsUnicode(false);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false);
        }
    }
}
