using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaApp.Models
{
    public class Loan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un libro.")]
        [Display(Name = "Libro")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del usuario.")]
        [StringLength(100)]
        [Display(Name = "Usuario")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Préstamo")]
        public DateTime LoanDate { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Devolución")]
        public DateTime? ReturnDate { get; set; }

        // 🔗 Relación con Book
        [ForeignKey("BookId")]
        public Book? Book { get; set; }
    }
}