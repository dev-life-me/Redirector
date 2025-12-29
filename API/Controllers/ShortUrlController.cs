using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;
using Application.Dtos.Requests;
using Application.Dtos.Responses;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShortUrlController : ControllerBase
    {
        private readonly IShortUrlService _shortUrlService;

        public ShortUrlController(IShortUrlService shortUrlService)
        {
            _shortUrlService = shortUrlService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateShortUrlAsync(CreateShortUrlRequest request)
        {
            CreateShortUrlResponse reponse = await _shortUrlService.CreateShortUrl(request);
            return Ok(reponse);
        }

        [HttpGet("/{shortCode}")]
        public async Task<IActionResult> RedirectUrl(string shortCode)
        {
            string originalUrl = await _shortUrlService.GetOriginalUrl(shortCode);
            return Redirect(originalUrl);
        }
    }
}
