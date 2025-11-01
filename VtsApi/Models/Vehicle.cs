using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VtsApi.Models
{
    public class Vehicle
    {
        //  Primary Key 
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VehicleID { get; set; }

        // Vehicle Number - Required 
        [Required(ErrorMessage = "Vehicle number is required.")]
        [MaxLength(50)]
        public string VehicleNumber { get; set; } = string.Empty;

        //  Vehicle Details
        [MaxLength(50)]
        public string? VehicleType { get; set; }

        [MaxLength(50)]
        public string? ChassisNumber { get; set; }

        [MaxLength(50)]
        public string? EngineNumber { get; set; }

        public int? ManufacturingYear { get; set; }

        [MaxLength(50)]
        public string? LoadCarryingCapacity { get; set; }

        [MaxLength(50)]
        public string? MakeOfVehicle { get; set; }

        [MaxLength(50)]
        public string? ModelNumber { get; set; }

        [MaxLength(50)]
        public string? BodyType { get; set; }

        [MaxLength(100)]
        public string? OrganisationName { get; set; }

        [MaxLength(50)]
        public string? DeviceID { get; set; }

        //  Foreign Key to User
        [ForeignKey("User")]
        public int? UserID { get; set; }

        //  Navigation property
        public virtual User? User { get; set; }
    }
}
