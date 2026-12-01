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
            && !await _context.Favorites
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
}
