namespace Exceptionless.Extensions
{
	internal static class HttpClientExtensions
	{
		public static void AddAuthorizationHeader(this HttpClient client, string apiKey)
		{
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
		}
	}
}
