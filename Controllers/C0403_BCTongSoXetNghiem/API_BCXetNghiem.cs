using Microsoft.AspNetCore.Mvc;
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem.DTO0403;
using SixOs_Soft_demo_01.Service.S0403_BCXetNghiem.SI0403;

[Route("api/BCXetNghiemBenhNhan")]
[ApiController]
public class SIDTheoKhoaPhongController : ControllerBase
{
    private readonly I0403_BCXetNghiemService _baoCaoService;

    public SIDTheoKhoaPhongController(I0403_BCXetNghiemService baoCaoService)
    {
        _baoCaoService = baoCaoService;
    }

    [HttpPost]
    public async Task<IActionResult> GetSIDTheoKhoaPhong([FromBody] BCXetNghiemRequest request)
    {
        try
        {
            var data = await _baoCaoService.GetTongXetNghiem(request);
            return Ok(new { success = true, data });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}
