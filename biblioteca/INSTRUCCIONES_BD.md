# Instrucciones para Configuración de Base de Datos

## Estado Actual
El sistema está configurado con servicios que usan datos en memoria (mock). Los modelos y el DbContext están listos para conectarse a SQL Server LocalDB.

## Pasos para Configurar la Base de Datos

### 1. Instalar Paquetes NuGet Necesarios
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### 2. Configurar Cadena de Conexión
Agregar en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BibliotecaDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 3. Actualizar Program.cs
Reemplazar los servicios mock (líneas 15-19) con:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Convertir servicios a Scoped y usar DbContext
builder.Services.AddScoped<LibroService>();
builder.Services.AddScoped<AutorService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<PrestamoService>();
```

### 4. Actualizar Servicios
Los servicios en la carpeta `Services/` deben modificarse para usar `ApplicationDbContext` en lugar de listas en memoria.

### 5. Crear Migraciones
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Estructura de Modelos
- **Autor**: Id, Nombre, Apellido, Nacionalidad, FechaNacimiento, Biografia
- **Categoria**: Id, Nombre, Descripcion
- **Libro**: Id, Titulo, ISBN, AnioPublicacion, Editorial, CantidadEjemplares, EjemplaresDisponibles, AutorId, CategoriaId
- **Prestamo**: Id, FechaPrestamo, FechaVencimiento, FechaDevolucion, UsuarioId, NombreUsuario, Estado, LibroId

## Relaciones
- Libro → Autor (Muchos a Uno)
- Libro → Categoria (Muchos a Uno)
- Prestamo → Libro (Muchos a Uno)

