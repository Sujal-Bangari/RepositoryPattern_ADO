using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace ADO.crudOps.Models
{
    public class Students
    { 

        [Key]
        public int studentId { get; set; }
        public string name { get; set; }
        public int age { get; set; }    
        public string email { get; set; }
    }
}