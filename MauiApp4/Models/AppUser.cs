using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp4.Models
{
     public class AppUser
    {
     
        public int ID { get; set; }

        public string? FirstName {  get; set; }

        public string? LastName { get; set; }

        public string? UserEmail { get; set; }
        
        public string? UserPassword { get; set; }

        public string? UserMoblie { get; set; }
 

        public bool IsAdmin { get; set; } = false;
    }
}
