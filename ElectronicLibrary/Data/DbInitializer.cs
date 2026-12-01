
using ElectronicLibrary.Models;

namespace ElectronicLibrary.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(LibraryDbContext context)
    {
        if (context.Books.Any())
            return;

        var fantasy = new Genre { Name = "Фэнтези" };
        var classic = new Genre { Name = "Классика" };
        var science = new Genre { Name = "Научная фантастика" };

        context.Genres.AddRange(fantasy, classic, science);

        var rowling = new Author
        {
            FirstName = "Джоан",
            LastName = "Роулинг"
        };

        var dostoevsky = new Author
        {
            FirstName = "Фёдор",
            LastName = "Достоевский"
        };

        var bradbury = new Author
        {
            FirstName = "Рэй",
            LastName = "Брэдбери"
        };

        context.Authors.AddRange(rowling, dostoevsky, bradbury);

        await context.SaveChangesAsync();

        var book1 = new Book
        {
            Title = "Гарри Поттер и философский камень",
            Year = 1997,
            Description = "Первая книга о приключениях Гарри Поттера.",
            GenreId = fantasy.Id
        };

        var book2 = new Book
        {
            Title = "Преступление и наказание",
            Year = 1866,
            Description = "Роман Фёдора Достоевского.",
            GenreId = classic.Id
        };

        var book3 = new Book
        {
            Title = "451 градус по Фаренгейту",
            Year = 1953,
            Description = "Роман-антиутопия Рэя Брэдбери.",
            GenreId = science.Id
        };

        context.Books.AddRange(book1, book2, book3);

        await context.SaveChangesAsync();

        context.BookAuthors.AddRange(
            new BookAuthor { BookId = book1.Id, AuthorId = rowling.Id },
            new BookAuthor { BookId = book2.Id, AuthorId = dostoevsky.Id },
            new BookAuthor { BookId = book3.Id, AuthorId = bradbury.Id }
        );

        context.BookCopies.AddRange(
            new BookCopy
            {
                InventoryNumber = "B001",
                BookId = book1.Id
            },
            new BookCopy
            {
                InventoryNumber = "B002",
                BookId = book1.Id
            },
            new BookCopy
            {
                InventoryNumber = "B003",
                BookId = book2.Id
            },
            new BookCopy
            {
                InventoryNumber = "B004",
                BookId = book3.Id
            }
        );

        await context.SaveChangesAsync();
    }
}
