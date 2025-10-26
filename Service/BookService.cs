using BookStoreAPI.Dto;
using BookStoreAPI.Entity;
using BookStoreAPI.Repository;

namespace BookStoreAPI.Service
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<BaseResponse<IEnumerable<Book>>> GetAllAsync()
        {
            try
            {
                var books = await _bookRepository.GetAllAsync();
                return BaseResponse<IEnumerable<Book>>.SuccessResponse(books);
            }
            catch (Exception ex)
            {
                return BaseResponse<IEnumerable<Book>>.ErrorResponse($"Error retrieving books: {ex.Message}");
            }
        }

        public async Task<BaseResponse<Book>> GetByIdAsync(Guid id)
        {
            try
            {
                var book = await _bookRepository.GetByIdAsync(id);
                if (book == null)
                {
                    return BaseResponse<Book>.ErrorResponse("Book not found");
                }
                return BaseResponse<Book>.SuccessResponse(book);
            }
            catch (Exception ex)
            {
                return BaseResponse<Book>.ErrorResponse($"Error retrieving book: {ex.Message}");
            }
        }

        public async Task<BaseResponse<Book>> CreateAsync(BookDto bookDto)
        {
            try
            {
                var book = new Book
                {
                    Title = bookDto.Title,
                    Author = bookDto.Author,
                    Price = bookDto.Price,
                    PublishedDate = bookDto.PublishedDate
                };

                var createdBook = await _bookRepository.AddAsync(book);
                return BaseResponse<Book>.SuccessResponse(createdBook, "Book created successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<Book>.ErrorResponse($"Error creating book: {ex.Message}");
            }
        }

        public async Task<BaseResponse<Book>> UpdateAsync(Guid id, BookDto bookDto)
        {
            try
            {
                var book = await _bookRepository.GetByIdAsync(id);
                if (book == null)
                {
                    return BaseResponse<Book>.ErrorResponse("Book not found");
                }

                book.Title = bookDto.Title;
                book.Author = bookDto.Author;
                book.Price = bookDto.Price;
                book.PublishedDate = bookDto.PublishedDate;

                var updatedBook = await _bookRepository.UpdateAsync(book);
                return BaseResponse<Book>.SuccessResponse(updatedBook, "Book updated successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<Book>.ErrorResponse($"Error updating book: {ex.Message}");
            }
        }

        public async Task<BaseResponse<string>> DeleteAsync(Guid id)
        {
            try
            {
                var success = await _bookRepository.DeleteAsync(id);
                if (!success)
                {
                    return BaseResponse<string>.ErrorResponse("Book not found");
                }
                return BaseResponse<string>.SuccessResponse(null, "Book deleted successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.ErrorResponse($"Error deleting book: {ex.Message}");
            }
        }
    }

}
