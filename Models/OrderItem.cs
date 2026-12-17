
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace InventoryAndOrderManagementSystem.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be 0 or greater.")]
        public int Quantity { get; set; }
        [Range(typeof(decimal), "0.01", "9999999999",
       ErrorMessage = "Price must be greater than 0.")]
        public decimal UnitPrice { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
        [ValidateNever]
        public Product Product { get; set; } = null!;
        [ValidateNever]
        public Order Order { get; set; } = null!;
    }
}