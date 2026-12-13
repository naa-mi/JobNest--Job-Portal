using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class CandidateInsert
    {
        [Required(ErrorMessage ="Enter name")]
        public string name { set; get; }
        [Range(18,50,ErrorMessage ="Enter a vaid age")]
        public int age { set; get; }
        [Required(ErrorMessage ="Enter a valid phone number")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter a valid phone number")]
        public string phone { set; get; }
        [EmailAddress(ErrorMessage ="Enter a valid email id")]
        [Required(ErrorMessage = "Enter email")]
        public string email { get; set; }
        [Required(ErrorMessage = "Enter a valid address")]
        public string address { set; get; }
        [Required(ErrorMessage ="Enter your experience")]
        public string experience { set; get; }
        public string skills { set; get; }
        public string qualification { set; get; }
        public string resume { set; get; }
        [Required(ErrorMessage = "Enter username")]
        public string username { get; set; }
        [Required(ErrorMessage = "Enter password")]
        public string password { get; set; }
        [Compare("password", ErrorMessage = "Should be the same")]
        [Required(ErrorMessage = "Confirm password")]
        public string cpassword { get; set; }
        public string canmsg { get; set; }

    }
}