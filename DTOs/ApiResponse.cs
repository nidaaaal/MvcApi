namespace MvcApi.DTOs
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public int StatusCodes { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

    }

}
