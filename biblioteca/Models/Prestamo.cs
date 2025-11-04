namespace biblioteca.Models
{
    public class Prestamo
    {
        public int Id { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Estado { get; set; } = "Activo"; // Activo, Devuelto, Vencido
        
        // Relación con Libro
        public int LibroId { get; set; }
        public virtual Libro Libro { get; set; } = null!;
        
        public bool EstaVencido => DateTime.Now > FechaVencimiento && FechaDevolucion == null;
        public bool EstaDevuelto => FechaDevolucion != null;
    }
}

