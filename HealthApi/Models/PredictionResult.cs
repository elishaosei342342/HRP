using System;

namespace HealthApi.Models
{
    public class PredictionResult
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Model { get; set; } = "";
        public object Input { get; set; }
        public int Label { get; set; }
        public double Probability { get; set; }
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
        public string? ClientId { get; set; }
    }
}
