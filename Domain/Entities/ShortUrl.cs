

namespace Domain.Entities
{
    public class ShortUrl
    {
        public Guid Id { get; private set; }
        public string OriginalUrl { get; private set; } = string.Empty;
        public string ShortCode { get; private set; } = string.Empty;
        public DateTime Expired { get; private set; } 
        public bool IsDisable { get; private set; }
        private ShortUrl() { }

        public ShortUrl( string originalUrl, string shortCode, DateTime expired, bool isDisable)
        {
            Id = Guid.NewGuid();
            OriginalUrl = originalUrl;
            ShortCode = shortCode;
            Expired = expired;
            IsDisable = isDisable;
        }
    }
}
