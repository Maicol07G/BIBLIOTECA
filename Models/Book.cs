using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        // Imagen de portada (antes se llamaba CoverUrl en el SeedData)
        public string? CoverUrl { get; set; }

        // Estado de disponibilidad
        public bool Available { get; set; } = true;

        // Relaciones
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}