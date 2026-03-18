using Microsoft.AspNetCore.Mvc;
using JugadoresNugetKBS.Repostories;
using JugadoresNugetKBS.Models;
namespace MvcCoreTestingNugets.Controllers
{
    public class JugadoresController : Controller
    {
        private RepositoryJugadores repo;
        public JugadoresController(RepositoryJugadores repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            List<Jugador> players = this.repo.GetJugadores();
            return View(players);
        }

    }
}
