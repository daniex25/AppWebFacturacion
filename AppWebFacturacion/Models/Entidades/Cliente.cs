using System.ComponentModel.DataAnnotations;

namespace AppWebFacturacion.Models.Entidades
{
    public class Cliente
    {
        [Key]
        [Display(Name = "Id")]
        [Required]
        public int IdCliente { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string NombreCliente { get; set; }

        [Display(Name ="Apellido")]
        [Required(ErrorMessage = "El apellido es obligatorio")]
        [MaxLength(100, ErrorMessage = "El apellido no puede exceder los 100 caracteres")]
        public string ApellidoCliente { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "El email es obligatorio")]
        [MaxLength(150, ErrorMessage = "El email no puede exceder los 150 caracteres")]
        public string EmailCliente { get; set; }

        [Display(Name = "Teléfono")]
        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [MaxLength(20, ErrorMessage = "El teléfono no puede exceder los 20 caracteres")]
        public string TelefonoCliente { get; set; }

        [Display(Name = "Distrito")]
        [Required(ErrorMessage = "El distrito es obligatorio")]
        [MaxLength(100, ErrorMessage = "El distrito no puede exceder los 100 caracteres")]
        public string DistritoCliente { get; set; }

        public virtual ICollection<Registro> Registro { get; set; }
        }
}
