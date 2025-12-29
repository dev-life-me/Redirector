using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Configurations
{
    public class ShortUrlConfig : IEntityTypeConfiguration<ShortUrl>
    {
        public void Configure(EntityTypeBuilder<ShortUrl> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.OriginalUrl).IsRequired();
            builder.Property(x => x.ShortCode);
            builder.HasIndex(x => x.ShortCode).IsUnique();

        }
    }
}
