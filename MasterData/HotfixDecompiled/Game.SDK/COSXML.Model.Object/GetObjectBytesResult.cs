namespace COSXML.Model.Object
{
	public sealed class GetObjectBytesResult : CosResult
	{
		public string eTag;

		public byte[] content;

		private OnProgressCallback progressCallback;

		internal override void ExternInfo(CosRequest cosRequest)
		{
			base.ExternInfo(cosRequest);
			GetObjectBytesRequest getObjectBytesRequest = cosRequest as GetObjectBytesRequest;
			progressCallback = getObjectBytesRequest.GetCosProgressCallback();
		}

		internal override void InternalParseResponseHeaders()
		{
			responseHeaders.TryGetValue("ETag", out var value);
			if (value != null && value.Count > 0)
			{
				eTag = value[0];
			}
		}

		internal override void ParseResponseBody(Stream inputStream, string contentType, long contentLength)
		{
			content = new byte[contentLength];
			int num = 0;
			while (num < contentLength)
			{
				int num2 = inputStream.Read(content, num, (int)Math.Min(2048L, contentLength - num));
				num += num2;
				if (progressCallback != null)
				{
					progressCallback(num, content.Length);
				}
			}
		}
	}
}
