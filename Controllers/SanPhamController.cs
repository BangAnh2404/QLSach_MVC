using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLSach.Filters;
using QLSach.Helpers;
using QLSach.Models;

namespace QLSach.Controllers
{
    public class SanPhamController : BaseController
    {
        static readonly string[] DuoiAnh = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        // ================= CHI TIẾT SẢN PHẨM =================
        public ActionResult Details(int id)
        {
            var sp = db.tbl_SanPham.Find(id);
            if (sp == null) return HttpNotFound();

            var vm = new ChiTietSanPhamVM
            {
                SanPham = sp,
                NXB = db.tbl_NhaXuatBan.Find(sp.MaNXB),
                DuongDan = DanhMucHelper.DuongDan(db, sp.MaDM),
                HinhPhu = db.tbl_HinhAnh.Where(h => h.MaSP == id).ToList(),
                LoaiBia = db.tbl_LoaiBia.OrderBy(l => l.PhuThu).ToList(),
                // Quan hệ n-n Sách - Tác giả (đi qua bảng trung gian tbl_SanPham_TacGia)
                TacGia = db.Database.SqlQuery<string>(
                    "SELECT tg.TenTG FROM tbl_TacGia tg " +
                    "JOIN tbl_SanPham_TacGia x ON x.MaTG = tg.MaTG WHERE x.MaSP = @p0", id).ToList()
            };
            return View(vm);
        }

        // ================= THÊM SẢN PHẨM (control tự sinh) =================
        [KhachHangAuthorize]
        public ActionResult Create()
        {
            NapDanhSach(null);
            return View(new SanPhamCreateVM());
        }

        [HttpPost, KhachHangAuthorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SanPhamCreateVM vm)
        {
            // kiểm tra định dạng file ảnh
            var phu = (vm.HinhPhuFiles ?? Enumerable.Empty<HttpPostedFileBase>())
                        .Where(f => f != null && f.ContentLength > 0).ToList();
            bool coBia = vm.AnhBiaFile != null && vm.AnhBiaFile.ContentLength > 0;
            if (coBia && !DuoiHopLe(vm.AnhBiaFile))
                ModelState.AddModelError("AnhBiaFile", "Ảnh bìa phải là jpg, png, gif hoặc webp");
            if (phu.Any(f => !DuoiHopLe(f)))
                ModelState.AddModelError("HinhPhuFiles", "Hình phụ phải là jpg, png, gif hoặc webp");

            if (!ModelState.IsValid)
            {
                NapDanhSach(vm);
                return View(vm);
            }

            var sp = new tbl_SanPham
            {
                TenSP = vm.TenSP.Trim(),
                MaDM = vm.MaDM.Value,
                MaNXB = vm.MaNXB.Value,
                GiaBan = vm.GiaBan.Value,
                SoLuongTon = vm.SoLuongTon.Value,
                NamXuatBan = vm.NamXuatBan,
                SoTrang = vm.SoTrang,
                MoTa = vm.MoTa,
                NgayCapNhat = DateTime.Now
            };
            db.tbl_SanPham.Add(sp);
            db.SaveChanges();                       // có MaSP để đặt tên file

            if (coBia) sp.AnhBia = LuuAnh(vm.AnhBiaFile, "h" + sp.MaSP);
            int i = 1;
            foreach (var f in phu)
            {
                db.tbl_HinhAnh.Add(new tbl_HinhAnh { MaSP = sp.MaSP, TenFile = LuuAnh(f, "h" + sp.MaSP + "_" + i) });
                i++;
            }
            db.SaveChanges();

            // n-n: thêm vào bảng trung gian
            if (vm.MaTG != null)
                foreach (int tg in vm.MaTG.Distinct())
                    db.Database.ExecuteSqlCommand(
                        "INSERT INTO tbl_SanPham_TacGia(MaSP, MaTG) VALUES (@p0, @p1)", sp.MaSP, tg);

            TempData["ThongBao"] = "Đã thêm sách \"" + sp.TenSP + "\".";
            return RedirectToAction("Details", new { id = sp.MaSP });
        }

        // ---------- hỗ trợ ----------
        void NapDanhSach(SanPhamCreateVM vm)
        {
            ViewBag.DanhMuc = DanhMucHelper.DanhSachChon(db);
            ViewBag.NXB = new SelectList(db.tbl_NhaXuatBan.OrderBy(x => x.TenNXB).ToList(), "MaNXB", "TenNXB");
            ViewBag.TacGia = new MultiSelectList(db.tbl_TacGia.OrderBy(x => x.TenTG).ToList(),
                                                 "MaTG", "TenTG", vm == null ? null : vm.MaTG);
        }

        static bool DuoiHopLe(HttpPostedFileBase f)
        {
            return DuoiAnh.Contains(Path.GetExtension(f.FileName).ToLower());
        }

        string LuuAnh(HttpPostedFileBase f, string tenKhongDuoi)
        {
            string ten = tenKhongDuoi + Path.GetExtension(f.FileName).ToLower();
            string thuMuc = Server.MapPath("~/Content/Images");
            Directory.CreateDirectory(thuMuc);
            f.SaveAs(Path.Combine(thuMuc, ten));
            return ten;
        }
    }
}
