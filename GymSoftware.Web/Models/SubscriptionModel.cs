namespace GymSoftware.Web.Models
{
    public class SubscriptionModel
    {
        public string Status { get; set; }
        public decimal Amount { get; set; }

        public UserModel User { get; set; } = new UserModel();
    }
}