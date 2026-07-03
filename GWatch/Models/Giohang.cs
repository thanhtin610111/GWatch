using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GWatch.Models
{
    public class Giohang
    {
        dbQLGWatchDataContext data = new dbQLGWatchDataContext("Data Source=LAPTOP-U40J5634;Initial Catalog=GWatch;Persist Security Info=True;User ID=sa;Password=sa;Encrypt=False");
        public int iMaDongHo
        {
            set; get;
        }
        public string iTenDongHo
        {
            set; get;
        }
        public string iAnhbia
        {
            set; get;
        }
        public Double iDonggia
        {
            set; get;
        }
        public int iSoluong
        {
            set; get;
        }
        public Double iThanhTien
        {
            get { return iSoluong * iDonggia; }
        }
        public Giohang(int MaDongHo)
        {
            iMaDongHo = MaDongHo;
            DONGHO dongho = data.DONGHOs.Single(n => n.MaDongHo == iMaDongHo);
            iTenDongHo = dongho.TenDongHo;
            iAnhbia = dongho.AnhBia;
            iDonggia = double.Parse(dongho.GiaBan.ToString());
            iSoluong = 1;
        }
    }
    public class Customer
    {
        public string Hoten { get; set; }
        public string Diachi { get; set; }
        public string Dienthoai { get; set; }
    }
}