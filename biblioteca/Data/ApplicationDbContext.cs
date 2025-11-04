using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets para las entidades
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Libro
            modelBuilder.Entity<Libro>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ISBN).HasMaxLength(20);
                entity.Property(e => e.Editorial).HasMaxLength(100);
                
                // Configurar Foreign Keys con nombres explícitos
                entity.HasOne(e => e.Autor)
                    .WithMany(a => a.Libros)
                    .HasForeignKey(e => e.AutorId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Libros_Autores");
                
                entity.HasOne(e => e.Categoria)
                    .WithMany(c => c.Libros)
                    .HasForeignKey(e => e.CategoriaId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Libros_Categorias");
                
                // Índices para mejorar rendimiento
                entity.HasIndex(e => e.AutorId);
                entity.HasIndex(e => e.CategoriaId);
                entity.HasIndex(e => e.ISBN).IsUnique();
            });

            // Configuración de Autor
            modelBuilder.Entity<Autor>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Nacionalidad).HasMaxLength(50);
            });

            // Configuración de Categoria
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            });

            // Configuración de Prestamo
            modelBuilder.Entity<Prestamo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombreUsuario).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Estado).IsRequired().HasMaxLength(50).HasDefaultValue("Activo");
                entity.Property(e => e.UsuarioId).HasMaxLength(450); // Para compatibilidad con Identity
                
                entity.HasOne(e => e.Libro)
                    .WithMany(l => l.Prestamos)
                    .HasForeignKey(e => e.LibroId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Prestamos_Libros");
                
                // Índices
                entity.HasIndex(e => e.LibroId);
                entity.HasIndex(e => e.UsuarioId);
                entity.HasIndex(e => e.Estado);
            });
        }
    }
}

