using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class CompanyInsertController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();
        // GET: CompanyInsert
        public ActionResult CompanyInsert_Pageload()
        {
            return View();
        }

        public ActionResult Company_click(CompanyInsert clsobj)
        {
            if (ModelState.IsValid)
            {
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
                dbobj.company_reg(userid, clsobj.cname, clsobj.website, clsobj.cemail, clsobj.caddress);
                dbobj.user_insert(userid, clsobj.username, clsobj.password, "company");
                clsobj.compmsg = "Succesfully Inserted";
                return View("CompanyInsert_Pageload", clsobj);
            }
            else
            {
                return View("CompanyInsert_Pageload", clsobj);
            }

        }
    }
}