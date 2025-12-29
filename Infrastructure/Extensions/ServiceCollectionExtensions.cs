
using Domain.Interfaces;
using Infrastructure.Caches;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Threading.Tasks;

namespace Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static  IServiceCollection AddRedis(this IServiceCollection services, string redisConnection) 
        {
            var redis = ConnectionMultiplexer.Connect(redisConnection);
            services.AddSingleton<IConnectionMultiplexer>(redis);
            services.AddScoped<ICacheService, RedisCacheService>();
            return services;
        }
    }
}
