namespace MvcApi.Helper
{
    public interface IApiClient
    {
        Task<TResult?> Get<TResult>(string endpoint);

        Task<TResult?> Post<TRequest,TResult>(string endpoint, TRequest request);

        Task<TResult?> Put<TRequset, TResult>(string endpoint, TRequset requset);

        Task<TResult?> Patch<TRequset, TResult>(string endpoint, TRequset requset);

        Task<TResult?> PostFormFiles<TResult>(string endpoint, IFormFile file, CancellationToken cancellationToken = default);


    }
}
