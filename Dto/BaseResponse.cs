namespace BookStoreAPI.Dto
{
    public class BaseResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }

        public static BaseResponse<T> SuccessResponse(T data, string message = "Operation successful") => new()
        {
            Success = true,
            Data = data,
            Message = message,
            Errors = new List<string>()
        };

        public static BaseResponse<T> ErrorResponse(string errorMessage) => new()
        {
            Success = false,
            Data = default,
            Message = errorMessage,
            Errors = new List<string> { errorMessage }
        };
    }
}
