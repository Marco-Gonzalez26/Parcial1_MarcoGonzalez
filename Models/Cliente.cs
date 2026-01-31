using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial1_MarcoGonzalez.Models
{
    /*
        `Clientes` (cliente_id, nombre, apellido, licencia, telefono).
     */
    public class Cliente
    {
        [Key]
        public int cliente_id { get; set; }

        [Required(ErrorMessage = "El campo nombre es requerido")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Nombre del Cliente")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "El campo apellido es requerido")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Apellido del Cliente")]
        public string apellido { get; set; }
        [Required(ErrorMessage = "El campo licencia es requerido")]
        [StringLength(20, MinimumLength = 5)]
        [MaxLength(20)]
        [Display(Name = "Número de Licencia")]
        public string licencia { get; set; }

        [Required(ErrorMessage = "El campo teléfono es requerido")]
        [Phone]
        [Display(Name = "Teléfono de Contacto")]
        public string telefono { get; set; }

        [NotMapped]
        public string nombreCompleto
        {
            get
            {
                return $"{nombre} {apellido}";
            }
        }

        /* Se añade una relacion de uno a muchos con la tabla Alquileres 
         para poder obtener los alquileres asociados a un cliente */
        [Display(Name = "Alquileres del Cliente")]
        public ICollection<Alquiler>? alquileres { get; set; }
    }
}
