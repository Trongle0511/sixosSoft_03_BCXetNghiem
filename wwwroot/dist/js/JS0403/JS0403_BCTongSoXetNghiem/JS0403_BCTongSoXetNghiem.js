// ==================== BIẾN GLOBAL ====================
let allData = [];
let currentPage = 1;
let rowsPerPage = 10;

// NEW: mảng đã "flatten" để phân trang theo xét nghiệm + tổng theo khoa
let flatRows = [];
let groupTotals = {};  // { [tenKhoaPhong]: {sumVienPhi,sumDichVu,sumKham,sumTong} }

// ==================== HELPERS (NEW) ====================
function num(v) {
    const n = Number(v);
    return Number.isFinite(n) ? n : 0;
}

// Chuẩn hóa dữ liệu để phân trang: tạo flatRows + groupTotals
function prepareForPaging() {
    flatRows = [];
    groupTotals = {};

    // Group theo khoa, giữ thứ tự xuất hiện
    const groups = {};
    const order = [];
    allData.forEach(it => {
        const khoa = it.tenKhoaPhong || "";
        if (!groups[khoa]) { groups[khoa] = []; order.push(khoa); }
        groups[khoa].push(it);
    });

    // Tính tổng + gán STT trong từng khoa + flatten
    order.forEach(khoa => {
        const items = groups[khoa];

        const sumVienPhi = items.reduce((a, b) => a + num(b.vienPhi), 0);
        const sumDichVu = items.reduce((a, b) => a + num(b.dichVu ?? b.DichVu), 0);
        const sumKham = items.reduce((a, b) => a + num(b.khamChuyenKhoa ?? b.kham), 0);
        const sumTong = items.reduce((a, b) => a + num(b.tong), 0);

        groupTotals[khoa] = { sumVienPhi, sumDichVu, sumKham, sumTong };

        items.forEach((it, idx) => {
            flatRows.push({
                ...it,
                _khoa: khoa,
                _stt: idx + 1,
                vienPhi: num(it.vienPhi),
                dichVu: num(it.dichVu ?? it.DichVu),
                khamChuyenKhoa: num(it.khamChuyenKhoa ?? it.kham),
                tong: num(it.tong)
            });
        });
    });
}

// ==================== LOAD PAGE SIZE ====================
$(document).ready(function () {
    let savedPageSize = localStorage.getItem("rowsPerPage");
    if (savedPageSize) {
        rowsPerPage = parseInt(savedPageSize);
        $("#pageSizeSelect").val(rowsPerPage);
    }

    // Khi thay đổi rowsPerPage thì lưu vào localStorage
    $("#pageSizeSelect").on("change", function () {
        rowsPerPage = parseInt($(this).val());
        localStorage.setItem("rowsPerPage", rowsPerPage);
        currentPage = 1;
        renderTable();
        renderPagination();
    });

    // Gắn sự kiện cho nút lọc
    $("#btnFilter").on("click", function () {
        callApiLoadData();
    });
});

// ==================== GỌI API ====================
function callApiLoadData() {
    let tuNgay = $("#ngayTuNgay").val();
    let denNgay = $("#ngayDenNgay").val();

    let request = {
        idChiNhanh: _idcn,   // biến global bạn có trong Index
        tuNgay: tuNgay,
        denNgay: denNgay
    };

    $("#loadingSpinner").show();

    $.ajax({
        url: "https://localhost:7129/api/BCXetNghiemBenhNhan",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(request),
        success: function (response) {
            if (response.success) {
                allData = response.data || [];
                currentPage = 1;
                prepareForPaging();        // <--- NEW
                renderTable();
                renderPagination();
            } else {
                console.error(response.message || "Không lấy được dữ liệu");
            }
        },

        error: function (xhr, status, error) {
            console.error("Lỗi API:", error);
            console.log("Request gửi đi:", request);
            console.log("Response server trả về:", xhr.responseText);
        },
        complete: function () {
            $("#loadingSpinner").hide();
        }
    });
}
// ==================== RENDER TABLE (NEW) ====================
function renderTable() {
    let tbody = $("#tblHoatDongKham tbody");
    tbody.empty();

    if (!flatRows.length) {
        tbody.append(`<tr><td colspan="6" class="text-center">Không có dữ liệu</td></tr>`);
        $("#pageInfo").text("");
        return;
    }

    const totalPages = Math.ceil(flatRows.length / rowsPerPage);
    const start = (currentPage - 1) * rowsPerPage;
    const end = Math.min(start + rowsPerPage, flatRows.length);
    const pageRows = flatRows.slice(start, end);

    let prevKhoa = null;

    pageRows.forEach(row => {
        // Nếu sang trang mới hoặc khoa thay đổi trong trang → in header khoa + tổng
        if (row._khoa !== prevKhoa) {
            const t = groupTotals[row._khoa] || { sumVienPhi: 0, sumDichVu: 0, sumKham: 0, sumTong: 0 };
            tbody.append(`
                <tr class="table-secondary fw-bold">
                    <td colspan="2" class="text-start">${row._khoa}</td>
                    <td class="text-center">${t.sumVienPhi}</td>
                    <td class="text-center">${t.sumDichVu}</td>
                    <td class="text-center">${t.sumKham}</td>
                    <td class="text-center">${t.sumTong}</td>
                </tr>
            `);
            prevKhoa = row._khoa;
        }

        // Dòng chi tiết xét nghiệm
        tbody.append(`
            <tr>
                <td class="text-center">${row._stt}</td>
                <td class="text-start">${row.tenXetNghiem || ""}</td>
                <td class="text-center">${row.vienPhi}</td>
                <td class="text-center">${row.dichVu}</td>
                <td class="text-center">${row.khamChuyenKhoa}</td>
                <td class="text-center fw-bold">${row.tong}</td>
            </tr>
        `);
    });

    $("#pageInfo").text(`Trang ${currentPage}/${totalPages} - Tổng ${flatRows.length} xét nghiệm`);
}


// ==================== RENDER PHÂN TRANG (NEW) ====================
function renderPagination() {
    let totalPages = Math.ceil(flatRows.length / rowsPerPage);
    let pagination = $("#pagination");
    pagination.empty();

    if (totalPages <= 1) return;

    pagination.append(`
        <li class="page-item ${currentPage === 1 ? "disabled" : ""}">
            <a class="page-link" href="#" data-page="${currentPage - 1}">&laquo;</a>
        </li>
    `);

    for (let i = 1; i <= totalPages; i++) {
        pagination.append(`
            <li class="page-item ${i === currentPage ? "active" : ""}">
                <a class="page-link" href="#" data-page="${i}">${i}</a>
            </li>
        `);
    }

    pagination.append(`
        <li class="page-item ${currentPage === totalPages ? "disabled" : ""}">
            <a class="page-link" href="#" data-page="${currentPage + 1}">&raquo;</a>
        </li>
    `);
}

// ==================== CLICK PHÂN TRANG ====================
$(document).on("click", "#pagination .page-link", function (e) {
    e.preventDefault();
    let page = parseInt($(this).data("page"));
    let totalPages = Math.ceil(allData.length / rowsPerPage);

    if (page >= 1 && page <= totalPages) {
        currentPage = page;
        renderTable();
        renderPagination();
    }
});
