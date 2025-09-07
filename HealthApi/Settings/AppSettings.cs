namespace HealthApi.Settings
{
    /// <summary>
    /// Strongly-typed binding for the "App" section in appsettings.json
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// Secret key used for signing JWT tokens.
        /// </summary>
        public string JwtSecret { get; set; } = string.Empty;

        /// <summary>
        /// Path to the file where predictions are stored.
        /// </summary>
        public string PredictionStorageFile { get; set; } = string.Empty;
    }
}
