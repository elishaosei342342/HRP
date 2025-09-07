using HealthApi.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Threading.Tasks;
using HealthApi.Settings;
using System;

namespace HealthApi.Services
{
    public class ModelClient : IModelClient
    {
        private readonly HttpClient _http;
        private readonly ModelServiceSettings _settings;

        public ModelClient(HttpClient http, IOptions<ModelServiceSettings> options)
        {
            _http = http;
            _settings = options.Value;
            if (!string.IsNullOrEmpty(_settings.BaseUrl))
            {
                _http.BaseAddress = new Uri(_settings.BaseUrl);
            }
        }

        public async Task<(int label, double probability)> PredictDiabetesAsync(DiabetesDto dto)
        {
            // Convert DTO → features array (must match Python model’s training order)
            var features = new object[]
            {
                dto.Pregnancies,
                dto.Glucose,
                dto.BloodPressure,
                dto.SkinThickness,
                dto.Insulin,
                dto.BMI,
                dto.DiabetesPedigreeFunction,
                dto.Age
            };

            var payload = new { features };

            var resp = await _http.PostAsJsonAsync("/predict/diabetes", payload);
            resp.EnsureSuccessStatusCode();

            var obj = await resp.Content.ReadFromJsonAsync<PredictionResponse>();

            // Flask returns { disease, prediction, status }
            return (obj.Prediction, obj.Prediction == 1 ? 1.0 : 0.0);
        }

        public async Task<(int label, double probability)> PredictStrokeAsync(StrokeDto dto)
        {
            var features = new object[]
            {
                dto.id ?? 0,
                dto.gender == "Male" ? 1 : 0,  // Example encoding — must match training
                dto.age,
                dto.hypertension,
                dto.heart_disease,
                dto.ever_married == "Yes" ? 1 : 0,
                dto.work_type == "Private" ? 1 : 0,  // Example encoding
                dto.Residence_type == "Urban" ? 1 : 0,
                dto.avg_glucose_level,
                dto.bmi
            };

            var payload = new { features };

            var resp = await _http.PostAsJsonAsync("/predict/stroke", payload);
            resp.EnsureSuccessStatusCode();

            var obj = await resp.Content.ReadFromJsonAsync<PredictionResponse>();

            return (obj.Prediction, obj.Prediction == 1 ? 1.0 : 0.0);
        }

        private class PredictionResponse
        {
            public string Disease { get; set; }
            public int Prediction { get; set; }
            public string Status { get; set; }
        }
    }
}
