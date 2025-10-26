using BookStoreAPI.Dto;
using BookStoreAPI.Entity;

namespace BookStoreAPI.Service
{
    public interface IBookService
    {
        Task<BaseResponse<IEnumerable<Book>>> GetAllAsync();
        Task<BaseResponse<Book>> GetByIdAsync(Guid id);
        Task<BaseResponse<Book>> CreateAsync(BookDto bookDto);
        Task<BaseResponse<Book>> UpdateAsync(Guid id, BookDto bookDto);
        Task<BaseResponse<string>> DeleteAsync(Guid id);

    }
}
