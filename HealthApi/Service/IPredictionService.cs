using HealthApi.Models;
using System.Threading.Tasks;

namespace HealthApi.Services
{
    public interface IPredictionService
    {
        Task<PredictionResult> PredictDiabetesAsync(DiabetesDto dto, string clientId = null);
        Task<PredictionResult> PredictStrokeAsync(StrokeDto dto, string clientId = null);
    }
}
