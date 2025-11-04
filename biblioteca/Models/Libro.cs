namespace biblioteca.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int? AnioPublicacion { get; set; }
        public string? Editorial { get; set; }
        public int CantidadEjemplares { get; set; }
        public int EjemplaresDisponibles { get; set; }
        public string? Descripcion { get; set; }
        
        // Relaciones
        public int AutorId { get; set; }
        public virtual Autor Autor { get; set; } = null!;
        
        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; } = null!;
        
        // Relación con Préstamos
        public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
        
        public bool Disponible => EjemplaresDisponibles > 0;
    }
}

