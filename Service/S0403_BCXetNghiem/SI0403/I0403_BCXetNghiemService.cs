
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem;
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem.DTO0403;


namespace SixOs_Soft_demo_01.Service.S0403_BCXetNghiem.SI0403
{
    public interface I0403_BCXetNghiemService
    {
        Task<List<M0403_BCXetNghiem>> GetTongXetNghiem(BCXetNghiemRequest dto);
    }
}
