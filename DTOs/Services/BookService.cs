using LibraryManagementAPI.Models;
using LibraryManagementAPI.Repositories.Interfaces;
using LibraryManagementAPI.Services.Interfaces;

namespace LibraryManagementAPI.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Book> CreateBookAsync(Book book)
    {
        await _repository.AddAsync(book);
        await _repository.SaveAsync();

        return book;
    }
}