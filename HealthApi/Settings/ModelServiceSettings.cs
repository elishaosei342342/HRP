namespace HealthApi.Settings
{
    /// <summary>
    /// Strongly-typed binding for the "ModelService" section in appsettings.json
    /// </summary>
    public class ModelServiceSettings
    {
        /// <summary>
        /// Base URL of the Python model service (FastAPI backend).
        /// </summary>
        public string BaseUrl { get; set; } = "http://localhost:5001";
    }
}
