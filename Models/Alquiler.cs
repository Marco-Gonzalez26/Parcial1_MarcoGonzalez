using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial1_MarcoGonzalez.Models
{

    /*
        Se utiliza un Enum para definir los posibles estados de un alquiler
     para facilitar la gestión y validación del estado del alquiler y evitar el uso de magic strings
     */
    public enum EstadoAlquiler
    {
        Activo,
        Finalizado,
        Cancelado
    }

    public class Alquiler
    {
        [Key]
        public int alquiler_id { get; set; }

        [Required(ErrorMessage = "El cliente es necesario para realizar el alquiler")]
        [Display(Name = "Cliente")]
        [ForeignKey("cliente")]
        public int cliente_id { get; set; }
        [Display(Name = "Cliente")]
        public Cliente? cliente { get; set; }

        [Required(ErrorMessage = "El vehículo es necesario para realizar el alquiler")]
        [Display(Name = "Vehículo")]
        [ForeignKey("vehiculo")]
        public int vehiculo_id { get; set; }
        [Display(Name = "Vehículo")]
        public Vehiculo? vehiculo { get; set; }

        [Required(ErrorMessage = "El campo fecha de inicio es requerido")]
        [Display(Name = "Fecha de Inicio del Alquiler")]
        public DateTime fecha_inicio { get; set; }

        [Required(ErrorMessage = "El campo fecha de fin es requerido")]
        [Display(Name = "Fecha de Fin del Alquiler")]
        public DateTime fecha_fin { get; set; }

        [Required(ErrorMessage = "El campo costo total es requerido")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 10000.00, ErrorMessage = "El costo total debe ser mayor a 0")]
        [Display(Name = "Costo Total del Alquiler")]
        public decimal costo_total { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        [Display(Name = "Estado del Alquiler")]
        [EnumDataType(typeof(EstadoAlquiler))]
        public EstadoAlquiler estado { get; set; }

    }
}
