using DBLab1.Models;
using DBLab1.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace DBLab1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController(IUnitOfWork uow) : ControllerBase
    {
        private readonly IUnitOfWork _uow = uow;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _uow.Books.GetAllAsync();
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] Book book)
        {
            await _uow.Books.AddAsync(book);
            await _uow.CommitAsync();
            return Ok();
        }
    }
}
