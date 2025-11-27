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
                    CouponId = 1,
                    CouponCode = "WELCOME10",
                    DiscountAmount = 10,
                    MinimumOrderValue = 20
                },
                new Coupon
                {
                    CouponId = 2,
                    CouponCode = "SUMMER15",
                    DiscountAmount = 15,
                    MinimumOrderValue = 30
                }
            );
        }
    }
    
}