using Microsoft.AspNetCore.Mvc;
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem.DTO0403;
using SixOs_Soft_demo_01.Services.S0403_BCXetNghiem;

public class BaoCaoController : Controller
{
    private readonly ExportExcelService _exportService;

    public BaoCaoController(ExportExcelService exportService)
    {
        _exportService = exportService;
    }

    [HttpPost]
    public IActionResult ExportExcel([FromBody] ExportRequest request)
    {
        if (request.Data == null || request.Data.Count == 0)
        {
            return BadRequest("Không có dữ liệu để export");
        }

        // Parse TuNgay and DenNgay from request
        if (!DateTime.TryParse(request.TuNgay, out var tuNgay) || !DateTime.TryParse(request.DenNgay, out var denNgay))
        {
            return BadRequest("Ngày bắt đầu hoặc ngày kết thúc không hợp lệ");
        }

        var fileBytes = _exportService.ExportXetNghiem(request.Data, tuNgay, denNgay);

        var fileName = $"BaoCaoTongSoXetNghiem_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}
