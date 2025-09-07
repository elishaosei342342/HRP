using HealthApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthApi.Data
{
    public interface IJsonRepository
    {
        Task SaveAsync(PredictionResult item);
        Task<IEnumerable<PredictionResult>> QueryAllAsync();
    }
}
