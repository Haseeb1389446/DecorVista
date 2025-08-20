namespace DecorVista.Models
{
    public class FavoriteImage
    {
        public int Id { get; set; }

        public string UserId { get; set; } // from Identity
        public int ImageId { get; set; }

        public InspirationImage Image { get; set; }
    }
}
