using System.ComponentModel.DataAnnotations;

namespace CLJ_AirportOps.Models
{
    public class Aircraft
    {
        public int AircraftId { get; set; }

        [Required(ErrorMessage = "Modelul aeronavei este obligatoriu")]
        public required string Model { get; set; }

        [Required(ErrorMessage = "Producătorul este obligatoriu")]
        public required string Manufacturer { get; set; }

        [Range(1, 1000, ErrorMessage = "Numărul de locuri trebuie să fie între 1 și 1000")]
        public int Seats { get; set; }

        public ICollection<Flight>? Flights { get; set; }
    }
}
