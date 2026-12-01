namespace ElectronicLibrary.Models
{
    public class Loan
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public int BookCopyId { get; set; }

        public BookCopy? BookCopy { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public bool IsOverdue =>
            ReturnDate == null && DateTime.Now.Date > DueDate.Date;
    }
}
