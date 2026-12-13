using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class Application
    {
        public int aid { get; set; }
        public int can_id { get; set; }
        public int jid { get; set; }
        public DateTime applieddate { get; set; }
        public string resume { get; set; }
        public string appstatus { get; set; }
    }
}
