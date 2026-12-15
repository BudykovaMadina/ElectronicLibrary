using ElectronicLibrary.Data.Interfaces;
using ElectronicLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectronicLibrary.Data.Services;

public class LibraryDataService : ILibraryDataService
{
    private readonly LibraryDbContext _context;

    public LibraryDataService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await _context.Books
            .Include(b => b.Genre)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .Include(b => b.Copies)
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _context.Books
            .Include(b => b.Genre)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .Include(b => b.Copies)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task SaveBookAsync(Book book)
    {
        if (book.Id == 0)
        {
            var existingNumbers = await _context.BookCopies
                .Select(c => c.InventoryNumber)
                .ToListAsync();

            int lastNumber = 0;

            foreach (var number in existingNumbers)
            {
                if (number.Length > 1 &&
                    int.TryParse(number.Substring(1), out int parsed))
                {
                    lastNumber = Math.Max(lastNumber, parsed);
                }
            }

            foreach (var copy in book.Copies)
            {
                lastNumber++;
                copy.InventoryNumber = $"В{lastNumber:D3}";
            }

            _context.Books.Add(book);
        }
        else
        {
            _context.Books.Update(book);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<bool> CanDeleteBookAsync(int id)
    {
        return !await _context.Loans
            .AnyAsync(l => l.BookCopy != null && l.BookCopy.BookId == id)
            && !await _context.Reservations
            .AnyAsync(r => r.BookId == id)
            && !await _context.Favourites
            .AnyAsync(f => f.BookId == id);
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.BookAuthors)
            .Include(b => b.Copies)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return;

        if (!await CanDeleteBookAsync(id))
            return;

        _context.BookAuthors.RemoveRange(book.BookAuthors);
        _context.BookCopies.RemoveRange(book.Copies);
        _context.Books.Remove(book);

        await _context.SaveChangesAsync();
    }
    public async Task<List<Author>> GetAuthorsAsync()
    {
        return await _context.Authors
            .Include(a => a.BookAuthors)
            .ToListAsync();
    }
    public async Task<Author?> GetAuthorByIdAsync(int id)
    {
        return await _context.Authors
            .Include(a => a.BookAuthors)
            .FirstOrDefaultAsync(a => a.Id == id);
    }
    public async Task<bool> CanDeleteAuthorAsync(int id)
    {
        return !await _context.BookAuthors
            .AnyAsync(ba => ba.AuthorId == id);
    }

    public async Task DeleteAuthorAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);

        if (author == null)
            return;

        if (!await CanDeleteAuthorAsync(id))
            return;

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
    }
    public async Task SaveAuthorAsync(Author author)
    {
        if (author.Id == 0)
        {
            _context.Authors.Add(author);
        }
        else
        {
            _context.Authors.Update(author);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<Genre>> GetGenresAsync()
    {
        return await _context.Genres.ToListAsync();
    }
    public async Task<List<User>> GetUsersAsync()
    {
        return await _context.Users
            .ToListAsync();
    }
    public async Task<List<Loan>> GetLoansAsync()
    {
        return await _context.Loans
            .Include(l => l.User)
            .Include(l => l.BookCopy)
                .ThenInclude(bc => bc!.Book)
            .ToListAsync();
    }

    public async Task<List<BookCopy>> GetAvailableCopiesAsync()
    {
        return await _context.BookCopies
            .Include(bc => bc.Book)
            .Where(bc => bc.IsAvailable)
            .ToListAsync();
    }
    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task SaveUserAsync(User user)
    {
        if (user.Id == 0)
        {
            _context.Users.Add(user);
        }
        else
        {
            _context.Users.Update(user);
        }

        await _context.SaveChangesAsync();
    }
    public async Task<bool> CanDeleteUserAsync(int id)
    {
        return !await _context.Loans
            .AnyAsync(l => l.UserId == id)
            && !await _context.Reservations
            .AnyAsync(r => r.UserId == id)
            && !await _context.Favourites
            .AnyAsync(f => f.UserId == id);
    }

    public async Task DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return;

        if (!await CanDeleteUserAsync(id))
            return;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
    public async Task IssueBookAsync(int userId, int bookCopyId, DateTime dueDate)
    {
        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(bc => bc.Id == bookCopyId);

        if (copy == null || !copy.IsAvailable)
            return;

        var userExists = await _context.Users
            .AnyAsync(u => u.Id == userId);

        if (!userExists)
            return;

        var loan = new Loan
        {
            UserId = userId,
            BookCopyId = bookCopyId,
            IssueDate = DateTime.Now,
            DueDate = dueDate
        };

        copy.IsAvailable = false;

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
    }

    public async Task ReturnBookAsync(int loanId)
    {
        var loan = await _context.Loans
            .Include(l => l.BookCopy)
            .FirstOrDefaultAsync(l => l.Id == loanId);

        if (loan == null || loan.ReturnDate != null)
            return;

        loan.ReturnDate = DateTime.Now;

        if (loan.BookCopy != null)
            loan.BookCopy.IsAvailable = true;

        await _context.SaveChangesAsync();
    }
    public async Task<List<Favourite>> GetFavoritesAsync(int userId)
    {
        return await _context.Favourites
            .Where(f => f.UserId == userId)
            .Include(f => f.Book)
                .ThenInclude(b => b!.Genre)
            .Include(f => f.Book)
                .ThenInclude(b => b!.BookAuthors)
                    .ThenInclude(ba => ba.Author)
            .ToListAsync();
    }

    public async Task AddFavoriteAsync(int userId, int bookId)
    {
        bool alreadyExists = await _context.Favourites
            .AnyAsync(f => f.UserId == userId && f.BookId == bookId);

        if (alreadyExists)
            return;

        var favorite = new Favourite
        {
            UserId = userId,
            BookId = bookId,
            AddedDate = DateTime.Now
        };

        _context.Favourites.Add(favorite);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveFavoriteAsync(int userId, int bookId)
    {
        var favorite = await _context.Favourites
            .FirstOrDefaultAsync(f =>
                f.UserId == userId && f.BookId == bookId);

        if (favorite == null)
            return;

        _context.Favourites.Remove(favorite);
        await _context.SaveChangesAsync();
    }
}
