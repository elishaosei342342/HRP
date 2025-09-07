namespace HealthApi.Services
{
    public interface IRateLimiter
    {
        bool Allowed(string key);
    }
}
