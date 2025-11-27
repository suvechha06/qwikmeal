using QwikMeal.CouponService.Data;
using Microsoft.AspNetCore.Mvc;
using quikmeal.couponService.Models.DTO;
using QwikMeal.CouponService.Models;

namespace QwikMeal.CouponService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponAPIController
    {
        private readonly AppDbContext _dbContext;
        private ResponseDTO _response;
        public CouponAPIController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
            _response = new ResponseDTO();
        }

        [HttpGet]
        public ResponseDTO Get()
        {
            try
            {
                IEnumerable<Coupon> couponObjList = _dbContext.Coupons.ToList();
                _response.Result = couponObjList;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        public ResponseDTO Get(int id)
        {
            try
            {
                Coupon couponObjList = _dbContext.Coupons.First(x=>x.CouponId==id);
                _response.Result = couponObjList;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    }
}