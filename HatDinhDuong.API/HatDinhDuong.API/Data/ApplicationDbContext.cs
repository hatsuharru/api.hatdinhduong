using Microsoft.EntityFrameworkCore;
using System;

namespace HatDinhDuong.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }
        public DbSet<HatDinhDuong.API.Models.categories> categories { get; set; }
        public DbSet<HatDinhDuong.API.Models.products> products { get; set; }
    }
}
