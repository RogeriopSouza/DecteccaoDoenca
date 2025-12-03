using Microsoft.ML.Data;

namespace ML_2025.Models
{
    public class SymptomData
    {
        [LoadColumn(0)]
        public string Disease { get; set; } = string.Empty;

        [LoadColumn(1)]
        public string Text { get; set; } = string.Empty;
    }
}