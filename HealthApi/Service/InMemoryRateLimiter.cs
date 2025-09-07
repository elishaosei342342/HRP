using System.Collections.Concurrent;

namespace HealthApi.Services
{
    public class InMemoryRateLimiter : IRateLimiter
    {
        private class Entry
        {
            public DateTime WindowStart;
            public int Count;
        }

        private readonly ConcurrentDictionary<string, Entry> _store = new();
        private readonly int _limit = 60; // requests
        private readonly TimeSpan _window = TimeSpan.FromMinutes(1);

        public bool Allowed(string key)
        {
            var now = DateTime.UtcNow;
            var entry = _store.GetOrAdd(key, _ => new Entry { WindowStart = now, Count = 0 });
            lock (entry)
            {
                if (now - entry.WindowStart > _window)
                {
                    entry.WindowStart = now;
                    entry.Count = 1;
                    return true;
                }
                else
                {
                    if (entry.Count >= _limit) return false;
                    entry.Count++;
                    return true;
                }
            }
        }
    }
}
