using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ZapasPracticaMvc.Data;
using ZapasPracticaMvc.Models;

namespace ZapasPracticaMvc.Repositories
{
    public class RepositoryZapatillas
    {
        private ZapatillasContext context;
        public RepositoryZapatillas(ZapatillasContext context)
        {
            this.context = context;
        }

        public async Task<ImagenZapatilla> GetImagenZapatillaAsync(int idZapatilla, int posicion)
        {
            string sql = "SP_IMAGENES_ZAPATILLAS @idproducto, @posicion";
            SqlParameter pamZapa = new SqlParameter("idproducto", idZapatilla);
            SqlParameter pamPos = new SqlParameter("posicion", posicion);
            var consulta = this.context.ImagenesZapatillas.FromSqlRaw(sql, pamPos, pamZapa);
            List<ImagenZapatilla> imagenZapatillas = await consulta.ToListAsync();
            ImagenZapatilla imagenZapatilla = imagenZapatillas.FirstOrDefault();
            return imagenZapatilla;
        }

        public async Task<int>
          GetImagenesZapatillaCountAsync(int idProducto)
        {
            return await this.context.ImagenesZapatillas.Where(x => x.IdProducto == idProducto).CountAsync();
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatilla.ToListAsync();
        }

        public async Task<Zapatilla> GetZapatillaAsync(int idZapatilla)
        {
            return await this.context.Zapatilla.FindAsync(idZapatilla);
        }
    }
}
