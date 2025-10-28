using MikroservisStock.Discount.Dtos;

namespace MikroservisStock.Discount.Services
{
    public interface IDiscountCouponService
    {
        Task<List<ResultDiscountCouponDto>> GetResultDiscountCouponAsync();
        Task CreateDiscountCouponAsync(CreateDiscountCouponDto createDiscountCouponDto);
        Task DeleteDiscountCouponAsync(int id);
        Task UpdateDiscountCouponAsync(UpdateDiscountCouponDto updateDiscountCouponDto);
        Task<GetDiscountCouponByIdDto> GetDiscountCouponByIdAsync(int id);
        
    }
}
