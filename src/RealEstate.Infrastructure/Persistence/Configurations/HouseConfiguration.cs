using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Persistence.Configurations;

public class HouseConfiguration : IEntityTypeConfiguration<House>
{
    public void Configure(EntityTypeBuilder<House> builder)
    {
        builder.ToTable("Houses");

        builder.HasKey(h => h.HouseId);

        builder.Property(h => h.HouseTitle).IsRequired().HasMaxLength(350);

        builder.Property(h => h.Description).IsRequired().HasMaxLength(600);

        builder.Property(h => h.Address).IsRequired().HasMaxLength(400);

        builder.Property(h => h.City).IsRequired().HasMaxLength(150);

        builder.Property(h => h.District).IsRequired().HasMaxLength(150);

        builder.Property(h => h.Rooms).IsRequired(true).HasMaxLength(20);

        builder.Property(h => h.Area).IsRequired().HasMaxLength(20);

        builder.Property(h => h.Price).IsRequired(true);

        builder.Property(h => h.HouseType).IsRequired(true);

        builder.Property(h => h.Status).IsRequired(true);

        builder.Property(h => h.CreatedAt).IsRequired();

        builder.Property(h => h.UpdatedAt).IsRequired();

        builder.HasMany(h => h.Reviews)
            .WithOne(r => r.House)
            .HasForeignKey(h => h.HouseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(h => h.Favorites)
            .WithOne(f => f.House)
            .HasForeignKey(h => h.HouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
