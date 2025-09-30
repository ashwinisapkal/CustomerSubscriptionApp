using System.ComponentModel.DataAnnotations;

namespace CustomerSubscriptionApp.Models
{
    public class CustomerSubscription
    {
        public int Id { get; set; }

        [Required]
        public string CustomerId { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string SubscriptionName { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int SubscriptionCount { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}
