namespace biblioteca.Models
{
    public class Autor
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string? Nacionalidad { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string? Biografia { get; set; }
        
        // Relación con Libros
        public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
        
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}

