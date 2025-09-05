using Microsoft.EntityFrameworkCore;
using SixOs_Soft_demo_01.Data;
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem;
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem.DTO0403;
using SixOs_Soft_demo_01.Service.S0403_BCXetNghiem.SI0403;

namespace SixOs_Soft_demo_01.Service.S0403_BCXetNghiem
{

    public class S0403_BCXetNghiemService : I0403_BCXetNghiemService
    {
        private readonly AppDbContext _context;

        public S0403_BCXetNghiemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<M0403_BCXetNghiem>> GetTongXetNghiem(BCXetNghiemRequest dto)
        {
            var result = await _context.BCXetNghiem
                .FromSqlRaw("EXEC S0403_BCTongSoXetNghiem @TuNgay={0}, @DenNgay={1}, @IdChiNhanh={2}",
                    dto.TuNgay,
                    dto.DenNgay,
                    dto.IdChiNhanh)
                .ToListAsync();

            return result;
        }

    }
}
