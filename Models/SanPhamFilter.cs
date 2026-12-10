using System.Collections.Generic;
using System.Web.Routing;

namespace QLSach.Models
{
    /// <summary>Tham số lọc / tìm kiếm / sắp xếp / phân trang (lấy từ query string).</summary>
    public class SanPhamFilter
    {
        public int? MaDM { get; set; }
        public string Q { get; set; }          // tên sách
        public int? MaNXB { get; set; }
        public decimal? GiaTu { get; set; }
        public decimal? GiaDen { get; set; }
        public string Sort { get; set; }       // ten_az | ten_za | gia_tang | gia_giam | (rỗng = mới nhất)
        public int Page { get; set; }

        public SanPhamFilter() { Page = 1; }

        /// <summary>Tạo route values giữ nguyên bộ lọc hiện tại (dùng cho link phân trang / sắp xếp).</summary>
        public RouteValueDictionary ToRoute(int? page = null, string sort = null)
        {
            var r = new RouteValueDictionary();
            if (MaDM.HasValue) r["MaDM"] = MaDM.Value;
            if (!string.IsNullOrWhiteSpace(Q)) r["Q"] = Q;
            if (MaNXB.HasValue) r["MaNXB"] = MaNXB.Value;
            if (GiaTu.HasValue) r["GiaTu"] = GiaTu.Value;
            if (GiaDen.HasValue) r["GiaDen"] = GiaDen.Value;
            var s = sort ?? Sort;
            if (!string.IsNullOrEmpty(s)) r["Sort"] = s;
            r["Page"] = page ?? 1;
            return r;
        }
    }

    public class SanPhamListVM
    {
        public List<tbl_SanPham> Items { get; set; }
        public SanPhamFilter Filter { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public string TieuDe { get; set; }
    }
}
