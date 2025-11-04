namespace biblioteca.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        
        // Relación con Libros
        public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}

