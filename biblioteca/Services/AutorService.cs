using biblioteca.Models;

namespace biblioteca.Services
{
    public class AutorService
    {
        private readonly List<Autor> _autores;

        public AutorService()
        {
            _autores = new List<Autor>
            {
                new Autor { Id = 1, Nombre = "Gabriel", Apellido = "García Márquez", Nacionalidad = "Colombiana", FechaNacimiento = new DateTime(1927, 3, 6), Biografia = "Escritor colombiano, premio Nobel de Literatura en 1982." },
                new Autor { Id = 2, Nombre = "Jorge Luis", Apellido = "Borges", Nacionalidad = "Argentina", FechaNacimiento = new DateTime(1899, 8, 24), Biografia = "Escritor argentino, considerado uno de los autores más destacados del siglo XX." },
                new Autor { Id = 3, Nombre = "Isabel", Apellido = "Allende", Nacionalidad = "Chilena", FechaNacimiento = new DateTime(1942, 8, 2), Biografia = "Escritora chilena, una de las novelistas más leídas del mundo." },
                new Autor { Id = 4, Nombre = "Mario", Apellido = "Vargas Llosa", Nacionalidad = "Peruana", FechaNacimiento = new DateTime(1936, 3, 28), Biografia = "Escritor peruano, premio Nobel de Literatura en 2010." },
                new Autor { Id = 5, Nombre = "Julio", Apellido = "Cortázar", Nacionalidad = "Argentina", FechaNacimiento = new DateTime(1914, 8, 26), Biografia = "Escritor argentino, maestro del relato corto y la novela." }
            };
        }

        public Task<List<Autor>> GetAllAsync()
        {
            return Task.FromResult(_autores);
        }

        public Task<Autor?> GetByIdAsync(int id)
        {
            return Task.FromResult(_autores.FirstOrDefault(a => a.Id == id));
        }

        public Task<Autor> CreateAsync(Autor autor)
        {
            autor.Id = _autores.Max(a => a.Id) + 1;
            _autores.Add(autor);
            return Task.FromResult(autor);
        }

        public Task<Autor> UpdateAsync(Autor autor)
        {
            var index = _autores.FindIndex(a => a.Id == autor.Id);
            if (index >= 0)
            {
                _autores[index] = autor;
            }
            return Task.FromResult(autor);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var autor = _autores.FirstOrDefault(a => a.Id == id);
            if (autor != null)
            {
                _autores.Remove(autor);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<int> GetTotalAsync()
        {
            return Task.FromResult(_autores.Count);
        }
    }
}

