using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class Customer
    {
        [Key, Required]
        [DataType(DataType.EmailAddress)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]  
        public string Email { get; set; }

        [Required]
        [Display(Name = "Surname")]
        [MinLength(2), MaxLength(20)]
        [RegularExpression(@"^[\w\-\'\s]+$")]

        public string Surname   { get; set; }

        [Required]
        [Display(Name = "Given Name")]
        [MinLength(2), MaxLength(20)]
        [RegularExpression(@"^[\w\-\'\s]+$")]

        public string GivenName { get; set; }

        [NotMapped] // not mapping this property to database, but exist in memory
        public string FullName => $"{GivenName} {Surname}";
        [Required]
        [RegularExpression(@"[0-9]{4}$")]
        public string Postcode  { get; set; }

        public ICollection<Booking> TheBookings { get; set; }

    }
}
