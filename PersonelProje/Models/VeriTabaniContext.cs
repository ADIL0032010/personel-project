using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace PersonelProje.Models
{
    public class VeriTabaniContext : DbContext
    {
        public DbSet<Personel> Personeller { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var secim = config["VeritabanıAyari:SecilenVeritabanı"];

            if (secim == "MSSQL")
            {
                optionsBuilder.UseSqlServer(config["VeritabanıAyari:MSSQL_Connection"]);
            }
            else
            {
                optionsBuilder.UseSqlite(config["VeritabanıAyari:SQLite_Connection"]);
            }
        }
    }
}