using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhileFly.Backend.Api.Models.Entities;

namespace WhileFly.Backend.Api.Data.Configurations;

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.Property(a => a.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        builder.HasIndex(a => new { a.BucketName, a.ObjectName })
            .IsUnique();

        builder.Property(a => a.BucketName)
            .HasMaxLength(100);
        builder.Property(a => a.ObjectName)
            .HasMaxLength(512);
        builder.Property(a => a.FileName)
            .HasMaxLength(255);

        builder.HasOne(a => a.UploadedByUser)
            .WithMany()
            .HasForeignKey(a => a.UploadedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(a => a.UpdatedByUser)
            .WithMany()
            .HasForeignKey(a => a.UpdatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}