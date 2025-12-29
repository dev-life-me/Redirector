using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ShortUrlRepository : IShortUrlRepository
    {
        private readonly AppDbContext _context;

        public ShortUrlRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateShortUrl(ShortUrl shortUrl)
        {
            await _context.ShortUrls.AddAsync(shortUrl);
            _context.SaveChanges();
        }

        public Task<IEnumerable<ShortUrl>> GetAlUrl()
        {
            throw new NotImplementedException();
        }

        public async Task<ShortUrl?> GetUrl(string shortCode)
        {
            return await _context.ShortUrls.FirstOrDefaultAsync(x => x.ShortCode == shortCode && !x.IsDisable);
        }
    }
}
