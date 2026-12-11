namespace BarberShop.Models
{
    public class Schedule
    {
        public int id { get; set; }
        public int clientId { get; set; }
        public int serviceId { get; set; }
        public int barberId { get; set; }
        public DateTime date { get; set; }
        public TimeSpan time { get; set; }
        public bool isConfirmed { get; set; }
        public string status { get; set; }
    }
}