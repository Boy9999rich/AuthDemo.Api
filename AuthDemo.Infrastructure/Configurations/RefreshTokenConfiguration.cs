using AuthDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthDemo.Infrastructure.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            // PK
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            // Token
            builder.Property(x => x.Token)
                   .IsRequired()
                   .HasMaxLength(500);

            // Expire
            builder.Property(x => x.ExpiresAt)
                   .IsRequired();

            // Revoked flag
            builder.Property(x => x.IsRevoked)
                   .HasDefaultValue(false);

            // FK → User
            builder.HasOne(x => x.User)
                   .WithMany(u => u.RefreshTokens)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Performance uchun index
            builder.HasIndex(x => x.Token)
                   .IsUnique();
        }
    }
}
