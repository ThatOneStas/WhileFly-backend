using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhileFly.Backend.Api.Models.Entities;

namespace WhileFly.Backend.Api.Data.Configurations;

public class DocumentAssetConfiguration : IEntityTypeConfiguration<DocumentAsset>
{
    public void Configure(EntityTypeBuilder<DocumentAsset> builder)
    {
        builder.Property(da => da.Title)
            .HasMaxLength(100);

        builder.Property(da => da.Description)
            .HasMaxLength(512);

        builder.HasKey(da => da.AssetId);

        builder.HasOne(da => da.Asset)
            .WithOne()
            .HasForeignKey<DocumentAsset>(da => da.AssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
