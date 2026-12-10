

using System.ComponentModel.DataAnnotations;

namespace OctoDrivesWeg.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string City { get; set; }

        public string Vehicle { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BookingDate { get; set; }
    }
}
