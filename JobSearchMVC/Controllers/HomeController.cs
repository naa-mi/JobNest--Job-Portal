
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class HomeController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        public ActionResult Notifications()
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            int uid = Convert.ToInt32(Session["uid"]);

            var notifications = (from a in dbobj.applications
                                 join j in dbobj.jobs on a.jid equals j.jid
                                 where a.can_id == uid
                                 orderby a.applieddate descending
                                 select new CandidateNotification
                                 {
                                     aid = a.aid,
                                     title = j.title,
                                     appstatus = a.appstatus,
                                     applieddate = a.applieddate,
                                     message = a.appstatus == "Pending"
                                         ? "Your application has been sent. Waiting for the company's response."
                                         : a.appstatus == "Approved"
                                             ? "Congratulations! Your application has been approved."
                                             : "Your application was not selected."
                                 }).ToList();

            return View(notifications);
        }
    }
}
