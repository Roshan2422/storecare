using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using storecare.Models;

namespace storecare.Models
{
    public class ProductCategory
    {
        [Key]
        public int CategoryID { get; set; }

        public int SuperAdminID { get; set; }

        [Required, StringLength(100)]
        public string CategoryName { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public SuperAdmin? SuperAdmin { get; set; }
        public ICollection<Product>? Products { get; set; }
        public ICollection<StoreCategory>? StoreCategories { get; set; }
    }
}
