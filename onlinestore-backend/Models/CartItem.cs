namespace OnlineStoreAPI.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int UserId { get; set; }   // who owns the cart
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        // Optional (helps reduce joins)
        public string ProductName { get; set; }
        public decimal Price { get; set; }
    }
}
