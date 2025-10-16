using Microsoft.EntityFrameworkCore;

namespace storecare.Models
{
    public class StoreCareDBcontext : DbContext
    {
        public StoreCareDBcontext(DbContextOptions<StoreCareDBcontext> options) : base(options) { }

        public DbSet<SuperAdmin> SuperAdmins { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<StoreAdmin> StoreAdmins { get; set; }
        public DbSet<StoreCategory> StoreCategories { get; set; }
        public DbSet<StoreProduct> StoreProducts { get; set; }
        public DbSet<StoreAdminStatusLog> StoreAdminStatusLogs { get; set; }
    }
}
