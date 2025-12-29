

using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Configurations;
using Microsoft.Extensions.Options;

using Shared;


namespace Application.Services
{
    public class ShortUrlService : IShortUrlService
    {
        private readonly string _baseUrl;
        private readonly IShortUrlRepository _sortUrlRepository;
        private readonly ICacheService _cacheService;
        public ShortUrlService(IOptions<HostOption> options, IShortUrlRepository sortUrlRepository, ICacheService cacheService)
        {
            _baseUrl = options.Value.BaseUrl;
            _sortUrlRepository = sortUrlRepository;
            _cacheService = cacheService;
        }
        public async Task<CreateShortUrlResponse> CreateShortUrl(CreateShortUrlRequest request)
        {
            string code = Helper.RandomCode(10);
            string originalUrl = request.OriginalUrl;
            DateTime expired = request.Expired;
            bool isDisable = request.IsDisable;
            ShortUrl shortUrl = new ShortUrl(originalUrl, code, expired, isDisable);
            await _sortUrlRepository.CreateShortUrl(shortUrl);
            string sortUrl = $"{_baseUrl}/{code}";
            return new CreateShortUrlResponse(sortUrl);
         }

        public async Task<string> GetOriginalUrl(string shortCode)
        {
            var shortUrlCache = await _cacheService.GetAsync<ShortUrl>(shortCode);
            if (shortUrlCache == null)
            {
                ShortUrl? shortUrl = await _sortUrlRepository.GetUrl(shortCode);
                if(shortUrl == null ||  shortUrl.Expired < DateTime.UtcNow)
                {
                    throw new NotFoundException("Url Not found");
                }

                await _cacheService.SetAsync(shortCode, shortUrl, TimeSpan.FromMinutes(1));
                return shortUrl.OriginalUrl;

            }
         
            return shortUrlCache.OriginalUrl;
        }
    }
}
