using System.ComponentModel.DataAnnotations;

namespace CLJ_AirportOps.Models
{
    public class Airline
    {
        public int AirlineId { get; set; }

        [Required(ErrorMessage = "Numele este obligatoriu")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Codul IATA este obligatoriu")]
        [StringLength(3, MinimumLength = 2)]
        public required string IataCode { get; set; }

        [Required(ErrorMessage = "Țara este obligatorie")]
        public required string Country { get; set; }

        public ICollection<Flight>? Flights { get; set; }
    }
}
