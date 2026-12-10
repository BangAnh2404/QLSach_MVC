using System;
using System.Linq;
using System.Web.Mvc;
using QLSach.Helpers;
using QLSach.Models;

namespace QLSach.Controllers
{
    public class HomeController : BaseController
    {
        const int PageSize = 8;

        // Trang chủ: hiển thị tất cả / lọc theo danh mục / tìm kiếm / sắp xếp / phân trang
        public ActionResult Index(SanPhamFilter f)
        {
            if (f == null) f = new SanPhamFilter();
            if (f.Page < 1) f.Page = 1;

            var qry = db.tbl_SanPham.AsQueryable();
            string tieuDe = "Tất cả sách";

            // Lọc theo danh mục (gồm cả danh mục con cháu)
            if (f.MaDM.HasValue)
            {
                var ids = DanhMucHelper.LayIdCon(db, f.MaDM.Value);
                qry = qry.Where(s => ids.Contains(s.MaDM));
                var path = DanhMucHelper.DuongDan(db, f.MaDM.Value);
                if (path.Count > 0) tieuDe = string.Join(" › ", path.Select(p => p.TenDM));
            }

            // Tìm kiếm theo tên
            if (!string.IsNullOrWhiteSpace(f.Q))
            {
                var q = f.Q.Trim();
                qry = qry.Where(s => s.TenSP.Contains(q));
                tieuDe = "Kết quả tìm kiếm: \"" + q + "\"";
            }

            // Tìm nâng cao: NXB, khoảng giá
            if (f.MaNXB.HasValue)
            {
                int nxb = f.MaNXB.Value;
                qry = qry.Where(s => s.MaNXB == nxb);
            }
            if (f.GiaTu.HasValue)
            {
                decimal tu = f.GiaTu.Value;
                qry = qry.Where(s => s.GiaBan >= tu);
            }
            if (f.GiaDen.HasValue)
            {
                decimal den = f.GiaDen.Value;
                qry = qry.Where(s => s.GiaBan <= den);
            }

            // Sắp xếp
            switch (f.Sort)
            {
                case "ten_az": qry = qry.OrderBy(s => s.TenSP); break;
                case "ten_za": qry = qry.OrderByDescending(s => s.TenSP); break;
                case "gia_tang": qry = qry.OrderBy(s => s.GiaBan); break;
                case "gia_giam": qry = qry.OrderByDescending(s => s.GiaBan); break;
                default: qry = qry.OrderByDescending(s => s.NgayCapNhat).ThenBy(s => s.MaSP); break;
            }

            int total = qry.Count();
            int pages = (int)Math.Ceiling(total / (double)PageSize);
            if (pages > 0 && f.Page > pages) f.Page = pages;

            var vm = new SanPhamListVM
            {
                Filter = f,
                TotalItems = total,
                TotalPages = pages,
                TieuDe = tieuDe,
                Items = qry.Skip((f.Page - 1) * PageSize).Take(PageSize).ToList()
            };
            return View(vm);
        }
    }
}
