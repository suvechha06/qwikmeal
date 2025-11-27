using System;
using Microsoft.EntityFrameworkCore;
using QwikMeal.CouponService.Models;

namespace QwikMeal.CouponService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Coupon> Coupons { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    CouponId = Guid.NewGuid(),
                    CouponCode = "WELCOME10",
                    DiscountAmount = 10,
                    MinimumOrderValue = 20
                },
                new Coupon
                {
                    CouponId = Guid.NewGuid(),
                    CouponCode = "SUMMER15",
                    DiscountAmount = 15,
                    MinimumOrderValue = 30
                }
            );
            // Use Postgres gen_random_uuid() for default values when inserting new rows
            modelBuilder.Entity<Coupon>()
                .Property(c => c.CouponId)
                .HasDefaultValueSql("gen_random_uuid()");
    
        }
    }
}