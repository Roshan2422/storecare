using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using storecare.Models;

namespace storecare.Models
{
    public class Store
    {
        [Key]
        public int StoreID { get; set; }

        [Required, StringLength(150)]
        public string StoreName { get; set; }

        [StringLength(255)]
        public string? LogoUrl { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? ContactNumber { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public ICollection<StoreAdmin>? StoreAdmins { get; set; }
        public ICollection<StoreCategory>? StoreCategories { get; set; }
        public ICollection<StoreProduct>? StoreProducts { get; set; }
    }
}
