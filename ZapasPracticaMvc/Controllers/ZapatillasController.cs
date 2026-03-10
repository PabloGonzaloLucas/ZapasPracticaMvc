using Microsoft.AspNetCore.Mvc;
using ZapasPracticaMvc.Models;
using ZapasPracticaMvc.Repositories;

namespace ZapasPracticaMvc.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryZapatillas repo;
        public ZapatillasController(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapas = await this.repo.GetZapatillasAsync();
            return View(zapas);
        }
        public async Task<IActionResult> Details(int idZapatilla)
        {
            Zapatilla zapa = await this.repo.GetZapatillaAsync(idZapatilla);
            return View(zapa);
        }
        public async Task<IActionResult> DetailsEasy(int idZapatilla, int? posicion)
        {
            Zapatilla zapa = await this.repo.GetZapatillaAsync(idZapatilla);

            if (posicion == null)
            {
                posicion = 1;
            }
            ViewBag.Zapatilla = zapa;
            ImagenZapatilla imagen = await this.repo.GetImagenZapatillaAsync(zapa.IdProducto, posicion.Value);
            ViewBag.NumImagenes = await this.repo.GetImagenesZapatillaCountAsync(idZapatilla);
            ViewBag.SIGUIENTE = posicion + 1;
            ViewBag.ANTERIOR = posicion - 1;
            ViewBag.ULTIMO = ViewBag.NumImagenes;
            return View(imagen);
        }

        public async Task<IActionResult> _NavegacionImagenes(int idZapatilla)
        {
            int numImagenes = await this.repo.GetImagenesZapatillaCountAsync(idZapatilla);
            ZapasNumImagenes zapa = new ZapasNumImagenes();
            zapa.IdZapatilla = idZapatilla;
            zapa.NumImagenes = numImagenes;
            return PartialView("_NavegacionImagenes", zapa);
        }
        public async Task<IActionResult> _ImagenZapa(int posicion, int idZapatilla)
        {
            ImagenZapatilla imagen = await this.repo.GetImagenZapatillaAsync(idZapatilla, posicion);
            return PartialView("_ImagenZapa", imagen.Imagen);
        }

        //public IActionResult _CochesDetails(int idcoche)
        //{
        //    Coche car = this.repo.GetCoches().Find(x => x.IdCoche == idcoche);
        //    return PartialView("_CochesDetails", car);
        //}

    }
}
