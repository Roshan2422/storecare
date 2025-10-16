using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace storecare.Models
{
    public class SuperAdmin
    {
        [Key]
        public int SuperAdminID { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(255)]
        public string Password { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        // Navigation Properties
        public ICollection<ProductCategory>? ProductCategories { get; set; }
        public ICollection<Product>? Products { get; set; }
        public ICollection<StoreAdminStatusLog>? StoreAdminStatusLogs { get; set; }
    }
}
