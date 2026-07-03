using GWatch.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.Web.UI;

namespace GWatch.Controllers
{
    public class GWatchController : Controller
    {
        dbQLGWatchDataContext data = new dbQLGWatchDataContext("Data Source=LAPTOP-U40J5634;Initial Catalog=GWatch;Persist Security Info=True;User ID=sa;Password=sa;Encrypt=False");
        // GET: GWatch
       
        public ActionResult Index(int? page)
        {
            int pageNumber = (page ?? 1);
            int pageSize = 8;
            return View(data.DONGHOs.ToList().OrderByDescending(n => n.MaDongHo).ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Details(int maDongHo)
        {
            var dongHo = data.DONGHOs.Where(dh => dh.MaDongHo == maDongHo).Select(dh => new DongHoViewModel
            {
                DongHo = dh,
                HinhAnh = data.HINHANHs.Where(ha => ha.MaDongHo == dh.MaDongHo)
             .ToList(),
                NhanHang = data.NHANHANGs.Where(nh => nh.MaNH == dh.MaNH).FirstOrDefault()
                }).ToList();
                
            return View(dongHo);
        }
        public ActionResult Chude()
        {
            var chude = from cd in data.ChuDes select cd;
            return PartialView(chude);
        }
        public ActionResult Nhanhang()
        {
            var Nhanhang = from cd in data.NHANHANGs select cd;
            return PartialView(Nhanhang);
        }
        public ActionResult SPTheochude(int? page,int id)
        {
            int pageSize = 8;
            int pageNum = (page ?? 1);
            var dongHos = data.DONGHOs.Where(dh => dh.MaCD == id)
                               .OrderByDescending(dh => dh.MaCD)
                               .ToPagedList(pageNum, pageSize);
            return View(dongHos);

        }
        public ActionResult SPTheoNhanhang(int? page, int id) 
        {
            int pageSize = 8;
            int pageNum = (page ?? 1);
            var dongHos = data.DONGHOs.Where(dh => dh.MaNH == id)
                               .OrderByDescending(dh => dh.MaNH)
                               .ToPagedList(pageNum, pageSize);
            return View(dongHos);
        }
        public ActionResult Search(string searchString)
        {
            var links = from l in data.DONGHOs
                        select l;

            if (!String.IsNullOrEmpty(searchString))
            {
                links = links.Where(s => s.TenDongHo.Contains(searchString));
            }

            return View(links);
        }
        public ActionResult taikhoan()
        {
            KHACHHANG kh = (KHACHHANG)Session["Taikhoan"];
            if (kh == null)
            {
                return Content("Tài khoản của bạn ");
            }
            else
                return Content("Xin chào, " + @kh.TaiKhoan);
        }
    }
}