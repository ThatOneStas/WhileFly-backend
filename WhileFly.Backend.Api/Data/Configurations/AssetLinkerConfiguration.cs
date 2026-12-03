using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhileFly.Backend.Api.Models.Entities;

namespace WhileFly.Backend.Api.Data.Configurations;

public class AssetLinkerConfiguration : IEntityTypeConfiguration<AssetLinker>
{
    public void Configure(EntityTypeBuilder<AssetLinker> builder)
    {
        builder.HasOne(al => al.Asset)
            .WithMany()
            .HasForeignKey(al => al.AssetId)
            .IsRequired(true)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(al => al.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        builder.HasIndex(al => new { al.EntityId, al.EntityType, al.Purpose });

        builder.HasIndex(al => new {al.AssetId, al.EntityId, al.EntityType, al.Purpose})
            .IsUnique(true);
    }
}