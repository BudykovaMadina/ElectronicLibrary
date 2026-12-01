namespace ElectronicLibrary.Models
{
    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public List<Loan> Loans { get; set; } = new();

        public List<Reservation> Reservations { get; set; } = new();

        public List<Favourite> Favourites { get; set; } = new();
    }
}
