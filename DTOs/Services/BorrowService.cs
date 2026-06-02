using LibraryManagementAPI.Data;
using LibraryManagementAPI.Models;
using LibraryManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPI.Services;

public class BorrowService : IBorrowService
{
    private readonly LibraryDbContext _context;

    public BorrowService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task BorrowBook(int memberId, int bookId)
    {
        var book = await _context.Books.FindAsync(bookId);

        if (book == null)
            throw new Exception("Book not found");

        if (book.AvailableCopies <= 0)
            throw new Exception("No copies available");

        book.AvailableCopies--;

        var borrow = new BorrowRecord
        {
            MemberId = memberId,
            BookId = bookId,
            BorrowDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14),
            IsReturned = false
        };

        _context.BorrowRecords.Add(borrow);

        await _context.SaveChangesAsync();
    }

    public async Task ReturnBook(int borrowId)
    {
        var record = await _context.BorrowRecords
            .Include(x => x.Book)
            .FirstOrDefaultAsync(x => x.Id == borrowId);

        if (record == null)
            throw new Exception("Borrow record not found");

        record.IsReturned = true;
        record.ReturnDate = DateTime.UtcNow;

        if (record.Book != null)
            record.Book.AvailableCopies++;

        await _context.SaveChangesAsync();
    }
}