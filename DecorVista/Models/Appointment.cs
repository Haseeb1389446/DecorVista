using DecorVista.Models;
using DecorVista.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DecorVista.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; set; }
        [ValidateNever]

        public User Client { get; set; }

        [ForeignKey(nameof(Designer))]
        public int DesignerId { get; set; }
        [ValidateNever]

        public User Designer { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [StringLength(500)]
        public string Message { get; set; }

        [Required]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    }
}
