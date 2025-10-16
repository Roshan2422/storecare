using System;
using System.ComponentModel.DataAnnotations;
using storecare.Models;

namespace storecare.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        public int CategoryID { get; set; }
        public int SuperAdminID { get; set; }

        [Required, StringLength(100)]
        public string ProductName { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }

        public decimal? Price { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public ProductCategory? Category { get; set; }
        public SuperAdmin? SuperAdmin { get; set; }
        public ICollection<StoreProduct>? StoreProducts { get; set; }
    }
}
