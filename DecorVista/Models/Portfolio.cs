using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DecorVista.Models
{
    public class Portfolio
    {
        [Key]
        public int PortfolioId { get; set; }

        [Required]
        [ForeignKey("Designer")]
        public int DesignerId { get; set; } // User table ka ID (role = Designer)

        [Required]
        [StringLength(200)]
        public string ProjectTitle { get; set; }

        public string? Description { get; set; }
        public string? ProjectImage { get; set; } // File path or URL
        public DateTime UploadedDate { get; set; } = DateTime.Now;

        public virtual User Designer { get; set; }
    }
}
