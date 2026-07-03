using GWatch.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace GWatch.Controllers
{
    public class GiohangController : Controller
    {
        dbQLGWatchDataContext data = new dbQLGWatchDataContext("Data Source=LAPTOP-U40J5634;Initial Catalog=GWatch;Persist Security Info=True;User ID=sa;Password=sa;Encrypt=False");
        // GET: GioHang

        public List<Giohang> LayGiohang()
        {
            List<Giohang> lstGiohang = Session["Giohang"] as List<Giohang>;
            if (lstGiohang == null)
            {
                lstGiohang = new List<Giohang>();
                Session["Giohang"] = lstGiohang;
            }
            return lstGiohang;
        }
        public ActionResult ThemGiohang(int iMaDongHo, string strURL)
        {
            List<Giohang> lstGiohang = LayGiohang();
            Giohang sanpham = lstGiohang.Find(n => n.iMaDongHo == iMaDongHo);
            if (sanpham == null)
            {
                sanpham = new Giohang(iMaDongHo);
                lstGiohang.Add(sanpham);
                return Redirect(strURL);
            }
            else
            {
                sanpham.iSoluong++;
                return Redirect(strURL);
            }
        }
        //Tổng số lượng
        private int TongSoLuong()
        {
            int TongSoLuong = 0;
            List<Giohang> lstGiohang = Session["Giohang"] as List<Giohang>;
            if (lstGiohang != null)
            {
                TongSoLuong = lstGiohang.Sum(n => n.iSoluong);
            }
            data.SubmitChanges();
            return TongSoLuong;
        }
        //Tính tổng tiền 
        private double TongTien()
        {
            double TongTien = 0;
            List<Giohang> lstGiohang = Session["Giohang"] as List<Giohang>;
            if (lstGiohang != null)
            {
                TongTien = lstGiohang.Sum(n => n.iThanhTien);
            }
            data.SubmitChanges();
            return TongTien;
        }
        //Tạo giỏ hàng
        public ActionResult Giohang()
        {
            List<Giohang> lstGiohang = LayGiohang();
            if (lstGiohang.Count == 0)
            {
                return RedirectToAction("Index", "GWatch");
            }
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return View(lstGiohang);
        }
        public ActionResult GiohangPartial()
        {
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return PartialView();
        }
        //xóa giỏ hàng 
        public ActionResult XoaGiohang(int MaSP)
        {
            List<Giohang> lstGiohang = LayGiohang();
            Giohang sanpham = lstGiohang.SingleOrDefault(n => n.iMaDongHo == MaSP);
            if (lstGiohang != null)
            {
                lstGiohang.RemoveAll(n => n.iMaDongHo == MaSP);
                return RedirectToAction("Giohang");
            }
            if (lstGiohang.Count == 0)
            {
                return RedirectToAction("Index", "GWatch");
            }
            return RedirectToAction("Giohang");
        }
        public ActionResult Capnhatgiohang(int MaSP, FormCollection f)
        {
            List<Giohang> lstGiohang = LayGiohang();
            //Kiểm tra sách đã chọn vsào giỏ hàng hay chưa
            Giohang sanpham = lstGiohang.SingleOrDefault(n => n.iMaDongHo == MaSP);
            if (sanpham != null)
            {
                sanpham.iSoluong = int.Parse(f["txtSoluong"].ToString());
            }
            return RedirectToAction("Giohang");
        }
        //cập nhật



        [HttpGet]
        public ActionResult Dathang()
        {
            // Kiểm tra việc đăng nhập 
            if (Session["Taikhoan"] == null || Session["Taikhoan"].ToString() == "")
            {
                return RedirectToAction("Dienthongtin", "Giohang");
            }
            if (Session["Giohang"] == null)
            {
                return RedirectToAction("Index", "GWatch");
            }
            //Lay gio hang
            List<Giohang> lstGiohang = LayGiohang();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return View(lstGiohang);
        }
        //đặt hàng 
        public ActionResult Dathang(FormCollection collection)
        {
            // thêm đơn hàng
            DONDATHANG ddh = new DONDATHANG();
            KHACHHANG kh = (KHACHHANG)Session["Taikhoan"];
            List<Giohang> gh = LayGiohang();
            ddh.MaKH = kh.MaKH;
            ddh.NgayDH = DateTime.Now;
            var ngaygiao = @DateTime.Now.ToShortDateString();
            ddh.NgayGiao = DateTime.Parse(ngaygiao);
            ddh.TinhTrangGiaoHang = false;
            ddh.DaThanhToan = false;
            data.DONDATHANGs.InsertOnSubmit(ddh);
            data.SubmitChanges();
            // Thêm chi tiết dơn hàng
            foreach (var item in gh)
            {
                CHITIETDATHANG ctdh = new CHITIETDATHANG();
                ctdh.SoDH = ddh.SoDH;
                ctdh.MaDongHo = item.iMaDongHo;
                ctdh.SoLuong = item.iSoluong;
                ctdh.DonGia = (decimal)item.iDonggia;
                data.CHITIETDATHANGs.InsertOnSubmit(ctdh);
            }
            data.SubmitChanges();
            Session["Giohang"] = null;
            return RedirectToAction("Xacnhandonhang", "Giohang");

        }
        public ActionResult Xacnhandonhang()
        {
            Session["Giohang"] = null;
            return View();
        }

        [HttpGet]
        public ActionResult Dienthongtin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Dienthongtin(FormCollection collection)
        {   
            var Hoten = collection["HoTen"];
            var diachi = collection["DiaChi"];
            var sodienthoai = collection["SDT"];
            if (String.IsNullOrEmpty(Hoten))
            {
                ViewData["Loi8"] = "Họ tên không được để trống";
            }
            if (String.IsNullOrEmpty(diachi))
            {
                ViewData["Loi9"] = "Địa Chỉ không được để trống";
            }
            if (String.IsNullOrEmpty(sodienthoai))
            {
                ViewData["Loi10"] = "Số điện thoại không được để trống";
            }
            else
            {
                Customer Customer = new Customer();
                Customer.Hoten = Hoten;
                Customer.Diachi = diachi;
                Customer.Dienthoai = sodienthoai;
                Session["Customer"] = Customer;
            }

            return RedirectToAction("Dathang2", "Giohang");
        }

        [HttpGet]
        public ActionResult Dathang2()
        {
            // Kiểm tra việc đăng nhập 
            if (Session["Giohang"] == null)
            {
                return RedirectToAction("Index", "GWatch");
            }
            //Lay gio hang
            List<Giohang> lstGiohang = LayGiohang();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return View(lstGiohang);
        }
        public ActionResult Dathang2(FormCollection collection)
        {
            // thêm đơn hàng
            DONDATHANG ddh = new DONDATHANG();
            Customer ct = (Customer)Session["Customer"];
            List<Giohang> gh = LayGiohang();
            
            ddh.NgayDH = DateTime.Now;
            var ngaygiao = @DateTime.Now.ToShortDateString();
            ddh.NgayGiao = DateTime.Parse(ngaygiao);
            ddh.TinhTrangGiaoHang = false;
            ddh.DaThanhToan = false;
            data.DONDATHANGs.InsertOnSubmit(ddh);
            data.SubmitChanges();
            // Thêm chi tiết dơn hàng
            foreach (var item in gh)
            {
                CHITIETDATHANG ctdh = new CHITIETDATHANG();
                ctdh.SoDH = ddh.SoDH;
                ctdh.MaDongHo = item.iMaDongHo;
                ctdh.SoLuong = item.iSoluong;
                ctdh.DonGia = (decimal)item.iDonggia;
                data.CHITIETDATHANGs.InsertOnSubmit(ctdh);
            }
            data.SubmitChanges();
            Session["Giohang"] = null;
            return RedirectToAction("Xacnhandonhang", "Giohang");

        }
    }
}
