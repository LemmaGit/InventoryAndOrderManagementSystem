using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryAndOrderManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Category name is required.")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Category Description is required.")]
        public string Description { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = [];
    }
}