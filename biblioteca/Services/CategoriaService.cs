using biblioteca.Models;

namespace biblioteca.Services
{
    public class CategoriaService
    {
        private readonly List<Categoria> _categorias;

        public CategoriaService()
        {
            _categorias = new List<Categoria>
            {
                new Categoria { Id = 1, Nombre = "Ficción", Descripcion = "Novelas y cuentos de ficción" },
                new Categoria { Id = 2, Nombre = "Realismo Mágico", Descripcion = "Literatura de realismo mágico latinoamericano" },
                new Categoria { Id = 3, Nombre = "Poesía", Descripcion = "Obras poéticas y antologías" },
                new Categoria { Id = 4, Nombre = "Ensayo", Descripcion = "Ensayos y análisis literarios y filosóficos" },
                new Categoria { Id = 5, Nombre = "Historia", Descripcion = "Libros de historia y biografías" },
                new Categoria { Id = 6, Nombre = "Ciencia", Descripcion = "Libros científicos y divulgación" }
            };
        }

        public Task<List<Categoria>> GetAllAsync()
        {
            return Task.FromResult(_categorias);
        }

        public Task<Categoria?> GetByIdAsync(int id)
        {
            return Task.FromResult(_categorias.FirstOrDefault(c => c.Id == id));
        }

        public Task<Categoria> CreateAsync(Categoria categoria)
        {
            categoria.Id = _categorias.Max(c => c.Id) + 1;
            _categorias.Add(categoria);
            return Task.FromResult(categoria);
        }

        public Task<Categoria> UpdateAsync(Categoria categoria)
        {
            var index = _categorias.FindIndex(c => c.Id == categoria.Id);
            if (index >= 0)
            {
                _categorias[index] = categoria;
            }
            return Task.FromResult(categoria);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var categoria = _categorias.FirstOrDefault(c => c.Id == id);
            if (categoria != null)
            {
                _categorias.Remove(categoria);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<int> GetTotalAsync()
        {
            return Task.FromResult(_categorias.Count);
        }
    }
}

