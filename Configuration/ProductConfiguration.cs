using InventoryAndOrderManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryAndOrderManagementSystem.Configuration
{
    // By Convention, We need to define the configuration inside the entity that holds the FK
    public class ProductConfiguration: IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasOne(p=>p.ProductSpecification)
            .WithOne(ps=>ps.Product)
            .HasForeignKey<ProductSpecification>(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p=>p.Supplier)
            .WithMany(s=>s.Products)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p=>p.Category)
            .WithMany(c=>c.Products)
            .HasForeignKey(p=>p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict); // You cannot delete a Category that still has Products pointing at it.It is all about knowing which one is the principal(parent)
        }
    }
}