using System.ComponentModel.DataAnnotations;

namespace DecorVista.Models
{
    public class DesignerProfile
    {
        [Key]
        public int ProfileId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        [StringLength(500)]
        public string Bio { get; set; }

        [StringLength(300)]
        public string Skills { get; set; } // comma-separated initially

        [StringLength(255)]
        public string ProfileImage { get; set; }

        [StringLength(255)]
        public string PortfolioLink { get; set; }
    }
}
