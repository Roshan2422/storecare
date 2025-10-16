using System;
using System.ComponentModel.DataAnnotations;

namespace storecare.Models
{
    public class StoreAdminStatusLog
    {
        [Key]
        public int LogID { get; set; }

        public int StoreAdminID { get; set; }
        public int? ChangedBySuperAdminID { get; set; }

        [StringLength(20)]
        public string? PreviousStatus { get; set; }

        [StringLength(20)]
        public string? NewStatus { get; set; }

        [StringLength(255)]
        public string? ChangeReason { get; set; }

        public DateTime ChangedDate { get; set; } = DateTime.Now;

        public StoreAdmin? StoreAdmin { get; set; }
        public SuperAdmin? ChangedBySuperAdmin { get; set; }
    }
}
