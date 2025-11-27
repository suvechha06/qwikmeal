namespace qwikmeal.couponService.Models.DTO
{
    public class CouponDTO
    {
        public int CouponId { get; set; }
        public string? CouponCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public int MinimumOrderValue { get; set; }
    }
}