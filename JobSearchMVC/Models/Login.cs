using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class Login
    {
        [Required(ErrorMessage ="Enter username")]
        public string uname { set; get; }
        [Required(ErrorMessage ="Enter password")]
        public string password { set; get; }
        public string msg { set; get; }
    }
}