using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial1_MarcoGonzalez.Models
{

    /*
        Vehiculos` (vehiculo_id, marca, modelo, año, disponible), 
     */
    public class Vehiculo
    {
        [Key]
        public int vehiculo_id { get; set; }

        [Required(ErrorMessage = "El campo marca es requerido")]
        [StringLength(50, MinimumLength =2)]
        [Display(Name = "Marca del Vehículo")]
        public string marca { get; set; }

        [Required(ErrorMessage = "El campo modelo es requerido")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Modelo del Vehículo")]
        public string modelo { get; set; }

        [Required(ErrorMessage = "El campo año es requerido")]
        [Range(1900, 2027)]
        [Display(Name = "Año del Vehículo")]
        public int año { get; set; }

        [Required]
        [Display(Name = "¿Disponible?")]
        public bool disponible { get; set; }

        /*
         Se le añadio el campo precio_por_dia para almacenar el costo diario del alquiler del vehículo
        y así poder calcular el costo total del alquiler en la tabla Alquileres
         */

        [Required(ErrorMessage = "El campo precio por día es requerido")]
        [Display(Name = "Precio por Día")]
        [Range(0.01, 10000.00, ErrorMessage = "El precio por día debe ser mayor a 0")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal precio_por_dia { get; set; }


        [NotMapped]
        public string nombreCompleto
        {
            get
            {
                return $"{marca} {modelo} ({año})";
            }
        }
        /* Se añade una relacion de uno a muchos con la tabla Alquileres 
         para poder obtener los alquileres asociados a un vehículo */
        [Display(Name = "Alquileres del Vehículo")]
        public ICollection<Alquiler>? alquileres { get; set; }
    }
}
