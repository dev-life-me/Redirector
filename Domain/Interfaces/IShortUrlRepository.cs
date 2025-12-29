using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IShortUrlRepository

    {
        Task CreateShortUrl(ShortUrl shortUrl);
        Task<ShortUrl?> GetUrl(string shortCode);

        Task<IEnumerable<ShortUrl>> GetAlUrl();
    }
}
