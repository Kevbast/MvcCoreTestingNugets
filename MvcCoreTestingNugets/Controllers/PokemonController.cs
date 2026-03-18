using JugadoresNugetKBS.Repostories;
using Microsoft.AspNetCore.Mvc;
using PokemonNugetKBS.Models;
using PokemonNugetKBS.Repositories;

namespace MvcCoreTestingNugets.Controllers
{
    public class PokemonController : Controller
    {

        private RepositoryPokemon repo;
        public PokemonController(RepositoryPokemon repo)
        {
            this.repo = repo;
        }
        

        public IActionResult Index()
        {
            List<Carta> pokemons= this.repo.GetPokemons(); 
            return View(pokemons);
        }

        [HttpPost]
        public IActionResult Index(string? rarity, string? puntos)
        {
            List<Carta> pokemons;
            bool hasRarity = !string.IsNullOrWhiteSpace(rarity);
            bool hasPuntos = !string.IsNullOrWhiteSpace(puntos);

            if (hasRarity && hasPuntos)
            {
                pokemons = this.repo.GetPokemons()
                    .Where(x => x.Rarity == rarity && x.Puntos == puntos)
                    .ToList();
            }
            else if (hasRarity)
            {
                pokemons = this.repo.FindPokemonsRarity(rarity!);
            }
            else if (hasPuntos)
            {
                pokemons = this.repo.FindPokemonsByPoints(puntos!);
            }
            else
            {
                pokemons = this.repo.GetPokemons();
            }

            return View(pokemons);
        }


    }
}
