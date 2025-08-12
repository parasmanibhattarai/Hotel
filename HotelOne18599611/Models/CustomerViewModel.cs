using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HotelOne18599611.Models
{
    public class CustomerViewModel
    {
        
        [Required]
        [Display(Name = "Surname")]
        [MinLength(2), MaxLength(20)]
        [RegularExpression(@"^[\w\-\'\s]+$")]

        public string Surname { get; set; }

        [Required]
        [Display(Name = "Given Name")]
        [MinLength(2), MaxLength(20)]
        [RegularExpression(@"^[\w\-\'\s]+$")]

        public string GivenName { get; set; }
        [Required]
        [RegularExpression(@"[0-9]{4}$")]
        public string Postcode { get; set; }
    }
}
