using ElectronicLibrary.Models;

namespace ElectronicLibrary.Data.Interfaces;

public interface ILibraryDataService
{
    Task<List<Book>> GetBooksAsync();

    Task<Book?> GetBookByIdAsync(int id);

    Task SaveBookAsync(Book book);

    Task DeleteBookAsync(int id);
    Task<bool> CanDeleteBookAsync(int id);
    Task<List<Author>> GetAuthorsAsync();
    Task<Author?> GetAuthorByIdAsync(int id);
    Task<bool> CanDeleteAuthorAsync(int id);
    Task DeleteAuthorAsync(int id);
    Task SaveAuthorAsync(Author author);

    Task<List<Genre>> GetGenresAsync();
}
