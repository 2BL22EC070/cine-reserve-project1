namespace CineReserveAPI.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int MovieId { get; set; }

        public int ShowTimeId { get; set; }

        public decimal TotalAmount { get; set; }
    }
}