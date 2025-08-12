using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class RBviewModel
    {
        [Key, Required]
        public int ID { get; set; }
        [Required]

        [RegularExpression(@"[1'2'3]")]
        public string bedCount { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }
    }
}
