using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyRdsDemoProject.Models
{
    public class UserDetailsEntity
    {
        [Key]
        public int userId { get; set; }
        public string firstName { get; set; }
        public string address { get; set; }
    }
}
