using Microsoft.EntityFrameworkCore;
using ZapasPracticaMvc.Models;

namespace ZapasPracticaMvc.Data
{
    public class ZapatillasContext : DbContext
    {
        public ZapatillasContext(DbContextOptions<ZapatillasContext> opt) : base(opt)
        {
        }

        public DbSet<Zapatilla> Zapatilla { get; set; }
        public DbSet<ImagenZapatilla> ImagenesZapatillas { get; set; }
    }
}
