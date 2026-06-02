using LibraryManagementAPI.DTOs;
using LibraryManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers;

[ApiController]
[Route("api/borrow")]
public class BorrowController : ControllerBase
{
    private readonly IBorrowService _borrowService;

    public BorrowController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpPost]
    public async Task<IActionResult> Borrow(BorrowBookDto dto)
    {
        await _borrowService.BorrowBook(dto.MemberId, dto.BookId);

        return Ok("Book borrowed successfully");
    }

    [HttpPost("return/{borrowId}")]
    public async Task<IActionResult> Return(int borrowId)
    {
        await _borrowService.ReturnBook(borrowId);

        return Ok("Book returned successfully");
    }
}