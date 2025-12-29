using Domain.Entities;
using Domain.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace Infrastructure.Caches
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDatabase _database;
        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var value = await _database.StringGetAsync(key);
            if (value.IsNullOrEmpty) return default;

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var myObject = JsonSerializer.Deserialize<T>(value.ToString(), options);

            return myObject;
        }
        public async Task RemoveAsync(string key)
        {
            await _database.KeyDeleteAsync(key);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan ttl )
        {
            var json = JsonSerializer.Serialize(value);
            await _database.StringSetAsync(key, json, (Expiration) ttl);
        }
    }
}
