using Microsoft.EntityFrameworkCore;
using PersonelProje.Models;

namespace PersonelProje.Models
{
    // DbContext'in C'si mutlaka BÜYÜK olmalı
    public class VeriTabaniContext : DbContext
    {
        // DbSet'in S'si BÜYÜK olmalı
        public DbSet<Personel> Personeller { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=personel.db");
        }
    }
}