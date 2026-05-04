namespace OnlineStoreAPI.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? PayNowReference { get; set; }
        public decimal Total { get; internal set; }
    }
}
