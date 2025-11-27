using AutoMapper;
using qwikmeal.couponService.Models.DTO;
using QwikMeal.CouponService.Models;

namespace QwikMeal.CouponService.Config
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Coupon, CouponDTO>();
                config.CreateMap<CouponDTO, Coupon>();
            });
            return mappingConfig;
        }
    }
}