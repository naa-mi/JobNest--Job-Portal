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
        // GET: Jobinsert
        public ActionResult Jobinsert_Pageload()
        {
            return View();
        }

        public ActionResult JobInsert_Click(Jobinsert clsobj)
        {
            if (ModelState.IsValid)
            {
                int cid = Convert.ToInt32(Session["uid"]);

                dbobj.job_insert(cid, clsobj.title, clsobj.description,
                    clsobj.salary, clsobj.experience, clsobj.skills,
                    clsobj.requirements, clsobj.location, clsobj.lastdate);

                ViewBag.msg = "Successfully Inserted";
                return View("JobInsert_Pageload", clsobj);
            }
            else
            {
                return View("JobInsert_Pageload", clsobj);
            }
        }

    }
}