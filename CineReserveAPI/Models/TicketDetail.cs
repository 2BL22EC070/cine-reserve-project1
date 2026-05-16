namespace CineReserveAPI.Models
{
    public class TicketDetail
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public int ShowTimeId { get; set; }

        public string SeatNumber { get; set; }
    }
}