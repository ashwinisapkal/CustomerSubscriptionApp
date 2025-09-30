namespace CustomerSubscriptionApp.Models
{
    public class UpdateCountDto
    {
        public string CustomerId { get; set; }
        public string SubscriptionName { get; set; }
        public string Operation { get; set; } // "inc" or "dec"
        public int Amount { get; set; } = 1;
    }
}
