namespace Exceptionless.Submission
{
	public sealed class GzipContent : HttpContent
	{
		private readonly HttpContent _httpContent;

		public GzipContent(HttpContent httpContent)
		{
			if (httpContent == null)
			{
				throw new ArgumentNullException("httpContent");
			}
			_httpContent = httpContent;
			Headers.ContentEncoding.Add("gzip");
			foreach (KeyValuePair<string, IEnumerable<string>> header in _httpContent.Headers)
			{
				Headers.TryAddWithoutValidation(header.Key, header.Value);
			}
		}

		protected override bool TryComputeLength(out long length)
		{
			length = -1L;
			return false;
		}

		protected override async Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			using Stream compressedStream = new GZipStream(stream, CompressionMode.Compress, leaveOpen: true);
			await _httpContent.CopyToAsync(compressedStream).ConfigureAwait(continueOnCapturedContext: false);
		}
	}
}
