using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TokoApp.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Produk> Produk { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseNpgsql("Host=localhost;Database=toko_db;Username=postgres;Password=190727");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produk>().ToTable("produk");
            modelBuilder.Entity<Produk>().Property(p => p.Id).HasColumnName("id");
            modelBuilder.Entity<Produk>().Property(p => p.Nama).HasColumnName("nama");
            modelBuilder.Entity<Produk>().Property(p => p.Harga).HasColumnName("harga");
            modelBuilder.Entity<Produk>().Property(p => p.Stok).HasColumnName("stok");
        }
    }
}
