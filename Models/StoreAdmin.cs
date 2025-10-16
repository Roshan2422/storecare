using System;
using System.ComponentModel.DataAnnotations;
using storecare.Models;

namespace storecare.Models
{
    public class StoreAdmin
    {
        [Key]
        public int StoreAdminID { get; set; }

        public int StoreID { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(255)]
        public string Password { get; set; }

        [StringLength(50)]
        public string Role { get; set; } = "StoreAdmin";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public Store? Store { get; set; }
        public ICollection<StoreAdminStatusLog>? StatusLogs { get; set; }
    }
}
