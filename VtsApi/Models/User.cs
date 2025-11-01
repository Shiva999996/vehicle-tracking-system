using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VtsApi.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Password { get; set; }

        public string MobileNumber { get; set; }

        public string Organization { get; set; }

        public string Address { get; set; }

        public string Email { get; set; }

        public string Location { get; set; }

        public string PhotoPath { get; set; }

        //  Prevents 400 Bad Request when Vehicles is null
        public List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
