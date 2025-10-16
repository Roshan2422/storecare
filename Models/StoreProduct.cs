using System;
using System.ComponentModel.DataAnnotations;

namespace storecare.Models
{
    public class StoreProduct
    {
        [Key]
        public int StoreProductID { get; set; }

        public int StoreID { get; set; }
        public int ProductID { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public Store? Store { get; set; }
        public Product? Product { get; set; }
    }
}
