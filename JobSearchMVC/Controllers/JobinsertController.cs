using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class JobinsertController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();

        public ActionResult Jobinsert_Pageload()
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult JobInsert_Click(Jobinsert clsobj)
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            if (ModelState.IsValid)
            {
                int cid = Convert.ToInt32(Session["uid"]);

                dbobj.job_insert(cid, clsobj.title, clsobj.description,
                    clsobj.salary, clsobj.experience, clsobj.skills,
                    clsobj.requirements, clsobj.location, clsobj.lastdate);

                ViewBag.msg = "Successfully Inserted";
                ModelState.Clear();
                return View("Jobinsert_Pageload", clsobj);
            }
            else
            {
                return View("Jobinsert_Pageload", clsobj);
            }
        }

        public ActionResult My_Jobs()
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            int cid = Convert.ToInt32(Session["uid"]);

            var jobs = dbobj.jobs.Where(j => j.cid == cid).ToList();

            return View(jobs);
        }

        // Edit Job - Load Existing Details
        public ActionResult Edit_Job(int id)
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            int cid = Convert.ToInt32(Session["uid"]);

            var job = dbobj.jobs.FirstOrDefault(j =>
                j.jid == id && j.cid == cid);

            if (job == null)
                return HttpNotFound();

            return View(job);
        }

        // Edit Job - Save Changes
        [HttpPost]
        public ActionResult Edit_Job_Click(job clsobj)
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            int cid = Convert.ToInt32(Session["uid"]);

            var job = dbobj.jobs.FirstOrDefault(j =>
                j.jid == clsobj.jid && j.cid == cid);

            if (job != null)
            {
                job.title = clsobj.title;
                job.description = clsobj.description;
                job.salary = clsobj.salary;
                job.experience = clsobj.experience;
                job.skills = clsobj.skills;
                job.requirements = clsobj.requirements;
                job.location = clsobj.location;
                job.lastdate = clsobj.lastdate;

                dbobj.SaveChanges();

                return RedirectToAction("My_Jobs");
            }

            return HttpNotFound();
        }

        // Delete Job
        [HttpPost]
        public ActionResult Delete_Job(int id)
        {
            if (Session["uid"] == null)
                return RedirectToAction("Login_Pageload", "Login");

            int cid = Convert.ToInt32(Session["uid"]);

            var job = dbobj.jobs.FirstOrDefault(j =>
                j.jid == id && j.cid == cid);

            if (job != null)
            {
                dbobj.jobs.Remove(job);
                dbobj.SaveChanges();
            }

            return RedirectToAction("My_Jobs");
        }
    }
}