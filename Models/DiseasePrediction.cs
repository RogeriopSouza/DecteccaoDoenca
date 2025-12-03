using Microsoft.ML.Data;

namespace ML_2025.Models
{
    public class DiseasePrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedDisease { get; set; } = string.Empty;

        public float[] Score { get; set; }
    }
}
