using System;
using System.ComponentModel.DataAnnotations;

namespace storecare.Models
{
    public class StoreCategory
    {
        [Key]
        public int StoreCategoryID { get; set; }

        public int StoreID { get; set; }
        public int CategoryID { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public Store? Store { get; set; }
        public ProductCategory? Category { get; set; }
    }
}
