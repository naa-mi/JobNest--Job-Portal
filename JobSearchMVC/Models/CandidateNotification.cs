using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class CandidateNotification
    {
        public int aid { get; set; }
        public string title { get; set; }
        public string message { get; set; }
        public string appstatus { get; set; }
        public DateTime? applieddate { get; set; }
    }
}