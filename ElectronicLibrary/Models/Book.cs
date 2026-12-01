namespace ElectronicLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        public string Description { get; set; } = string.Empty;

        public int GenreId { get; set; }

        public Genre? Genre { get; set; }

        public List<BookAuthor> BookAuthors { get; set; } = new();

        public List<BookCopy> Copies { get; set; } = new();
    }
}
