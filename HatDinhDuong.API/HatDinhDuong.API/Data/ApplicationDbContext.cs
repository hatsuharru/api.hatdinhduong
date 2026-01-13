using HatDinhDuong.API.Models;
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
        public DbSet<HatDinhDuong.API.Models.catepro> catepro { get; set; }
        public DbSet<Bill> bills => Set<Bill>();
        public DbSet<BillDetails> billDetails => Set<BillDetails>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bill>(entity =>
            {
                entity.Property(e => e.CreatedBy).HasMaxLength(255);
                entity.Property(e => e.UpdatedBy).HasMaxLength(255);
                entity.Property(e => e.Address).HasMaxLength(255);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.FullName).HasMaxLength(255);
                entity.Property(e => e.PaymentType).HasMaxLength(255);
                entity.Property(e => e.PhoneNumber).HasMaxLength(255);
                entity.Property(e => e.Status).HasMaxLength(255);

                entity.Property(e => e.CreatedAt).HasColumnType("datetime(6)");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime(6)");
                entity.Property(e => e.IsDeleted).HasColumnType("bit(1)");
            });
            modelBuilder.Entity<BillDetails>(entity =>
            {
                entity.Property(e => e.Path).HasMaxLength(255);
                entity.Property(e => e.CreatedBy).HasMaxLength(255);
                entity.Property(e => e.UpdatedBy).HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime(6)");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime(6)");
                entity.Property(e => e.IsDeleted).HasColumnType("bit(1)");
                entity.HasOne(e => e.Bill)
                      .WithMany()
                      .HasForeignKey(e => e.BillId);

                entity.HasOne(e => e.Product)
                      .WithMany()
                      .HasForeignKey(e => e.ProductsId);
            });

        }

    }
}
