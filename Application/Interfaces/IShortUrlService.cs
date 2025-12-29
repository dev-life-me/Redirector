using Application.Dtos.Requests;
using Application.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IShortUrlService
    {
        Task<CreateShortUrlResponse> CreateShortUrl(CreateShortUrlRequest request);
        Task<string> GetOriginalUrl(string shortCode);
    }
}
