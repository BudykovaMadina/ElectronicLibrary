namespace ElectronicLibrary.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public int BookId { get; set; }

        public Book? Book { get; set; }

        public DateTime ReservationDate { get; set; } = DateTime.Now;

        public DateTime? ExpirationDate { get; set; }

        public ReservationStatus Status { get; set; } =
            ReservationStatus.Pending;
    }
    public enum ReservationStatus
    {
        Pending,
        Available,
        Completed,
        Cancelled
    }
}
