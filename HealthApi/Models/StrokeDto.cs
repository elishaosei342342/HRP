using System.ComponentModel.DataAnnotations;

namespace HealthApi.Models
{
    public class StrokeDto
    {
        public int? id { get; set; }

        [Required]
        public string gender { get; set; }

        [Range(0.1, 130)]
        public double age { get; set; }

        [Range(0,1)]
        public int hypertension { get; set; }

        [Range(0,1)]
        public int heart_disease { get; set; }

        [Required]
        public string ever_married { get; set; }

        [Required]
        public string work_type { get; set; }

        [Required]
        public string Residence_type { get; set; }

        [Range(0.1, double.MaxValue)]
        public double avg_glucose_level { get; set; }

        [Range(0.1, double.MaxValue)]
        public double bmi { get; set; }
    }
}
