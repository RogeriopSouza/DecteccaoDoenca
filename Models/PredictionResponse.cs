namespace ML_2025.Models
{
    public class PredictionResponse
    {
        public string PredictedDisease { get; set; } = string.Empty;
        public float[] Scores { get; set; } = Array.Empty<float>();
        public string SuggestedSpecialist { get; set; } = string.Empty;
    }
}