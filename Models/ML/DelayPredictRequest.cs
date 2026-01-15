namespace CLJ_AirportOps.Models.ML
{
    public class DelayPredictRequest
    {
        public int AirlineId { get; set; }
        public int AircraftId { get; set; }
        public int GateId { get; set; }
        public string Destination { get; set; } = string.Empty;
        public DateTime ScheduledTime { get; set; }
    }
}
