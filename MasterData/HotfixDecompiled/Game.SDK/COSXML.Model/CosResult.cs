namespace COSXML.Model
{
	public class CosResult
	{
		public int httpCode;

		public string httpMessage;

		public Dictionary<string, List<string>> responseHeaders;

		public string Key { get; protected set; }

		public string RawContentBodyString { get; set; }

		public bool IsSuccessful()
		{
			if (httpCode >= 200)
			{
				return httpCode < 300;
			}
			return false;
		}

		internal virtual void ExternInfo(CosRequest cosRequest)
		{
			if (cosRequest is ObjectRequest)
			{
				Key = ((ObjectRequest)cosRequest).Key;
			}
		}

		internal virtual void InternalParseResponseHeaders()
		{
		}

		internal virtual void ParseResponseBody(Stream inputStream, string contentType, long contentLength)
		{
		}

		public virtual string GetResultInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(httpCode).Append(" ").Append(httpMessage)
				.Append("\n");
			if (responseHeaders != null)
			{
				foreach (KeyValuePair<string, List<string>> responseHeader in responseHeaders)
				{
					stringBuilder.Append(responseHeader.Key).Append(": ").Append(responseHeader.Value[0])
						.Append("\n");
				}
			}
			return stringBuilder.ToString();
		}
	}
}
