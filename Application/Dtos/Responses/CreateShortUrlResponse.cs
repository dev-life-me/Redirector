using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Responses
{
    public class CreateShortUrlResponse
    {
        public string ShortUrl { get; set; } = string.Empty;

        public CreateShortUrlResponse(string shortUrl)
        {
            ShortUrl = shortUrl;
        }
    }
}
