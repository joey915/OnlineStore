namespace OnlineStoreAPI.Models
{
    public class PayNowRequest
    {
        public decimal Amount { get; set; }
        public int OrderId { get; set; }
    }
}
