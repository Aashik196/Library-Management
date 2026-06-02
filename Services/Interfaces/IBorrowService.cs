namespace LibraryManagementAPI.Services.Interfaces;

public interface IBorrowService
{
    Task BorrowBook(int memberId, int bookId);
    Task ReturnBook(int borrowId);
}