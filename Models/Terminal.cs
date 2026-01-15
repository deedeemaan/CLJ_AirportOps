using System.ComponentModel.DataAnnotations;

namespace CLJ_AirportOps.Models
{
    public class Terminal
    {
        public int TerminalId { get; set; }

        [Required(ErrorMessage = "Numele terminalului este obligatoriu")]
        public required string Name { get; set; }   // ex: T1, T2

        [Required(ErrorMessage = "Codul aeroportului este obligatoriu")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Codul aeroportului trebuie să aibă 3 caractere")]
        public required string AirportCode { get; set; } = "CLJ";

        public ICollection<Gate>? Gates { get; set; }
    }
}
