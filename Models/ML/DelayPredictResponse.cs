namespace CLJ_AirportOps.Models.ML
{
    public class DelayPredictResponse
    {
        public float PredictedDelayMinutes { get; set; }
        public bool IsDelayed { get; set; }
        public string ModelInfo { get; set; } = string.Empty;
    }
}
