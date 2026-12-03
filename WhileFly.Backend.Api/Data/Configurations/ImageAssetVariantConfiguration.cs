using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhileFly.Backend.Api.Models.Entities;

namespace WhileFly.Backend.Api.Data.Configurations;

public class ImageAssetVariantConfiguration : IEntityTypeConfiguration<ImageAssetVariant>
{
    public void Configure(EntityTypeBuilder<ImageAssetVariant> builder)
    {
        builder.HasOne(iav => iav.ImageAsset)
            .WithMany(ia => ia.Variants)
            .HasForeignKey(iav => iav.ImageAssetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(iav => new {iav.ImageAssetId, iav.FormatType, iav.SizeType})
            .IsUnique(true);

        builder.Property(a => a.ObjectName)
            .HasMaxLength(512);
    }
}
