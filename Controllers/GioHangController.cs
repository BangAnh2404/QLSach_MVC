using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLSach.Filters;
using QLSach.Models;

namespace QLSach.Controllers
{
    public class GioHangController : BaseController
    {
        // Giỏ hàng lưu trong Session
        public static Cart LayGioHang(HttpSessionStateBase session)
        {
            var c = session["Cart"] as Cart;
            if (c == null) { c = new Cart(); session["Cart"] = c; }
            return c;
        }

        // Icon giỏ hàng trên header
        [ChildActionOnly]
        public ActionResult Badge()
        {
            return PartialView("_Badge", LayGioHang(Session));
        }

        // ================= XEM GIỎ =================
        public ActionResult Index()
        {
            return View(LayGioHang(Session));
        }

        // ================= THÊM (theo tùy chọn loại bìa) =================
        [HttpPost]
        public ActionResult Them(int id, int maLoaiBia, int soLuong = 1)
        {
            var sp = db.tbl_SanPham.Find(id);
            var lb = db.tbl_LoaiBia.Find(maLoaiBia);
            if (sp == null || lb == null) return HttpNotFound();
            if (soLuong < 1) soLuong = 1;

            var cart = LayGioHang(Session);
            if (cart.SoLuongCuaSach(id) + soLuong > sp.SoLuongTon)
            {
                TempData["Loi"] = "Chỉ còn " + sp.SoLuongTon + " cuốn \"" + sp.TenSP + "\" trong kho.";
                return RedirectToAction("Details", "SanPham", new { id = id });
            }

            cart.Them(new CartItem
            {
                MaSP = sp.MaSP,
                TenSP = sp.TenSP,
                AnhBia = sp.AnhBia,
                MaLoaiBia = lb.MaLoaiBia,
                TenLoaiBia = lb.TenLoaiBia,
                DonGia = sp.GiaBan + lb.PhuThu,
                SoLuong = soLuong
            });
            TempData["ThongBao"] = "Đã thêm \"" + sp.TenSP + "\" (" + lb.TenLoaiBia + ") vào giỏ hàng.";
            return RedirectToAction("Index");
        }

        // ================= HIỆU CHỈNH =================
        [HttpPost]
        public ActionResult CapNhat(int id, int maLoaiBia, int soLuong)
        {
            var sp = db.tbl_SanPham.Find(id);
            var cart = LayGioHang(Session);
            if (sp != null)
            {
                int khac = cart.Items.Where(i => i.MaSP == id && i.MaLoaiBia != maLoaiBia).Sum(i => i.SoLuong);
                if (khac + soLuong > sp.SoLuongTon)
                {
                    TempData["Loi"] = "Chỉ còn " + sp.SoLuongTon + " cuốn \"" + sp.TenSP + "\" trong kho.";
                    return RedirectToAction("Index");
                }
            }
            cart.CapNhat(id, maLoaiBia, soLuong);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Xoa(int id, int maLoaiBia)
        {
            LayGioHang(Session).Xoa(id, maLoaiBia);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult XoaHet()
        {
            LayGioHang(Session).XoaHet();
            return RedirectToAction("Index");
        }

        // ================= ĐẶT HÀNG -> lưu SQL Server qua EF =================
        [KhachHangAuthorize]
        public ActionResult DatHang()
        {
            var cart = LayGioHang(Session);
            if (!cart.Items.Any()) return RedirectToAction("Index");

            int maKH = (int)Session["MaKH"];
            ViewBag.KhachHang = db.tbl_KhachHang.Find(maKH);
            return View(cart);
        }

        [HttpPost, KhachHangAuthorize]
        [ValidateAntiForgeryToken]
        public ActionResult DatHang(string diaChiGiao)
        {
            var cart = LayGioHang(Session);
            if (!cart.Items.Any()) return RedirectToAction("Index");

            int maKH = (int)Session["MaKH"];
            if (string.IsNullOrWhiteSpace(diaChiGiao))
            {
                TempData["Loi"] = "Vui lòng nhập địa chỉ giao hàng.";
                return RedirectToAction("DatHang");
            }

            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    var hd = new tbl_HoaDon
                    {
                        MaKH = maKH,
                        NgayDat = DateTime.Now,
                        DiaChiGiao = diaChiGiao.Trim(),
                        TongTien = cart.TongTien,
                        TrangThai = "Đã đặt"
                    };
                    db.tbl_HoaDon.Add(hd);
                    db.SaveChanges();                       // sinh MaHD

                    foreach (var it in cart.Items)
                    {
                        var sp = db.tbl_SanPham.Find(it.MaSP);
                        if (sp == null || sp.SoLuongTon < it.SoLuong)
                            throw new InvalidOperationException("Sách \"" + it.TenSP + "\" không đủ số lượng trong kho.");

                        sp.SoLuongTon -= it.SoLuong;        // trừ tồn kho
                        db.tbl_ChiTiet.Add(new tbl_ChiTiet
                        {
                            MaHD = hd.MaHD,
                            MaSP = it.MaSP,
                            MaLoaiBia = it.MaLoaiBia,
                            SoLuong = it.SoLuong,
                            DonGia = it.DonGia
                        });
                    }
                    db.SaveChanges();
                    tx.Commit();

                    cart.XoaHet();
                    return RedirectToAction("ThanhCong", new { id = hd.MaHD });
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    TempData["Loi"] = ex is InvalidOperationException ? ex.Message : "Đặt hàng thất bại, vui lòng thử lại.";
                    return RedirectToAction("Index");
                }
            }
        }

        [KhachHangAuthorize]
        public ActionResult ThanhCong(int id)
        {
            int maKH = (int)Session["MaKH"];
            var hd = db.tbl_HoaDon.FirstOrDefault(h => h.MaHD == id && h.MaKH == maKH);
            if (hd == null) return HttpNotFound();
            return View(hd);
        }
    }
}
