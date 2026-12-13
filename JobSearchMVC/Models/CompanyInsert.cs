using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class CompanyInsert
    {

        [Required(ErrorMessage = "Enter a valid company name")]
        public string cname { set; get; }
        [Required(ErrorMessage = "Enter website")]
        public string website { set; get; }
        [Required(ErrorMessage = "Enter email")]
        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string cemail { set; get; }
        [Required(ErrorMessage ="Enter valid address")]
        public string caddress { set; get; }
        [Required(ErrorMessage = "Enter username")]
        public string username { set; get; }
        [Required(ErrorMessage = "Enter password")]
        public string password { set; get; }
        [Required(ErrorMessage = "Confirm password")]
        [Compare("password", ErrorMessage = "Should be the same")]
        public string cpassword { set; get; }
        public string compmsg { set; get; }

    }
}