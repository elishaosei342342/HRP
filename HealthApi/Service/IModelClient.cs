using HealthApi.Models;
using System.Threading.Tasks;

namespace HealthApi.Services
{
    public interface IModelClient
    {
        Task<(int label, double probability)> PredictDiabetesAsync(DiabetesDto dto);
        Task<(int label, double probability)> PredictStrokeAsync(StrokeDto dto);
    }
}
