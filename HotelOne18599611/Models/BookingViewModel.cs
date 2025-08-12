using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class BookingViewModel
    {

        [Required]
        public int id { get; set; }
        //foreign Key
        [Required]
        [Range(1, 16)]
        public int RoomId { get; set; }
        
        public string CustomerEmail { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 1070.50)]
        public decimal BookingCost { get; set; }
    }
}
