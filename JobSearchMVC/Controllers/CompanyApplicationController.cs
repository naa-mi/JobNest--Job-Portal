using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class CompanyApplicationController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();

        public ActionResult Application_View()
        {
            int cid = Convert.ToInt32(Session["uid"]);

            var applications = dbobj.sp_company_applications(cid).ToList();

            return View(applications);
        }

        public ActionResult Application_Details(int id)
        {
            int cid = Convert.ToInt32(Session["uid"]);

            var application = dbobj.applications.FirstOrDefault(a => a.aid == id);

            if (application == null)
                return HttpNotFound();

            var job = dbobj.jobs.FirstOrDefault(j => j.jid == application.jid && j.cid == cid);

            if (job == null)
                return HttpNotFound();

            var candidate = dbobj.candidates.FirstOrDefault(c => c.can_id == application.can_id);

            CompanyApplication obj = new CompanyApplication();

            obj.aid = application.aid;
            obj.can_id =Convert.ToInt32( application.can_id);
            obj.jid = Convert.ToInt32(application.jid);
            obj.applieddate =Convert.ToDateTime( application.applieddate);
            obj.resume = application.resume;
            obj.appstatus = application.appstatus;

            obj.name = candidate.name;
            obj.email = candidate.email;
            obj.phone = candidate.phone;
            obj.qualification = candidate.qualification;
            obj.experience = candidate.experience;
            obj.skills = candidate.skills;
            obj.title = job.title;

            return View(obj);
        }

        [HttpPost]
        public ActionResult Update_Status(int aid, string appstatus)
        {
            int cid = Convert.ToInt32(Session["uid"]);

            var application = dbobj.applications.FirstOrDefault(a =>
                a.aid == aid &&
                dbobj.jobs.Any(j => j.jid == a.jid && j.cid == cid));

            if (application != null)
            {
                if (appstatus == "Approved" || appstatus == "Rejected")
                {
                    application.appstatus = appstatus;
                    dbobj.SaveChanges();
                }
            }

            return RedirectToAction("Application_View");
        }
    }
}