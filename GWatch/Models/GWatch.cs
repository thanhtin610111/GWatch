using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GWatch.Models
{
    public class DongHoViewModel
    {
        public DONGHO DongHo { get; set; }
        public List<HINHANH> HinhAnh { get; set; }
        public NHANHANG NhanHang { get; set; }
        public ChuDe ChuDe { get; set; }
    }
}