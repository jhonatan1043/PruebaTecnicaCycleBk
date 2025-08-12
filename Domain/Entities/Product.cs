using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    [Table("Productos", Schema = "Catalogo")]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; }

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        [Required, StringLength(150)]
        public string Categoria { get; set; }

        [Required, StringLength(500)]
        public string Descripcion { get; set; }

        [Required]
        public string Imagen { get; set; }

        public bool Estado { get; set; } = true;
    }
}
