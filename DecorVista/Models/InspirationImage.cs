namespace DecorVista.Models
{
    public class InspirationImage
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }

        public string RoomType { get; set; } // e.g., Living Room
        public string Theme { get; set; } // e.g., Minimalist
        public string ColorScheme { get; set; } // e.g., White & Blue

        public DateTime CreatedAt { get; set; }
    }
}
