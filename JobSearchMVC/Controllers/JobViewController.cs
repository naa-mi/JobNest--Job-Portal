
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace JobSearchMVC.Controllers
{
    public class JobViewController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();

        // GET: JobView
        public ActionResult jobview_pageload()
        {
            return View(GetJobList());
        }

        private Jobsearch GetJobList()
        {
            var joblists = new Jobsearch();

            var job = dbobj.sp_displayjobs().ToList();

            foreach (var j in job)
            {
                var jobobj = new JobList();

                jobobj.jid = j.jid;
                jobobj.cid = j.cid;
                jobobj.cname = j.cname;
                jobobj.title = j.title;
                jobobj.description = j.description;
                jobobj.salary = j.salary;
                jobobj.experience = j.experience;
                jobobj.skills = j.skills;
                jobobj.requirements = j.requirements;
                jobobj.location = j.location;
                jobobj.lastdate = j.lastdate;

                joblists.selectjob.Add(jobobj);
            }

            return joblists;
        }

        public ActionResult searchjob_click(Jobsearch clsobj)
        {
            string qry = "";

            if (!string.IsNullOrWhiteSpace(clsobj.insertse.experience))
            {
                qry += " AND experience LIKE '%" + clsobj.insertse.experience + "%'";
            }

            if (!string.IsNullOrWhiteSpace(clsobj.insertse.skills))
            {
                qry += " AND skills LIKE '%" + clsobj.insertse.skills + "%'";
            }

            if (!string.IsNullOrWhiteSpace(clsobj.insertse.location))
            {
                qry += " AND location LIKE '%" + clsobj.insertse.location + "%'";
            }

            string salary = Request.Form["salaryrange"];

            if (!string.IsNullOrWhiteSpace(salary))
            {
                if (salary.Contains("-"))
                {
                    string[] range = salary.Split('-');

                    int minsalary = Convert.ToInt32(range[0].Trim());
                    int maxsalary = Convert.ToInt32(range[1].Trim());

                    qry += " AND salary BETWEEN " + minsalary + " AND " + maxsalary;
                }
                else
                {
                    int minsalary = Convert.ToInt32(salary);

                    qry += " AND salary >= " + minsalary;
                }
            }

            return View("jobview_pageload", getdata(qry));
        }

        private Jobsearch getdata(string qry)
        {
            using (var con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["JobSearchDB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_jobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QRY", qry);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                var joblist = new Jobsearch();
                

                while (dr.Read())
                {
                    var jobcls = new JobList();

                    jobcls.jid = Convert.ToInt32(dr["jid"]);
                    jobcls.cid = Convert.ToInt32(dr["cid"]);
                    jobcls.title = dr["title"].ToString();
                    jobcls.description = dr["description"].ToString();
                    jobcls.salary = Convert.ToInt32(dr["salary"]);
                    jobcls.experience = dr["experience"].ToString();
                    jobcls.skills = dr["skills"].ToString();
                    jobcls.requirements = dr["requirements"].ToString();
                    jobcls.location = dr["location"].ToString();
                    jobcls.lastdate = Convert.ToDateTime(dr["lastdate"]);

                    joblist.selectjob.Add(jobcls);
                }

                con.Close();

                return joblist;
            }
        }
    }
}
