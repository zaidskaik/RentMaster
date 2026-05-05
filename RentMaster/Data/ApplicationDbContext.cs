using Microsoft.EntityFrameworkCore;
using RentMaster.Models;

namespace RentMaster.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

      // تعريف الجداول بناءً على الكلاسات 
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<RentalTransaction> RentalTransactions { get; set; }
    }
}
