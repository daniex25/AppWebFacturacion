using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppWebFacturacion.Models.Entidades
{
    public class Registro
    {
        [Key]
        [Display(Name = "Id")]
        [Required]
        public int IdRegistro { get; set; }

        public int IdCliente { get; set; }
        [ForeignKey("IdCliente")]
        public virtual Cliente Cliente { get; set; }

        public int CodigoProducto { get; set; }
        [ForeignKey("CodigoProducto")]
        public virtual Producto Producto { get; set; }

        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "La cantidad es obligatoria")]
        public int CantidadRegistro { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; }
    }
}
