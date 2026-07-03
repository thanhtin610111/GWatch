using GWatch.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace GWatch.Controllers
{
    public class NguoiDungController : Controller
    {
        dbQLGWatchDataContext db = new dbQLGWatchDataContext("Data Source=LAPTOP-U40J5634;Initial Catalog=GWatch;Persist Security Info=True;User ID=sa;Password=sa;Encrypt=False");
      
        [HttpGet]

        public ActionResult Dangky()
        {
            return View();
        }
        [HttpPost]

        public ActionResult Dangky(FormCollection collection, KHACHHANG kh)
        {
            var hoten = collection["HotenKH"];
            var tendn = collection["TenDN"];
            var matkhau = collection["Matkhau"];
            var matkhauphaplai = collection["matkhaunhaplai"];
            var email = collection["Email"];
            var diachi = collection["diachi"];
            var dienthoai = collection["Dienthoai"];
            var ngaysinh = String.Format("{0:MM/dd/yyyy}", collection["Ngaysinh"]);
            if (String.IsNullOrEmpty(hoten))
            {
                ViewData["Loi1"] = "Họ tên khách hàng không được để trống";
            }
            if (String.IsNullOrEmpty(email))
            {
                ViewData["Loi2"] = "Email không được để trống";
            }
            if (String.IsNullOrEmpty(dienthoai))
            {
                ViewData["Loi3"] = "Số điện thoại khách hàng không được để trống";
            }
            if (String.IsNullOrEmpty(diachi))
            {
                ViewData["Loi5"] = "Địa chỉ không được để trống";
            }
            if (String.IsNullOrEmpty(tendn))
            {
                ViewData["Loi6"] = "tên đăng nhập không được để trống";
            }
            if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi7"] = "mật khẩu không được để trống";
            }
            if (String.IsNullOrEmpty(matkhauphaplai))
            {
                ViewData["Loi8"] = "vui lòng nhập mật khẩu";
            }
            else
            {
                kh.HoTen = hoten;
                kh.TaiKhoan = tendn;
                kh.MatKhau = GetShaData(matkhau);
                kh.Email = email;
                kh.DienThoaiKH = dienthoai;
                kh.DiachiKH = diachi;
                kh.NgaySinh = DateTime.Parse(ngaysinh);
                db.KHACHHANGs.InsertOnSubmit(kh);
                db.SubmitChanges();
                return RedirectToAction("Dangnhap");
            }
            return this.Dangky();
        }
        [HttpGet]
        public ActionResult Dangnhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Dangnhap(FormCollection collection)
        {
            var tendn = collection["TenDN"];
            var matkhau = collection["Matkhau"];
            if (String.IsNullOrEmpty(tendn))
            {
                ViewData["Loi6"] = "Vui lòng nhập tên đăng nhập";
            }
            else if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi7"] = "Vui lòng nhập mật khẩu ";
            }
            else
            {
                KHACHHANG kh = db.KHACHHANGs.SingleOrDefault(n => n.TaiKhoan == tendn && n.MatKhau == GetShaData(matkhau));
                if (kh != null)
                {
                    ViewBag.ThongBao = "Bạn đã đăng nhập thành công";
                    Session["Taikhoan"] = kh;
                    return RedirectToAction("Index", "GWatch");
                }
                else
                {
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
                }

            }
            return this.Dangnhap();
        }
        public static string GetShaData(string data)
        {
            SHA1 sha = SHA1.Create();
            Byte[] hasData = sha.ComputeHash(Encoding.Default.GetBytes(data));
            StringBuilder returnvalue = new StringBuilder();
            int i;
            for (i = 0; i < hasData.Length - 1; i++)
            {
                returnvalue.Append(hasData[i].ToString());
            }
            return returnvalue.ToString();
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("Index", "GWatch");
        }
        [HttpGet]
        public ActionResult DoiMatKhau()
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("Dangnhap", "NguoiDung");
            }
            else
            {

                return View();
            }
        }
        [HttpPost]
        public ActionResult DoiMatKhau(FormCollection collection)
        {
            var tendn = collection["TenDN"];
            var matkhau = collection["Matkhau"];
            var matkhaumoi = collection["Matkhaumoi"];
            if (String.IsNullOrEmpty(tendn))
            {
                ViewData["Loi1"] = "Tên đăng nhập không được đế trống";
            }
            else if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi2"] = "Mật khẩu không được đế trống";
            }
            else if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi3"] = "Mật khẩu mới không được đế trống";
            }
            else
            {
                //kiem tra tai khoan co trong database ko
                var kh = db.KHACHHANGs.SingleOrDefault(n => n.TaiKhoan == tendn && n.MatKhau == GetShaData(matkhau));
                if (kh != null)
                {
                    kh.MatKhau = GetShaData(matkhaumoi);
                    ViewBag.ThongBao = "Mật khẩu đã được đổi ";
                    db.SubmitChanges();
                    return View();
                }
                else
                {
                    ViewBag.ThongBao = "Đổi mật khẩu ko thành công ";

                }
            }
            return View();

        }
    }

}
