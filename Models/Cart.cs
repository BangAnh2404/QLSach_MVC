using System;
using System.Collections.Generic;
using System.Linq;

namespace QLSach.Models
{
    /// <summary>Một dòng trong giỏ: cùng 1 sách nhưng khác loại bìa = 2 dòng khác nhau.</summary>
    [Serializable]
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string AnhBia { get; set; }
        public int MaLoaiBia { get; set; }
        public string TenLoaiBia { get; set; }
        public decimal DonGia { get; set; }      // = GiaBan + PhuThu của loại bìa
        public int SoLuong { get; set; }
        public decimal ThanhTien { get { return DonGia * SoLuong; } }
    }

    [Serializable]
    public class Cart
    {
        public List<CartItem> Items { get; private set; }
        public Cart() { Items = new List<CartItem>(); }

        public int TongSoLuong { get { return Items.Sum(i => i.SoLuong); } }
        public decimal TongTien { get { return Items.Sum(i => i.ThanhTien); } }

        public int SoLuongCuaSach(int maSP) { return Items.Where(i => i.MaSP == maSP).Sum(i => i.SoLuong); }

        public void Them(CartItem moi)
        {
            var c = Items.FirstOrDefault(i => i.MaSP == moi.MaSP && i.MaLoaiBia == moi.MaLoaiBia);
            if (c == null) Items.Add(moi);
            else c.SoLuong += moi.SoLuong;
        }

        public void CapNhat(int maSP, int maLoaiBia, int soLuong)
        {
            var c = Items.FirstOrDefault(i => i.MaSP == maSP && i.MaLoaiBia == maLoaiBia);
            if (c == null) return;
            if (soLuong <= 0) Items.Remove(c); else c.SoLuong = soLuong;
        }

        public void Xoa(int maSP, int maLoaiBia)
        {
            Items.RemoveAll(i => i.MaSP == maSP && i.MaLoaiBia == maLoaiBia);
        }

        public void XoaHet() { Items.Clear(); }
    }
}
