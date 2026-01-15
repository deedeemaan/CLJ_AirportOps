using Microsoft.AspNetCore.Mvc.Rendering;
using CLJ_AirportOps.Models;

namespace CLJ_AirportOps.Models.ViewModels
{
    public class FlightsIndexVM
    {
        public IEnumerable<Flight> Flights { get; set; } = new List<Flight>();

        // filtre
        public int? AirlineId { get; set; }
        public string? Status { get; set; }
        public bool OnlyDelayed { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        // sort
        public string? SortOrder { get; set; }

        // dropdown data
        public SelectList? Airlines { get; set; }
        public SelectList? Statuses { get; set; }
    }
}
