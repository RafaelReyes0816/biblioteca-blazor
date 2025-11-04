# Solución de Errores Comunes en Migraciones

## Errores Más Comunes y Soluciones

### 1. Error: "Cannot create foreign key constraint"

**Causa:** Problemas con las claves foráneas o tablas relacionadas.

**Solución:**
```bash
# Eliminar todas las migraciones
dotnet ef migrations remove

# Crear migración limpia
dotnet ef migrations add InitialCreate

# Aplicar migración
dotnet ef database update
```

Si el problema persiste, verifica que las tablas padre (Autores, Categorias) se creen antes que Libros.

---

### 2. Error: "There is already an object named 'XXX' in the database"

**Causa:** La base de datos ya tiene tablas o la migración ya se aplicó.

**Soluciones:**

**Opción A - Eliminar base de datos:**
```bash
# Eliminar la base de datos manualmente en SQL Server Management Studio
# O usar:
dotnet ef database drop --force
dotnet ef database update
```

**Opción B - Eliminar migraciones:**
```bash
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### 3. Error: "String truncation" o "Data too long"

**Causa:** Datos de prueba exceden los límites de longitud.

**Solución:** Verificar que los datos de prueba cumplan con:
- `Titulo`: Máximo 200 caracteres
- `ISBN`: Máximo 20 caracteres
- `Editorial`: Máximo 100 caracteres
- `Nombre` (Autor): Máximo 100 caracteres
- `Apellido` (Autor): Máximo 100 caracteres

---

### 4. Error: "The property 'XXX' cannot be configured as non-nullable"

**Causa:** Propiedades marcadas como requeridas pero el modelo permite null.

**Solución:** Verificar que las propiedades en los modelos tengan:
```csharp
// Para requeridas
public string Titulo { get; set; } = string.Empty;

// Para opcionales
public string? Descripcion { get; set; }
```

---

### 5. Error: "Cannot create index 'IX_XXX' because index already exists"

**Causa:** Índice duplicado en la base de datos.

**Solución:**
```bash
# Eliminar migraciones y recrear
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### 6. Error: "SQL Server LocalDB not installed"

**Causa:** LocalDB no está instalado o no está corriendo.

**Solución:**
1. Instalar SQL Server Express LocalDB desde Microsoft
2. Verificar que el servicio esté corriendo:
   ```bash
   sqllocaldb info
   sqllocaldb start mssqllocaldb
   ```

---

### 7. Error: "Connection string incorrect"

**Causa:** Cadena de conexión mal configurada.

**Solución:** Verificar `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BibliotecaDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Nota:** En Windows, usar `(localdb)\\mssqllocaldb` (con doble backslash)
En Linux/Mac, puede necesitar configuración diferente.

---

## Comandos Útiles para Diagnóstico

### Ver el SQL que se generará:
```bash
dotnet ef migrations script
```

### Ver el estado de las migraciones:
```bash
dotnet ef migrations list
```

### Aplicar migración específica:
```bash
dotnet ef database update NombreMigracion
```

### Revertir última migración:
```bash
dotnet ef database update NombreMigracionAnterior
```

---

## Solución Completa Paso a Paso

Si nada funciona, seguir estos pasos en orden:

1. **Eliminar todas las migraciones:**
   ```bash
   dotnet ef migrations remove
   # Repetir hasta que no haya más migraciones
   ```

2. **Eliminar la base de datos:**
   - Abrir SQL Server Management Studio
   - Eliminar la base de datos `BibliotecaDB`
   - O usar: `dotnet ef database drop --force`

3. **Limpiar y reconstruir:**
   ```bash
   dotnet clean
   dotnet build
   ```

4. **Crear nueva migración:**
   ```bash
   dotnet ef migrations add InitialCreate
   ```

5. **Ver el SQL generado (opcional):**
   ```bash
   dotnet ef migrations script
   ```

6. **Aplicar migración:**
   ```bash
   dotnet ef database update
   ```

---

## Si el Error Persiste

Compartir el siguiente información:
1. **Mensaje de error completo** (copiar y pegar)
2. **Comando que ejecutaste** cuando ocurrió el error
3. **Versión de .NET:** `dotnet --version`
4. **Versión de Entity Framework:** Revisar en `.csproj`
5. **Sistema operativo:** Windows/Linux/Mac

---

## Verificación de Configuración

Antes de ejecutar migraciones, verificar:

1. ✅ **Paquetes NuGet instalados:**
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.EntityFrameworkCore.Tools
   ```

2. ✅ **Program.cs configurado:**
   ```csharp
   builder.Services.AddDbContext<ApplicationDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

3. ✅ **Connection string en appsettings.json**

4. ✅ **SQL Server LocalDB instalado y corriendo**

