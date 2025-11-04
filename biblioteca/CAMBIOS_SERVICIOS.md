# Cambios Necesarios en los Servicios para Entity Framework

## Cambio General
Todos los servicios deben cambiar de usar listas en memoria a usar `ApplicationDbContext`.

### Cambio en el constructor:
- **ANTES**: Listas privadas en memoria
- **DESPUÉS**: Inyección de `ApplicationDbContext`

---

## 1. LibroService.cs

```csharp
using biblioteca.Data;
using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Services
{
    public class LibroService
    {
        private readonly ApplicationDbContext _context;

        public LibroService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Libro>> GetAllAsync()
        {
            return await _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .ToListAsync();
        }

        public async Task<Libro?> GetByIdAsync(int id)
        {
            return await _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Libro> CreateAsync(Libro libro)
        {
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
            return libro;
        }

        public async Task<Libro> UpdateAsync(Libro libro)
        {
            _context.Libros.Update(libro);
            await _context.SaveChangesAsync();
            return libro;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<int> GetTotalAsync()
        {
            return await _context.Libros.CountAsync();
        }

        public async Task<int> GetDisponiblesAsync()
        {
            return await _context.Libros.SumAsync(l => l.EjemplaresDisponibles);
        }
    }
}
```

**Cambios clave:**
- Constructor ahora recibe `ApplicationDbContext`
- Todos los métodos usan `await` y `Async()` de EF Core
- `Include()` para cargar relaciones (Autor, Categoria)
- `SaveChangesAsync()` para persistir cambios

---

## 2. AutorService.cs

```csharp
using biblioteca.Data;
using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Services
{
    public class AutorService
    {
        private readonly ApplicationDbContext _context;

        public AutorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Autor>> GetAllAsync()
        {
            return await _context.Autores.ToListAsync();
        }

        public async Task<Autor?> GetByIdAsync(int id)
        {
            return await _context.Autores.FindAsync(id);
        }

        public async Task<Autor> CreateAsync(Autor autor)
        {
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
            return autor;
        }

        public async Task<Autor> UpdateAsync(Autor autor)
        {
            _context.Autores.Update(autor);
            await _context.SaveChangesAsync();
            return autor;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var autor = await _context.Autores.FindAsync(id);
            if (autor != null)
            {
                _context.Autores.Remove(autor);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<int> GetTotalAsync()
        {
            return await _context.Autores.CountAsync();
        }
    }
}
```

---

## 3. CategoriaService.cs

```csharp
using biblioteca.Data;
using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Services
{
    public class CategoriaService
    {
        private readonly ApplicationDbContext _context;

        public CategoriaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task<Categoria> CreateAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<Categoria> UpdateAsync(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria != null)
            {
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<int> GetTotalAsync()
        {
            return await _context.Categorias.CountAsync();
        }
    }
}
```

---

## 4. PrestamoService.cs

```csharp
using biblioteca.Data;
using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Services
{
    public class PrestamoService
    {
        private readonly ApplicationDbContext _context;

        public PrestamoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Prestamo>> GetAllAsync()
        {
            return await _context.Prestamos
                .Include(p => p.Libro)
                    .ThenInclude(l => l.Autor)
                .OrderByDescending(p => p.FechaPrestamo)
                .ToListAsync();
        }

        public async Task<Prestamo?> GetByIdAsync(int id)
        {
            return await _context.Prestamos
                .Include(p => p.Libro)
                    .ThenInclude(l => l.Autor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Prestamo> CreateAsync(Prestamo prestamo)
        {
            // Actualizar disponibilidad del libro
            var libro = await _context.Libros.FindAsync(prestamo.LibroId);
            if (libro != null && libro.EjemplaresDisponibles > 0)
            {
                libro.EjemplaresDisponibles--;
                _context.Libros.Update(libro);
            }

            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();
            return prestamo;
        }

        public async Task<Prestamo> UpdateAsync(Prestamo prestamo)
        {
            _context.Prestamos.Update(prestamo);
            await _context.SaveChangesAsync();
            return prestamo;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo != null)
            {
                // Restaurar disponibilidad del libro si el préstamo estaba activo
                if (prestamo.Estado == "Activo" && prestamo.FechaDevolucion == null)
                {
                    var libro = await _context.Libros.FindAsync(prestamo.LibroId);
                    if (libro != null)
                    {
                        libro.EjemplaresDisponibles++;
                        _context.Libros.Update(libro);
                    }
                }

                _context.Prestamos.Remove(prestamo);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<Prestamo>> GetVencidosAsync()
        {
            return await _context.Prestamos
                .Include(p => p.Libro)
                .Where(p => p.FechaVencimiento < DateTime.Now && p.FechaDevolucion == null)
                .OrderByDescending(p => p.FechaVencimiento)
                .ToListAsync();
        }

        public async Task<List<Prestamo>> GetActivosAsync()
        {
            return await _context.Prestamos
                .Include(p => p.Libro)
                .Where(p => p.Estado == "Activo")
                .OrderByDescending(p => p.FechaPrestamo)
                .ToListAsync();
        }

        public async Task<int> GetTotalAsync()
        {
            return await _context.Prestamos.CountAsync();
        }

        public async Task<int> GetActivosCountAsync()
        {
            return await _context.Prestamos.CountAsync(p => p.Estado == "Activo");
        }

        public async Task<int> GetVencidosCountAsync()
        {
            return await _context.Prestamos
                .CountAsync(p => p.FechaVencimiento < DateTime.Now && p.FechaDevolucion == null);
        }
    }
}
```

**Cambios clave en PrestamoService:**
- `Include()` con `ThenInclude()` para cargar Libro y su Autor
- Lógica para actualizar `EjemplaresDisponibles` al crear/eliminar préstamos
- Consultas con `Where()` para filtrar por estado

---

## Resumen de Cambios Comunes

1. **Constructor**: Cambiar de listas privadas a inyección de `ApplicationDbContext`
2. **Usings**: Agregar `using biblioteca.Data;` y `using Microsoft.EntityFrameworkCore;`
3. **Métodos**: Cambiar de `Task.FromResult()` a `await` y métodos `Async()` de EF Core
4. **Include()**: Para cargar relaciones cuando sea necesario
5. **SaveChangesAsync()**: Para persistir cambios en Create/Update/Delete
6. **FindAsync()**: Para buscar por Id
7. **ToListAsync()**, **CountAsync()**, **SumAsync()**: Para operaciones asíncronas

