using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhileFly.Backend.Api.Models.Entities;

namespace WhileFly.Backend.Api.Data.Configurations;

public class EmailVerificationSessionConfiguration : IEntityTypeConfiguration<EmailVerificationSession>
{
    public void Configure(EntityTypeBuilder<EmailVerificationSession> builder)
    {
        builder.Property(evs => evs.Attempts)
            .HasDefaultValue(0);

        builder.HasIndex(evs => new {evs.UserId, evs.Purpose, evs.ExpiresAt});
        
        builder.Property(evs => evs.CodeHash)
            .HasMaxLength(255);

        builder.HasOne(evs => evs.User)
            .WithMany()
            .HasForeignKey(evs => evs.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(evs => evs.Email)
            .HasMaxLength(255);

        builder.Property(evs => evs.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
    }
}
