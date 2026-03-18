using JugadoresNugetKBS.Models;
using MvcCoreTestingNugets.Models;
using System.Xml.Linq;

namespace MvcCoreTestingNugets.Repositories
{
    public class RepositoryPokemonPrueba
    {
        private XDocument document;

        public RepositoryPokemonPrueba()
        {
            //PARA LEER UN RECURSO INCRUSTADO(EN ESTE CASO XML)
            //NECESITAMOS EL NAMESPACE DEL PROYECTO Y SI ESTUVIERA EN UNA CARPETA TAMBIÉN EL NOMBRE DE LA CARPETA 
            string resourceName = "MvcCoreTestingNugets.pokemon.xml";
            //LOS DATOS SE RECUPERAN MEDIANTE STREAM
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            //EL FICHERO XML SE ALMACENA EN DOCUMENT MEDIANTE LOAD
            this.document = XDocument.Load(stream);
        }

        public List<Carta2> GetPokemons()
        {
            var consulta = from datos in this.document.Descendants("card")//lo que devuelve son nodos
                           select datos;

            List<Carta2> pokemons = new List<Carta2>();
            foreach (var tag in consulta)//cada etiqueta
            {
                Carta2 c = new Carta2();
                c.Name = tag.Element("name").Value;
                c.Puntos = tag.Element("prop")?.Element("pt").Value;
                c.Rarity = (string)tag.Elements("set")
                            .FirstOrDefault(x => x.Attribute("rarity") != null)
                            ?.Attribute("rarity");
                c.PicURL = (string)tag.Elements("set")
                            .FirstOrDefault(x => x.Attribute("picURL") != null)
                            ?.Attribute("picURL");
                pokemons.Add(c);

            }
            return pokemons;
        }

        public List<Carta2> FindPokemonsRarity(string rarity)
        {
            var consulta = from datos in this.document.Descendants("card")//lo que devuelve son nodos
                           where datos.Element("set").Attribute("rarity").Value == rarity
                           select datos;

            List<Carta2> pokemons = new List<Carta2>();
            foreach (var tag in consulta)//cada etiqueta
            {
                Carta2 c = new Carta2();
                c.Name = tag.Element("name").Value;
                c.Puntos = tag.Element("prop")?.Element("pt").Value;
                c.Rarity = (string)tag.Elements("set")
                            .FirstOrDefault(x => x.Attribute("rarity") != null)
                            ?.Attribute("rarity");
                c.PicURL = (string)tag.Elements("set")
                            .FirstOrDefault(x => x.Attribute("picURL") != null)
                            ?.Attribute("picURL");
                pokemons.Add(c);
            }
            return pokemons;
        }

        public List<Carta2> FindPokemonsByPoints(string puntos)
        {
            var consulta = from datos in this.document.Descendants("card")//lo que devuelve son nodos
                           where datos.Element("prop").Element("pt").Value == puntos
                           select datos;

            List<Carta2> pokemons = new List<Carta2>();
            foreach (var tag in consulta)//cada etiqueta
            {
                Carta2 c = new Carta2();
                c.Name = tag.Element("name").Value;
                c.Puntos = tag.Element("prop")?.Element("pt").Value;
                c.Rarity = (string)tag.Elements("set")
                            .FirstOrDefault(x => x.Attribute("rarity") != null)
                            ?.Attribute("rarity");
                c.PicURL = (string)tag.Elements("set")
                            .FirstOrDefault(x => x.Attribute("picURL") != null)
                            ?.Attribute("picURL");
                pokemons.Add(c);
            }
            return pokemons;
        }


    }
}
