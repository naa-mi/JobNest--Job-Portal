using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class LoginController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();
        // GET: Login
            public ActionResult Login_Pageload()
            {
                return View();
            }
            public ActionResult CompanyHome()
            {
                return View();
            }
            public ActionResult CandidateHome()
            {
                var jobs = dbobj.sp_displayjobs().ToList();
                return View(jobs);
            }
            public ActionResult Login_Click(Login objcls)
            {
                if (ModelState.IsValid)
                {
                    var val = dbobj.sp_countid(objcls.uname, objcls.password).First();
                    if (val == 1)
                    {
                        var uid = dbobj.sp_logid(objcls.uname, objcls.password).FirstOrDefault();
                        Session["uid"] = uid;
                        Session["uname"] = objcls.uname;

                        var logtype = dbobj.sp_logtype(objcls.uname, objcls.password).FirstOrDefault();
                    Session["role"] = logtype;
                    if (logtype == "company")
                        {
                            return RedirectToAction("CompanyHome");
                        }
                        else if (logtype == "candidate")
                        {
                            return RedirectToAction("jobview_pageload", "JobView");
                        }
                    }
                    else
                    {
                        ModelState.Clear();
                        objcls.msg = "Invalid Username and Password";
                        return View("Login_Pageload", objcls);
                    }
                }
                else
                {
                    ModelState.Clear();
                    objcls.msg = "Invalid Login";
                    return View("Login_Pageload", objcls);
                }
                return View("Login_Pageload", objcls);
            }
            public ActionResult Logout()
            {
                Session.Clear();
                return RedirectToAction("Login_Pageload", "Login");
            }
        }
    }