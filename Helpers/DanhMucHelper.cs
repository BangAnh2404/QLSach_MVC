using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using QLSach.Models;

namespace QLSach.Helpers
{
    /// <summary>Các hàm dùng chung cho danh mục nhiều cấp (tbl_DanhMuc tự tham chiếu MaDMCha).</summary>
    public static class DanhMucHelper
    {
        /// <summary>Dựng cây danh mục (không giới hạn số cấp): Sách giáo khoa > Sách Toán > Toán 10 ...</summary>
        public static List<DanhMucNode> BuildTree(QLSachEntities db)
        {
            var all = db.tbl_DanhMuc.OrderBy(x => x.ThuTu).ThenBy(x => x.MaDM).ToList();
            var nodes = all.ToDictionary(x => x.MaDM,
                x => new DanhMucNode { MaDM = x.MaDM, TenDM = x.TenDM });
            var roots = new List<DanhMucNode>();
            foreach (var x in all)
            {
                if (x.MaDMCha.HasValue && nodes.ContainsKey(x.MaDMCha.Value))
                    nodes[x.MaDMCha.Value].Con.Add(nodes[x.MaDM]);
                else
                    roots.Add(nodes[x.MaDM]);
            }
            return roots;
        }

        /// <summary>Danh sách Id của danh mục + toàn bộ danh mục con cháu (để lọc: chọn "Sách Toán" thì ra cả Toán 10/11/12).</summary>
        public static List<int> LayIdCon(QLSachEntities db, int maDM)
        {
            var all = db.tbl_DanhMuc.Select(x => new { x.MaDM, x.MaDMCha }).ToList();
            var ids = new List<int> { maDM };
            for (int i = 0; i < ids.Count; i++)
            {
                int cur = ids[i];
                ids.AddRange(all.Where(x => x.MaDMCha == cur).Select(x => x.MaDM));
            }
            return ids;
        }

        /// <summary>Đường dẫn từ gốc tới danh mục (dùng cho breadcrumb).</summary>
        public static List<tbl_DanhMuc> DuongDan(QLSachEntities db, int maDM)
        {
            var path = new List<tbl_DanhMuc>();
            var cur = db.tbl_DanhMuc.Find(maDM);
            while (cur != null)
            {
                path.Insert(0, cur);
                cur = cur.MaDMCha.HasValue ? db.tbl_DanhMuc.Find(cur.MaDMCha.Value) : null;
            }
            return path;
        }

        /// <summary>Danh sách thụt lề cho DropDownList.</summary>
        public static List<SelectListItem> DanhSachChon(QLSachEntities db)
        {
            var list = new List<SelectListItem>();
            Action<List<DanhMucNode>, int> walk = null;
            walk = (nodes, depth) =>
            {
                foreach (var n in nodes)
                {
                    list.Add(new SelectListItem
                    {
                        Value = n.MaDM.ToString(),
                        Text = new string('\u00A0', depth * 4) + (depth > 0 ? "└ " : "") + n.TenDM
                    });
                    walk(n.Con, depth + 1);
                }
            };
            walk(BuildTree(db), 0);
            return list;
        }
    }
}
