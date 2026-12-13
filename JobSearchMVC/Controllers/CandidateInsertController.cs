using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class CandidateInsertController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();
        // GET: CandidateInsert
        public ActionResult CandidateInsert_Pageload()
        {

            return View();
        }

        public ActionResult Candidate_click(CandidateInsert clsobj,HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\PHS", fname);
                    clsobj.resume = fullpath;
                }

                var mid = dbobj.maxidlogin().FirstOrDefault();
                int id = Convert.ToInt32(mid);
                int userid = 0;
                if (id == 0)
                {
                    userid = 1;
                }
                else
                {
                    userid = id + 1;
                }
                dbobj.candidate_reg(userid, clsobj.name, clsobj.age, clsobj.phone, clsobj.email,clsobj.address,clsobj.experience,clsobj.skills,clsobj.qualification,clsobj.resume);
                dbobj.user_insert(userid, clsobj.username, clsobj.password, "candidate");
                clsobj.canmsg = "Succesfully Inserted";
                return View("CandidateInsert_Pageload", clsobj);
            }
            else
            {
                return View("CandidateInsert_Pageload", clsobj);
            }

        }
    }
}