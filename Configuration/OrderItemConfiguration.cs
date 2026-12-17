using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryAndOrderManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryAndOrderManagementSystem.Configuration
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(oI => new { oI.ProductId, oI.OrderId });

            builder.HasOne(oI => oI.Product)
                   .WithMany(p => p.orderItems)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oI => oI.Order)
                   .WithMany(o => o.OrderItems)
                   .OnDelete(DeleteBehavior.Restrict);
        }

    }
}