namespace MvcApi.Helper
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _client;

        public ApiClient(HttpClient client) 
        { 
            _client = client;   
        
        }

        public async Task<T?> Get<T>(string endpoint, CancellationToken cancellationToken = default)
        {
            var response = await _client.GetAsync(endpoint,cancellationToken);
            if(! response.IsSuccessStatusCode) throw new ApplicationException(await response.Content.ReadAsStringAsync()); 
            return await response.Content.ReadFromJsonAsync<T>(); 
        }

        public async Task<TResult?> Post<TRequest, TResult>(string endpoint, TRequest request, CancellationToken cancellationToken = default)
        {
            var response = await _client.PostAsJsonAsync(endpoint, request,cancellationToken);
            if (!response.IsSuccessStatusCode) throw new ApplicationException(await response.Content.ReadAsStringAsync());
            return await response.Content.ReadFromJsonAsync<TResult>();
        }

        public async Task<TResult?> Post<TResult>(string endpoint, CancellationToken cancellationToken = default)
        {
            var response = await _client.PostAsJsonAsync(endpoint, new {},cancellationToken);
            if (!response.IsSuccessStatusCode) throw new ApplicationException(await response.Content.ReadAsStringAsync());
            return await response.Content.ReadFromJsonAsync<TResult>();
        }

        public async Task<TResult?> Put<TRequset, TResult>(string endpoint, TRequset requset, CancellationToken cancellationToken = default)
        {
            var response  = await _client.PutAsJsonAsync(endpoint, requset,cancellationToken);
            if(!response.IsSuccessStatusCode) throw new ApplicationException(await response.Content.ReadAsStringAsync());
            return await response.Content.ReadFromJsonAsync<TResult>();

        }

        public async Task<TResult?> Patch<TRequset, TResult>(string endpoint, TRequset requset, CancellationToken cancellationToken = default)
        {
            var response = await _client.PatchAsJsonAsync(endpoint, requset,cancellationToken);
            if (!response.IsSuccessStatusCode) throw new ApplicationException(await response.Content.ReadAsStringAsync());
            return await response.Content.ReadFromJsonAsync<TResult>();
        }

        public async Task<TResult?> Delete<TResult>(string endpoint, CancellationToken cancellationToken = default)
        {
            var response = await _client.DeleteAsync(endpoint, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new ApplicationException(error);
            }

            return await response.Content.ReadFromJsonAsync<TResult>();
        }

        public async Task<TResult?> PostFormFiles<TResult>(string endpoint,IFormFile file,CancellationToken cancellationToken=default)
        {
            using var content = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();
            content.Add(new StreamContent(stream), "File", file.FileName);

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = content
            };

            var response = await _client.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new ApplicationException(error);
            }

            return await response.Content.ReadFromJsonAsync<TResult>(cancellationToken : cancellationToken );

        }
    }
}
