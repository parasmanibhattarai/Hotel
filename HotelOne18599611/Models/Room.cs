using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class Room
    {
        [Key, Required]
        public int ID {  get; set; }
        [Required]
        [RegularExpression(@"[G'g'1'2'3]")]
        public string Level { get; set; }
        [Required]
        [RegularExpression(@"[1'2'3]")]
        public string BedCount { get; set; }
        [Required]
        [Range(50, 300)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
        public ICollection<Booking> TheBookings { get; set; }

    }
}
