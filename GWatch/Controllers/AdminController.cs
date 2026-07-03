using GWatch.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.IO;
using System.Media;
namespace GWatch.Controllers
{
    public class AdminController : Controller
    {
        dbQLGWatchDataContext db = new dbQLGWatchDataContext("Data Source=LAPTOP-U40J5634;Initial Catalog=GWatch;Persist Security Info=True;User ID=sa;Password=sa;Encrypt=False");

        // GET: Admin
        public ActionResult Index()
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("login");
            }
            return View();
        }
        public ActionResult Dongho(int? page)
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("login");
            }
            int pageNumber = page ?? 1;
            int pageSize = 10;
            return View(db.DONGHOs.ToList().OrderBy(n => n.MaDongHo).ToPagedList(pageNumber, pageSize));
        }
        public ActionResult login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult login(FormCollection collection)
        {
            var tendn = collection["username"];
            var matkhau = collection["password"];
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
                ADMIN admin = db.ADMINs.SingleOrDefault(n => n.UserAdmin == tendn && n.PassAdmin == matkhau);
                if (admin != null)
                {
                    ViewBag.ThongBao = "Bạn đã đăng nhập thành công";
                    Session["Taikhoan"] = admin;
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
                }

            }
            return View();
        }

        [HttpGet]
        public ActionResult ThemmoiDongho()
        {
             if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("login");
            }
            else
            {


                ViewBag.MaCD = new SelectList(db.ChuDes.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChude");
                ViewBag.MaNH = new SelectList(db.NHANHANGs.ToList().OrderBy(n => n.TenNH), "MaNH", "TenNH");
                return View();
            }
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemmoiDongho(DONGHO dongho, HttpPostedFileBase fileupload)
        {
            
            ViewBag.MaCD = new SelectList(db.ChuDes.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChude");
            ViewBag.MaNH = new SelectList(db.NHANHANGs.ToList().OrderBy(n => n.TenNH), "MaNH", "TenNH");
            if (fileupload == null)
            {
                ViewBag.Thongbao = "Chọn hình ảnh vào";
                return View();
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var fileName = Path.GetFileName(fileupload.FileName);
                    var path = Path.Combine(Server.MapPath("~/images/"), fileName);
                    if (System.IO.File.Exists(path))
                        ViewBag.Thongbao = "Hình ảnh đã tồn tại";
                    else
                    {
                        fileupload.SaveAs(path);
                    }
                    dongho.AnhBia = fileName;
                    db.DONGHOs.InsertOnSubmit(dongho);
                    db.SubmitChanges();
                }
                return RedirectToAction("Dongho");
            }


        }
        [HttpGet]
        public ActionResult Xoadongho(int id)
        {
            
            //lay pthuc can xoa
            DONGHO dongho = db.DONGHOs.SingleOrDefault(n => n.MaDongHo == id);
            ViewBag.Madongho = dongho.MaDongHo;
            if (dongho == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(dongho);
        }
        [HttpPost, ActionName("Xoadongho")]
        public ActionResult Xacnhanxoa(int id)
        {
            DONGHO dongho = db.DONGHOs.SingleOrDefault(n => n.MaDongHo == id);
            ViewBag.MaDongho = dongho.MaDongHo;
            if (dongho == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            db.DONGHOs.DeleteOnSubmit(dongho);
            db.SubmitChanges();
            return RedirectToAction("Dongho");

        }
        [HttpGet]

        public ActionResult Suadongho(int id)
        {
            DONGHO dongho = db.DONGHOs.SingleOrDefault(n => n.MaDongHo == id);
            ViewBag.MaDongho = dongho.MaDongHo;
            if (dongho == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            ViewBag.MaCD = new SelectList(db.ChuDes.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChude", dongho.MaCD);
            ViewBag.MaNH = new SelectList(db.NHANHANGs.ToList().OrderBy(n => n.TenNH), "MaNH", "TenNH", dongho.MaNH);
            return View(dongho);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Suadongho(int id, DONGHO dongho, HttpPostedFileBase fileupload)
        {
            ViewBag.MaCD = new SelectList(db.ChuDes.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChude", dongho.MaCD);
            ViewBag.MaNH = new SelectList(db.NHANHANGs.ToList().OrderBy(n => n.MaNH), "MaNXB", "TenNXB", dongho.MaNH);
            DONGHO updateDongho = db.DONGHOs.SingleOrDefault(n => n.MaDongHo == id);

            if (fileupload != null && fileupload.ContentLength > 0)
            {   

                // Generate a unique filename
                string fileName = Path.GetFileName(fileupload.FileName);

                string extension = Path.GetExtension(fileName);
                fileName = Guid.NewGuid().ToString() + extension;
                dongho.AnhBia = fileName;
                // Save the image to the folder
                string path = Path.Combine(Server.MapPath("~/images/"), fileName);
                fileupload.SaveAs(path);
                
            }
            else
            {
                dongho.AnhBia = updateDongho.AnhBia;
            }
  
            updateDongho.TenDongHo = dongho.TenDongHo;
            updateDongho.GiaBan = dongho.GiaBan;
            updateDongho.MaCD = dongho.MaCD;
            updateDongho.MaNH = dongho.MaNH;
            updateDongho.DoiTuong = dongho.DoiTuong;
            updateDongho.LoaiMay = dongho.LoaiMay;
            updateDongho.ChatLieuDay = dongho.ChatLieuDay;
            updateDongho.DoDay = dongho.DoDay;
            updateDongho.BoMay = dongho.BoMay;
            updateDongho.XuatXu = dongho.XuatXu;
            updateDongho.KhangNuoc = dongho.KhangNuoc;
            updateDongho.ChatLieuKinh = dongho.ChatLieuKinh;
            updateDongho.SizeMat = dongho.SizeMat;
            updateDongho.AnhBia = dongho.AnhBia;
            updateDongho.MoTa = dongho.MoTa;
            updateDongho.SoLuongTon = dongho.SoLuongTon;
         
            UpdateModel(updateDongho);
            db.SubmitChanges();

            return RedirectToAction("Dongho");

        }
        public ActionResult Nhanhang(int? page)
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("login");
            }
            int pageNumber = page ?? 1;
            int pageSize = 10;
            return View(db.NHANHANGs.ToList().OrderBy(n => n.MaNH).ToPagedList(pageNumber, pageSize));
        }
        [HttpGet]
        public ActionResult ThemmoiNhanhang()
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("login");
            }
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemmoiNhanhang(NHANHANG nhanhang)
        {
            if (ModelState.IsValid)
            {
                db.NHANHANGs.InsertOnSubmit(nhanhang);
                db.SubmitChanges();

            }
                return RedirectToAction("Nhanhang");
            }
       
        [HttpGet]
        public ActionResult Xoanhanhang(int id)
        {
            //lay pthuc can xoa
            NHANHANG nhanhang = db.NHANHANGs.SingleOrDefault(n => n.MaNH  == id);
            ViewBag.Manhanhang = nhanhang.MaNH;
            if (nhanhang == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(nhanhang);
        }
        [HttpPost, ActionName("Xoanhanhang")]
        public ActionResult Xacnhanxoanhanhang(int id)
        {
            NHANHANG nhanhang = db.NHANHANGs.SingleOrDefault(n => n.MaNH == id);
            ViewBag.Manhanhang = nhanhang.MaNH;
            if (nhanhang == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            db.NHANHANGs.DeleteOnSubmit(nhanhang);
            db.SubmitChanges();
            return RedirectToAction("nhanhang");

        }


        [HttpGet]
        public ActionResult Suanhanhang(int id)
        {
            NHANHANG nhanhang = db.NHANHANGs.SingleOrDefault(n => n.MaNH == id);
            ViewBag.Manhanhang = nhanhang.MaNH;
            if (nhanhang == null)
            {
                Response.StatusCode = 404;
                return null;
            }
           
            return View(nhanhang);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Suanhanhang(int id, NHANHANG nhanhang)
        {

            NHANHANG updateNhanhang = db.NHANHANGs.SingleOrDefault(n => n.MaNH == id);

            updateNhanhang.TenNH = nhanhang.TenNH;
            updateNhanhang.DiaChi = nhanhang.DiaChi;
            updateNhanhang.DienThoai = nhanhang.DienThoai;
            UpdateModel(updateNhanhang);
            db.SubmitChanges();
            return RedirectToAction("Nhanhang");

        }
    }
}