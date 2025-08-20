using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DecorVista.Models
{
    public class Availability
    {
        [Key]
        public int AvailabilityId { get; set; }

        [Required]
        [ForeignKey("Designer")]
        public int DesignerId { get; set; } // User table ka ID (role = Designer)

        [Required]
        public DateTime AvailableDate { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public virtual User Designer { get; set; }
    }
}
