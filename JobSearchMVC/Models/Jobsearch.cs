using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class Jobsearch
    {
        public List<JobList> selectjob { get; set; }
        public JobList insertse { get; set; }

        public Jobsearch()
        {
            selectjob = new List<JobList>();
            insertse = new JobList();
        }
    }
}