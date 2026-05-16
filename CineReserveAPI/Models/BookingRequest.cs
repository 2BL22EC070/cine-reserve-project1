namespace CineReserveAPI.Models
{
    public class BookingRequest
    {
        public int MovieId { get; set; }

        public int ShowTimeId { get; set; }

        public List<string> Seats { get; set; }

        public decimal TotalAmount { get; set; }
    }
}