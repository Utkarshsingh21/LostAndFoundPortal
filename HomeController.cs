using ProjectL_F.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjectL_F.Controllers
{
    public class HomeController : Controller
    {
        LostFoundEntities1 db = new LostFoundEntities1();
        // GET: Home
        public ActionResult Index()
        {
            List<NotificationMaster> lst = db.NotificationMasters.OrderByDescending(x =>x.NotId).Take(3).ToList();
            return View(lst);
        }
        public ActionResult AboutUs()
        {
            return View();
        }
        public ActionResult ContactUs()
        {
            return View();
        }
        public ActionResult ReportLostItem()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ReportLostItem(LostItemMaster ob)
        {
            string msg = "";
            try
            {
                ob.ReportDate = DateTime.Now;
                ob.IsFound = true;
                ob.Status = "Pending";
                db.LostItemMasters.Add(ob);
                db.SaveChanges();
                msg = "Item Reported Lost Succesfully";
            }
            catch
            {
                msg = "Sorry! Technical Issue Occured";
            }
            ViewBag.Result = msg;
            return View();
        }
        public ActionResult Gallery()
        {
            List<LostItemMaster> lst = db.LostItemMasters.ToList();
            return View(lst);
        }
        public ActionResult AdminLogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AdminLogin(AdminMaster ob)
        {
            AdminMaster lmdb = db.AdminMasters.SingleOrDefault(x=>x.EmailId == ob.EmailId && x.Password == ob.Password);
            if (lmdb != null)
            {
                Session["Admin"] = ob.EmailId;

                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.Message = "Invalid Username or Password";
                return View();
            }
            
        }
        public ActionResult Notification()
        {
            return View();
        }
        public ActionResult Enquiry()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Enquiry(EnquiryMaster ob)
        {
            string msg = "";
            try
            {
                ob.EnquiryDate = DateTime.Now;
                db.EnquiryMasters.Add(ob);
                db.SaveChanges();
                msg = "Enquiry Sent Successfully";
                Mailer m = new Mailer();
                ob.Message = "Thanks for Your enquiry.We Will Contact you soon.";
                m.SendMyEmail(ob.Email,ob.Subject,ob.Message);    

            }
            catch
            {
                msg = "Sorry Technical Issue";
            }
            ViewBag.Result = msg;
            return View();
        }
        public ActionResult DeveloperPage()
        {
            return View();
        }

    }
}