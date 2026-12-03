using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WhileFly.Backend.Api.Models.Entities;

namespace WhileFly.Backend.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<User, IdentityRole<int>, int>(options)
{
    public DbSet<EmailVerificationSession> EmailVerificationSessions => Set<EmailVerificationSession>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetLinker> AssetLinkers => Set<AssetLinker>();
    public DbSet<ImageAsset> ImageAssets => Set<ImageAsset>();
    public DbSet<ImageAssetVariant> ImageAssetVariants => Set<ImageAssetVariant>();
    public DbSet<DocumentAsset> DocumentAssets => Set<DocumentAsset>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
