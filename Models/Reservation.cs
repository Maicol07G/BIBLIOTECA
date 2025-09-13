using System.ComponentModel.DataAnnotations;

namespace BibliotecaApp.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }

        public Book? Book { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime ReservationDate { get; set; } = DateTime.Now;
    }
}