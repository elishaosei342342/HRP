using HealthApi.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;
using System.Text.Json;

namespace HealthApi.Data
{
    public class JsonRepository : IJsonRepository
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _sema = new SemaphoreSlim(1, 1);

        public JsonRepository(IConfiguration cfg)
        {
            _filePath = cfg["App:PredictionStorageFile"] ?? "predictions.json";
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        public async Task SaveAsync(PredictionResult item)
        {
            await _sema.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                var list = JsonSerializer.Deserialize<List<PredictionResult>>(json) ?? new List<PredictionResult>();
                list.Add(item);
                var outJson = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_filePath, outJson);
            }
            finally
            {
                _sema.Release();
            }
        }

        public async Task<IEnumerable<PredictionResult>> QueryAllAsync()
        {
            await _sema.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                var list = JsonSerializer.Deserialize<List<PredictionResult>>(json) ?? new List<PredictionResult>();
                return list;
            }
            finally
            {
                _sema.Release();
            }
        }
    }
}
