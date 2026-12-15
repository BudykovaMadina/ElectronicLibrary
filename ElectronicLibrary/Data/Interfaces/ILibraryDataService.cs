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
    Task<List<User>> GetUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task SaveUserAsync(User user);
    Task<bool> CanDeleteUserAsync(int id);
    Task DeleteUserAsync(int id);
    Task<List<Loan>> GetLoansAsync();
    Task<List<BookCopy>> GetAvailableCopiesAsync();
    Task IssueBookAsync(int userId, int bookCopyId, DateTime dueDate);
    Task ReturnBookAsync(int loanId);
    Task<List<Favourite>> GetFavoritesAsync(int userId);
    Task AddFavoriteAsync(int userId, int bookId);
    Task RemoveFavoriteAsync(int userId, int bookId);

    Task<List<Genre>> GetGenresAsync();
}
