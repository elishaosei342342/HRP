using HealthApi.Data;
using HealthApi.Models;
using System.Threading.Tasks;

namespace HealthApi.Services
{
    public class PredictionService : IPredictionService
    {
        private readonly IModelClient _modelClient;
        private readonly IJsonRepository _repo;

        public PredictionService(IModelClient modelClient, IJsonRepository repo)
        {
            _modelClient = modelClient;
            _repo = repo;
        }

        public async Task<PredictionResult> PredictDiabetesAsync(DiabetesDto dto, string clientId = null)
        {
            var (label, probability) = await _modelClient.PredictDiabetesAsync(dto);
            var result = new PredictionResult
            {
                Model = "diabetes",
                Input = dto,
                Label = label,
                Probability = probability,
                ClientId = clientId
            };
            await _repo.SaveAsync(result);
            return result;
        }

        public async Task<PredictionResult> PredictStrokeAsync(StrokeDto dto, string clientId = null)
        {
            var (label, probability) = await _modelClient.PredictStrokeAsync(dto);
            var result = new PredictionResult
            {
                Model = "stroke",
                Input = dto,
                Label = label,
                Probability = probability,
                ClientId = clientId
            };
            await _repo.SaveAsync(result);
            return result;
        }
    }
}
