namespace MvcApi.Helper
{
    public interface IApiClient
    {
        Task<TResult?> Get<TResult>(string endpoint, CancellationToken cancellationToken = default);

        Task<TResult?> Post<TRequest,TResult>(string endpoint, TRequest request, CancellationToken cancellationToken = default);

        Task<TResult?> Post<TResult>(string endpoint, CancellationToken cancellationToken = default);

        Task<TResult?> Put<TRequset, TResult>(string endpoint, TRequset requset, CancellationToken cancellationToken = default);

        Task<TResult?> Patch<TRequset, TResult>(string endpoint, TRequset requset, CancellationToken cancellationToken = default);
        
        Task<TResult?> Delete<TResult>(string endpoint, CancellationToken cancellationToken = default);

        Task<TResult?> PostFormFiles<TResult>(string endpoint, IFormFile file, CancellationToken cancellationToken = default);


    }
}
