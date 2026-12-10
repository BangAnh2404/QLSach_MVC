using System.Collections.Generic;
using System.Linq;

namespace QLSach.Models
{
    public class DanhMucNode
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; }
        public List<DanhMucNode> Con { get; set; }

        public DanhMucNode() { Con = new List<DanhMucNode>(); }

        /// <summary>Nút này (hoặc con cháu của nó) có phải là danh mục đang chọn?</summary>
        public bool ChuaId(int? id)
        {
            return id.HasValue && (MaDM == id.Value || Con.Any(c => c.ChuaId(id)));
        }
    }
}
