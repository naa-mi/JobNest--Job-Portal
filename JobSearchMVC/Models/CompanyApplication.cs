using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class CompanyApplication
    {
        public int aid { get; set; }
        public int can_id { get; set; }
        public int jid { get; set; }
        public DateTime applieddate { get; set; }
        public string resume { get; set; }
        public string appstatus { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string qualification { get; set; }
        public string experience { get; set; }
        public string skills { get; set; }
        public string title { get; set; }
    }
}