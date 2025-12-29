using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Requests
{
    public class CreateShortUrlRequest
    {
        public string OriginalUrl { get; set; } = string.Empty;
        public DateTime Expired { get; set; }
        public bool IsDisable { get; set; }
    }
}
