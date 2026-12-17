
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace InventoryAndOrderManagementSystem.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Product name is required.")]
        public string Name { get; set; } = null!;
        [Range(typeof(decimal), "0.01", "9999999999",
       ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Quantity can only be >= 0.")]
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public ICollection<OrderItem> orderItems = [];
        [ValidateNever]
        public ProductSpecification ProductSpecification { get; set; } = null!;
        [ForeignKey(nameof(CategoryId))]
        [ValidateNever]
        // on navigation properties that shouldn't be submitted or validated as form fields
        public Category Category { get; set; } = null!;
        [ForeignKey(nameof(SupplierId))]
        [ValidateNever]
        public Supplier Supplier { get; set; } = null!;
        // Using Don't warn me about this property potentially being null. I'll take responsibility for it.
        // It does not tell ASP.NET Core to ignore validation.
    }
}