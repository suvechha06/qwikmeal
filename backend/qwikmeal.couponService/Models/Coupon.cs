using System.ComponentModel.DataAnnotations;

namespace QwikMeal.CouponService.Models
{
    public class Coupon
    {
        [Key]
        public Guid CouponId { get; set; }
        [Required]
        public string? CouponCode { get; set; }
        [Required]
        public decimal DiscountAmount { get; set; }
        public int MinimumOrderValue { get; set; }
    }
}  