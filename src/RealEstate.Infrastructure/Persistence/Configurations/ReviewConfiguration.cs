using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.ReviewId);

        builder.Property(r => r.Rating).IsRequired();

        builder.Property(r => r.Comment).IsRequired().HasMaxLength(1000);
        
        builder.Property(r => r.CreatedAt).IsRequired();
    }
}
