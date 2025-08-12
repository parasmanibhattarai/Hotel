using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HotelOne18599611.Models
{
    public class Booking
    {
        //Primary Key
        [Key, Required]
        public int ID { get; set; }
        //foreign key
        public int RoomID   { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        //foreign Key
        public string CustomerEmail { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckIn { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOut { get; set; }
        [Range(1, 1070.50)]
        public decimal Cost { get; set; }
        
        //Navigation Properties
        public Room TheRoom { get; set; }
        public Customer TheCustomer { get; set; }

        internal Booking OrderBy(Func<object, object> p)
        {
            throw new NotImplementedException();
        }
    }
}
