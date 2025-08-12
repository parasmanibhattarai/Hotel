using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class TwoBookings
    {
        [Required, EmailAddress]
        public string BookingA { get; set; }
        [Required, EmailAddress]
        public string BookingB { get; set; }
    }
}
