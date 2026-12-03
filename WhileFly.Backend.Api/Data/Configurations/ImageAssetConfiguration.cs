using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhileFly.Backend.Api.Models.Entities;

namespace WhileFly.Backend.Api.Data.Configurations;

public class ImageAssetConfiguration : IEntityTypeConfiguration<ImageAsset>
{
    public void Configure(EntityTypeBuilder<ImageAsset> builder)
    {
        builder.Property(ia => ia.Title)
            .HasMaxLength(100);

        builder.Property(ia => ia.Alt)
            .HasMaxLength(255);

        builder.HasKey(ia => ia.AssetId);

        builder.HasOne(ia => ia.Asset)
            .WithOne()
            .HasForeignKey<ImageAsset>(ia => ia.AssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
