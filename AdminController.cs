using ProjectL_F.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjectL_F.Controllers
{
    public class AdminController : Controller
    {
        LostFoundEntities1 db = new LostFoundEntities1();
        // GET: Admin
        public ActionResult Index()
        {
            List<LostItemMaster> lst = db.LostItemMasters.ToList();
            return View(lst);
        }
        public ActionResult StatusControl() 
        {
            List <LostItemMaster> lst = db.LostItemMasters.ToList();
            return View(lst);
        }
        public ActionResult UpdateStatus(int id)
        {
            LostItemMaster OneItem = db.LostItemMasters.Find(id);
            return View(OneItem);
        }
        [HttpPost]
        public ActionResult UpdateStatus(LostItemMaster ob)
        {
            string msg = "";
            try
            {
                LostItemMaster stdb = db.LostItemMasters.SingleOrDefault(x => x.ItemId == ob.ItemId);
                if (stdb != null)
                {
                    stdb.ItemName = ob.ItemName;
                    stdb.Description = ob.Description;
                    stdb.Location = ob.Location;
                    stdb.Status = ob.Status;
                    stdb.IsFound = Convert.ToBoolean(ob.IsFound);
                    stdb.Name = ob.Name;
                    stdb.MobileNo = ob.MobileNo;
                    db.Entry(stdb);
                    db.SaveChanges();
                    msg = "Lost Item Status Was Changed Succesfully..";
                }
                else
                {
                    msg = "No Record Found For This Item.";
                }
            }
            catch
            {
                msg = "Sorry! Technical Issue Has Occurred.";
            }
            TempData["Message"] = msg;
            return RedirectToAction("StatusControl");
        }
        public ActionResult ManageEnquiries()
        {
            List<EnquiryMaster> lst = db.EnquiryMasters.ToList();
            return View(lst);
        }
        public ActionResult DeleteEnquiry(int id)
        {
            string msg = "";
            EnquiryMaster emdb = db.EnquiryMasters.Find(id);
            if (emdb != null)
            {
                db.EnquiryMasters.Remove(emdb);
                db.SaveChanges();
            }
            else
            {
                msg = "Enquiry was not deleted due technical Issue";
            }
            TempData["Message"] = msg;
            return RedirectToAction("ManageEnquiries");
        }
        public ActionResult ManageNotification()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ManageNotification(NotificationMaster nm)
        {
            string msg = "";
            try
            {
                nm.AddedOn = DateTime.Now;
                db.NotificationMasters.Add(nm);
                db.SaveChanges();
                msg = "Notification Added Successfully";
            }
            catch {
                msg = "Sorry Technical Issue Occured";
            }
            ViewBag.Result = msg;
            return View();
        }
    }
}