using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AppWebFacturacion.Models.Entidades
{
    public class Producto
    {
        [Key]
        [Display(Name = "Codigo")]
        [Required]
        public int CodigoProducto { get; set; }

        [Display(Name ="Nombre")]
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [MaxLength(150, ErrorMessage = "El nombre del producto no puede exceder los 150 caracteres")]
        public string NombreProducto { get; set; }

        [Display(Name = "Empresa")]
        [Required(ErrorMessage = "La empresa es obligatoria")]
        [MaxLength(100, ErrorMessage = "El nombre de la empresa no puede exceder los 100 caracteres")]
        public string EmpresaProducto { get; set; }

        [Display(Name = "Precio")]
        [Precision(18, 2)]
        [Required(ErrorMessage = "El precio es obligatorio")]
        public decimal PrecioProducto { get; set; }

        [Display(Name = "Stock")]
        [Required(ErrorMessage = "El stock es obligatorio")]
        public int StockProducto { get; set; }

        public virtual ICollection<Registro> Registro { get; set; }

    }
}
