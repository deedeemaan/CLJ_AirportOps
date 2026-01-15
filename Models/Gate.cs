using System.ComponentModel.DataAnnotations;

namespace CLJ_AirportOps.Models
{
    public class Gate
    {
        public int GateId { get; set; }

        [Required(ErrorMessage = "Codul porții este obligatoriu")]
        [StringLength(5, ErrorMessage = "Codul porții poate avea maxim 5 caractere (ex: A12)")]
        public required string Code { get; set; }   // ex: A12

        public bool IsInternational { get; set; }

        [Required(ErrorMessage = "Terminalul este obligatoriu")]
        public int TerminalId { get; set; }

        public Terminal? Terminal { get; set; }

        public ICollection<Flight>? Flights { get; set; }
    }
}
