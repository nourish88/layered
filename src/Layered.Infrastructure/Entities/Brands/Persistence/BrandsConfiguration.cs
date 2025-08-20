using Layered.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Layered.Infrastructure.Entities.Brands.Persistence;

public class BrandsConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brands").HasKey(b => b.Id);

        builder.Property(b => b.Id).HasColumnName("Id").IsRequired();
        builder.Property(b => b.Name).HasColumnName("Name").IsRequired();
        builder.HasIndex(b => b.Name, "UK_Brands_Name").IsUnique();



        // builder.HasQueryFilter(b=>!b.DeletedDate.HasValue);
    }
}