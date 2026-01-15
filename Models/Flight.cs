using System.ComponentModel.DataAnnotations;

namespace CLJ_AirportOps.Models
{
    public class Flight
    {
        public int FlightId { get; set; }

        [Required(ErrorMessage = "Numărul zborului este obligatoriu")]
        [StringLength(10, ErrorMessage = "Numărul zborului poate avea maxim 10 caractere (ex: W61234)")]
        public required string FlightNumber { get; set; }

        [Required(ErrorMessage = "Destinația este obligatorie")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Destinația trebuie să aibă 3 caractere (IATA, ex: LHR)")]
        public required string Destination { get; set; } // IATA: ex LHR

        [Required(ErrorMessage = "Ora programată este obligatorie")]
        public DateTime ScheduledTime { get; set; }

        [Required(ErrorMessage = "Statusul este obligatoriu")]
        public required string Status { get; set; } // Scheduled / Boarding / Delayed / Departed

        [Range(0, 1440, ErrorMessage = "Întârzierea trebuie să fie între 0 și 1440 minute")]
        public int? DelayMinutes { get; set; }

        [Required(ErrorMessage = "Compania aeriană este obligatorie")]
        public int AirlineId { get; set; }
        public Airline? Airline { get; set; }

        [Required(ErrorMessage = "Aeronava este obligatorie")]
        public int AircraftId { get; set; }
        public Aircraft? Aircraft { get; set; }

        [Required(ErrorMessage = "Poarta este obligatorie")]
        public int GateId { get; set; }
        public Gate? Gate { get; set; }
    }
}
