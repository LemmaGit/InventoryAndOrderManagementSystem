
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace InventoryAndOrderManagementSystem.Models
{
    public class ProductSpecification
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = null!;
        public int ProductId { get; set; }
        [ValidateNever]
        public Product Product { get; set; } = null!;
    }
}