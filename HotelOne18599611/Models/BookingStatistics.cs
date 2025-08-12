using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class BookingStatistics
    {
        [Display(Name = "Room ID")]
        public int Roomid { get; set; }
        [Display(Name = "Number of Bookings")]
        public int numBookings { get; set; }
    }
}
