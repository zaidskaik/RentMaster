using Microsoft.EntityFrameworkCore;
using RentMaster.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace RentMaster.Data
{
    public class ApplicationDbContext : IdentityDbContext // inheretanse
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

      // تعريف الجداول بناءً على الكلاسات 
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<RentalTransaction> RentalTransactions { get; set; }

        //this is for handle woth decimal number
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ضروري جداً لعمل جداول المستخدمين (Identity)
            base.OnModelCreating(modelBuilder);

            // اختيار اختياري لكنه مفيد جداً للمبالغ المالية
            modelBuilder.Entity<Equipment>()
                .Property(e => e.DailyRate)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<RentalTransaction>()
                .Property(rt => rt.TotalPrice)
                .HasColumnType("decimal(18,2)");
        }
    }

}
