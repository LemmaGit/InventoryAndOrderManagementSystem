using InventoryAndOrderManagementSystem.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace InventoryAndOrderManagementSystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public int CustomerId { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        [ValidateNever]
        public Customer Customer { get; set; } = null!;
    }
}