namespace CourierManagementSystem.Models
{
    public class Parcel
    {
        public int ParcelID { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public double Weight { get; set; }
        public decimal Cost { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
