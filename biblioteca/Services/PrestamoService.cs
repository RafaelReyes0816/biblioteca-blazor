using biblioteca.Models;

namespace biblioteca.Services
{
    public class PrestamoService
    {
        private readonly List<Prestamo> _prestamos;
        private readonly List<Libro> _libros;

        public PrestamoService()
        {
            // Libros mock básicos para préstamos
            _libros = new List<Libro>
            {
                new Libro { Id = 1, Titulo = "Cien años de soledad", ISBN = "978-84-376-0494-7" },
                new Libro { Id = 2, Titulo = "El Aleph", ISBN = "978-84-206-3315-8" },
                new Libro { Id = 3, Titulo = "La casa de los espíritus", ISBN = "978-84-204-4262-3" }
            };

            _prestamos = new List<Prestamo>
            {
                new Prestamo 
                { 
                    Id = 1, 
                    FechaPrestamo = DateTime.Now.AddDays(-10),
                    FechaVencimiento = DateTime.Now.AddDays(5),
                    NombreUsuario = "Juan Pérez",
                    UsuarioId = "user1",
                    Estado = "Activo",
                    LibroId = 1,
                    Libro = _libros[0]
                },
                new Prestamo 
                { 
                    Id = 2, 
                    FechaPrestamo = DateTime.Now.AddDays(-15),
                    FechaVencimiento = DateTime.Now.AddDays(-2),
                    FechaDevolucion = null,
                    NombreUsuario = "María González",
                    UsuarioId = "user2",
                    Estado = "Vencido",
                    LibroId = 2,
                    Libro = _libros[1]
                },
                new Prestamo 
                { 
                    Id = 3, 
                    FechaPrestamo = DateTime.Now.AddDays(-20),
                    FechaVencimiento = DateTime.Now.AddDays(-10),
                    FechaDevolucion = DateTime.Now.AddDays(-8),
                    NombreUsuario = "Carlos Rodríguez",
                    UsuarioId = "user3",
                    Estado = "Devuelto",
                    LibroId = 3,
                    Libro = _libros[2]
                },
                new Prestamo 
                { 
                    Id = 4, 
                    FechaPrestamo = DateTime.Now.AddDays(-3),
                    FechaVencimiento = DateTime.Now.AddDays(12),
                    NombreUsuario = "Ana Martínez",
                    UsuarioId = "user4",
                    Estado = "Activo",
                    LibroId = 1,
                    Libro = _libros[0]
                },
                new Prestamo 
                { 
                    Id = 5, 
                    FechaPrestamo = DateTime.Now.AddDays(-8),
                    FechaVencimiento = DateTime.Now.AddDays(7),
                    NombreUsuario = "Luis Fernández",
                    UsuarioId = "user5",
                    Estado = "Activo",
                    LibroId = 2,
                    Libro = _libros[1]
                }
            };
        }

        public Task<List<Prestamo>> GetAllAsync()
        {
            return Task.FromResult(_prestamos);
        }

        public Task<Prestamo?> GetByIdAsync(int id)
        {
            return Task.FromResult(_prestamos.FirstOrDefault(p => p.Id == id));
        }

        public Task<Prestamo> CreateAsync(Prestamo prestamo)
        {
            prestamo.Id = _prestamos.Max(p => p.Id) + 1;
            _prestamos.Add(prestamo);
            return Task.FromResult(prestamo);
        }

        public Task<Prestamo> UpdateAsync(Prestamo prestamo)
        {
            var index = _prestamos.FindIndex(p => p.Id == prestamo.Id);
            if (index >= 0)
            {
                _prestamos[index] = prestamo;
            }
            return Task.FromResult(prestamo);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var prestamo = _prestamos.FirstOrDefault(p => p.Id == id);
            if (prestamo != null)
            {
                _prestamos.Remove(prestamo);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<List<Prestamo>> GetVencidosAsync()
        {
            return Task.FromResult(_prestamos.Where(p => p.EstaVencido).ToList());
        }

        public Task<List<Prestamo>> GetActivosAsync()
        {
            return Task.FromResult(_prestamos.Where(p => p.Estado == "Activo").ToList());
        }

        public Task<int> GetTotalAsync()
        {
            return Task.FromResult(_prestamos.Count);
        }

        public Task<int> GetActivosCountAsync()
        {
            return Task.FromResult(_prestamos.Count(p => p.Estado == "Activo"));
        }

        public Task<int> GetVencidosCountAsync()
        {
            return Task.FromResult(_prestamos.Count(p => p.EstaVencido));
        }
    }
}

