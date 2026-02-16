using AgricultureFarmer.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgricultureFarmer.Areas.Identity.Data;

public class AgricultureFarmerContext : IdentityDbContext<AgricultureFarmerUser>
{
    public AgricultureFarmerContext(DbContextOptions<AgricultureFarmerContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        builder.ApplyConfiguration(new AppEntityConfiguration());
    }
}

internal class AppEntityConfiguration : IEntityTypeConfiguration<AgricultureFarmerUser>
{
    public void Configure(EntityTypeBuilder<AgricultureFarmerUser> builder)
    {
        builder.Property(x => x.FirstName).HasMaxLength(255);
        builder.Property(x => x.LastName).HasMaxLength(255);
    }
}