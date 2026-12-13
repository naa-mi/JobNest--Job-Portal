
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class AddApplicationController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();

        public ActionResult Apllication_load(int? id)
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            if (id == null)
                return RedirectToAction("jobview_pageload", "JobView");

            var job = dbobj.sp_displayjobs()
                .FirstOrDefault(j => j.jid == id);

            if (job == null)
                return HttpNotFound();

            ViewBag.title = job.title;
            ViewBag.cname = job.cname;
            ViewBag.description = job.description;
            ViewBag.salary = job.salary;
            ViewBag.experience = job.experience;
            ViewBag.skills = job.skills;
            ViewBag.requirements = job.requirements;
            ViewBag.location = job.location;
            ViewBag.lastdate = job.lastdate;
            ViewBag.msg = TempData["msg"];

            int canid = Convert.ToInt32(Session["uid"]);

            var candidate = dbobj.candidates
                .FirstOrDefault(c => c.can_id == canid);

            Application obj = new Application();
            obj.jid = id.Value;
            obj.resume = candidate.resume;

            return View(obj);
        }

        public ActionResult Apply_Click(Application clsobj, HttpPostedFileBase file)
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            int canid = Convert.ToInt32(Session["uid"]);

            var candidate = dbobj.candidates
                .FirstOrDefault(c => c.can_id == canid);

            if (candidate != null)
            {
                string resume = candidate.resume;

                if (file != null && file.ContentLength > 0)
                {
                    string fname = System.IO.Path.GetFileName(file.FileName);
                    string path = Server.MapPath("~/PHS/" + fname);

                    file.SaveAs(path);
                    resume = "~/PHS/" + fname;
                }

                dbobj.application_insert(
                    canid, clsobj.jid, DateTime.Now, resume, "Pending");

                TempData["msg"] = "Successfully Applied";
            }

            return RedirectToAction("Apllication_load",
                new { id = clsobj.jid });
        }
    }
}
