using biblioteca.Models;

namespace biblioteca.Services
{
    public class LibroService
    {
        private readonly List<Libro> _libros;
        private readonly List<Autor> _autores;
        private readonly List<Categoria> _categorias;

        public LibroService()
        {
            // Datos mock para Autores
            _autores = new List<Autor>
            {
                new Autor { Id = 1, Nombre = "Gabriel", Apellido = "García Márquez", Nacionalidad = "Colombiana", FechaNacimiento = new DateTime(1927, 3, 6) },
                new Autor { Id = 2, Nombre = "Jorge Luis", Apellido = "Borges", Nacionalidad = "Argentina", FechaNacimiento = new DateTime(1899, 8, 24) },
                new Autor { Id = 3, Nombre = "Isabel", Apellido = "Allende", Nacionalidad = "Chilena", FechaNacimiento = new DateTime(1942, 8, 2) },
                new Autor { Id = 4, Nombre = "Mario", Apellido = "Vargas Llosa", Nacionalidad = "Peruana", FechaNacimiento = new DateTime(1936, 3, 28) }
            };

            // Datos mock para Categorías
            _categorias = new List<Categoria>
            {
                new Categoria { Id = 1, Nombre = "Ficción", Descripcion = "Novelas y cuentos de ficción" },
                new Categoria { Id = 2, Nombre = "Realismo Mágico", Descripcion = "Literatura de realismo mágico" },
                new Categoria { Id = 3, Nombre = "Poesía", Descripcion = "Obras poéticas" },
                new Categoria { Id = 4, Nombre = "Ensayo", Descripcion = "Ensayos y análisis literarios" }
            };

            // Datos mock para Libros
            _libros = new List<Libro>
            {
                new Libro 
                { 
                    Id = 1, 
                    Titulo = "Cien años de soledad", 
                    ISBN = "978-84-376-0494-7",
                    AnioPublicacion = 1967,
                    Editorial = "Editorial Sudamericana",
                    CantidadEjemplares = 5,
                    EjemplaresDisponibles = 2,
                    Descripcion = "La obra maestra del realismo mágico",
                    AutorId = 1,
                    Autor = _autores[0],
                    CategoriaId = 2,
                    Categoria = _categorias[1]
                },
                new Libro 
                { 
                    Id = 2, 
                    Titulo = "El Aleph", 
                    ISBN = "978-84-206-3315-8",
                    AnioPublicacion = 1949,
                    Editorial = "Editorial Losada",
                    CantidadEjemplares = 3,
                    EjemplaresDisponibles = 1,
                    Descripcion = "Colección de cuentos fantásticos",
                    AutorId = 2,
                    Autor = _autores[1],
                    CategoriaId = 1,
                    Categoria = _categorias[0]
                },
                new Libro 
                { 
                    Id = 3, 
                    Titulo = "La casa de los espíritus", 
                    ISBN = "978-84-204-4262-3",
                    AnioPublicacion = 1982,
                    Editorial = "Plaza & Janés",
                    CantidadEjemplares = 4,
                    EjemplaresDisponibles = 3,
                    Descripcion = "Novela familiar con elementos mágicos",
                    AutorId = 3,
                    Autor = _autores[2],
                    CategoriaId = 2,
                    Categoria = _categorias[1]
                },
                new Libro 
                { 
                    Id = 4, 
                    Titulo = "La ciudad y los perros", 
                    ISBN = "978-84-204-0400-3",
                    AnioPublicacion = 1963,
                    Editorial = "Editorial Seix Barral",
                    CantidadEjemplares = 6,
                    EjemplaresDisponibles = 4,
                    Descripcion = "Novela sobre la vida en un colegio militar",
                    AutorId = 4,
                    Autor = _autores[3],
                    CategoriaId = 1,
                    Categoria = _categorias[0]
                },
                new Libro 
                { 
                    Id = 5, 
                    Titulo = "Ficciones", 
                    ISBN = "978-84-206-3316-5",
                    AnioPublicacion = 1944,
                    Editorial = "Editorial Sur",
                    CantidadEjemplares = 3,
                    EjemplaresDisponibles = 0,
                    Descripcion = "Obra fundamental de la literatura universal",
                    AutorId = 2,
                    Autor = _autores[1],
                    CategoriaId = 1,
                    Categoria = _categorias[0]
                }
            };
        }

        public Task<List<Libro>> GetAllAsync()
        {
            return Task.FromResult(_libros);
        }

        public Task<Libro?> GetByIdAsync(int id)
        {
            return Task.FromResult(_libros.FirstOrDefault(l => l.Id == id));
        }

        public Task<Libro> CreateAsync(Libro libro)
        {
            libro.Id = _libros.Max(l => l.Id) + 1;
            _libros.Add(libro);
            return Task.FromResult(libro);
        }

        public Task<Libro> UpdateAsync(Libro libro)
        {
            var index = _libros.FindIndex(l => l.Id == libro.Id);
            if (index >= 0)
            {
                _libros[index] = libro;
            }
            return Task.FromResult(libro);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == id);
            if (libro != null)
            {
                _libros.Remove(libro);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<int> GetTotalAsync()
        {
            return Task.FromResult(_libros.Count);
        }

        public Task<int> GetDisponiblesAsync()
        {
            return Task.FromResult(_libros.Sum(l => l.EjemplaresDisponibles));
        }
    }
}

