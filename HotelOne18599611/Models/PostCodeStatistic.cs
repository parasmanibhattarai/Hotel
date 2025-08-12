using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class PostCodeStatistic
    {

        [Display(Name = "Postcode")]
        public String postCode { get; set; }
        [Display(Name = "Number of Customers")]
        public int numofCustomer { get; set; }
    }
}
