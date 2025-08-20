using System.ComponentModel.DataAnnotations;

namespace DecorVista.Models
{
    public class Wishlist
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public string Product_name { get; set; }
        public decimal Price { get; set; }
    }

}
