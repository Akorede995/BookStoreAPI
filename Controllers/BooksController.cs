using BookStoreAPI.Context;
using BookStoreAPI.Dto;
using BookStoreAPI.Entity;
using BookStoreAPI.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Serilog;
//using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        //private readonly ILogger _logger;


        public BooksController(IBookService bookService, ILogger<BooksController>logger)
        {
            _bookService = bookService;
            //_logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<BaseResponse<IEnumerable<Book>>>> GetBooks()
        {
            var response = await _bookService.GetAllAsync();
            return response.Success ? Ok(response) 
                : StatusCode(500, response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponse<Book>>> GetBook(Guid id)
        {
            var response = await _bookService.GetByIdAsync(id);
            return response.Success ? Ok(response) 
                :response.Message.Contains("not found") ? 
                NotFound(response) : StatusCode(500, response);
        }

        [HttpPost]
        public async Task<ActionResult<BaseResponse<Book>>> CreateBook(BookDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(BaseResponse<Book>.ErrorResponse("Invalid input data"));
            }

            var response = await _bookService.CreateAsync(bookDto);
            return response.Success ?
                CreatedAtAction(nameof(GetBook), new {id = response.Data.Id}, response) 
                :StatusCode(500, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BaseResponse<Book>>> UpdateBook(Guid id, BookDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(BaseResponse<Book>.ErrorResponse("Invalid input data"));
            }

            var response = await _bookService.UpdateAsync(id, bookDto);
            return response.Success ? Ok(response) :
                response.Message.Contains("not found") ? NotFound(response) 
                : StatusCode(500, response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<BaseResponse<string>>> DeleteBook(Guid id)
        {
            var response = await _bookService.DeleteAsync(id);
            return response.Success ? Ok(response) :
                response.Message.Contains("not found") ? 
                NotFound(response) : StatusCode(500, response);
        }
    }
}
