using System.ComponentModel.DataAnnotations;

namespace HealthApi.Models
{
    public class DiabetesDto
    {
        [Range(0, int.MaxValue)]
        public int Pregnancies { get; set; }

        [Range(1, double.MaxValue)]
        public double Glucose { get; set; }

        [Range(0, double.MaxValue)]
        public double BloodPressure { get; set; }

        [Range(0, double.MaxValue)]
        public double SkinThickness { get; set; }

        [Range(0, double.MaxValue)]
        public double Insulin { get; set; }

        [Range(0.1, double.MaxValue)]
        public double BMI { get; set; }

        [Range(0.0, double.MaxValue)]
        public double DiabetesPedigreeFunction { get; set; }

        [Range(1, 130)]
        public int Age { get; set; }
    }
}
