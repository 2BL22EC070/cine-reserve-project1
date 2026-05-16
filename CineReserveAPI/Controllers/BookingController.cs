using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineReserveAPI.Data;
using CineReserveAPI.Models;

namespace CineReserveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET BOOKED SEATS
        // =========================
        [HttpGet("booked/{showTimeId}")]
        public IActionResult GetBookedSeats(int showTimeId)
        {
            var seats = _context.TicketDetails
                .Where(t => t.ShowTimeId == showTimeId)
                .Select(t => t.SeatNumber)
                .ToList();

            return Ok(seats);
        }

        // =========================
        // CREATE BOOKING
        // =========================
        [HttpPost]
        public IActionResult CreateBooking([FromBody] BookingRequest request)
        {
            if (request == null || request.Seats == null || request.Seats.Count == 0)
            {
                return BadRequest("No seats selected");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // 1. CREATE BOOKING
                var booking = new Booking
                {
                    MovieId = request.MovieId,
                    ShowTimeId = request.ShowTimeId,
                    TotalAmount = request.TotalAmount
                };

                _context.Bookings.Add(booking);
                _context.SaveChanges(); // generates BookingId

                // 2. CHECK + INSERT SEATS
                foreach (var seat in request.Seats)
                {
                    // check if already booked
                    var alreadyBooked = _context.TicketDetails
                        .Any(t => t.ShowTimeId == request.ShowTimeId
                               && t.SeatNumber == seat);

                    if (alreadyBooked)
                    {
                        transaction.Rollback();
                        return BadRequest($"Seat {seat} already booked");
                    }

                    // insert ticket
                    _context.TicketDetails.Add(new TicketDetail
                    {
                        BookingId = booking.BookingId,
                        ShowTimeId = request.ShowTimeId,
                        SeatNumber = seat
                    });
                }

                _context.SaveChanges();
                transaction.Commit();

                return Ok(new
                {
                    message = "Booking successful",
                    bookingId = booking.BookingId
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }

   
    public class BookingRequest
    {
        public int MovieId { get; set; }
        public int ShowTimeId { get; set; }
        public List<string> Seats { get; set; }
        public decimal TotalAmount { get; set; }
    }
}