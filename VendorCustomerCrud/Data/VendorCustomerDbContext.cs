using Microsoft.EntityFrameworkCore;
using VendorCustomerCrud.Models;

namespace VendorCustomerCrud.Data
{
    public class VendorCustomerDbContext : DbContext
    {
        public VendorCustomerDbContext(DbContextOptions<VendorCustomerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vendor> Vendors { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
    }
}
