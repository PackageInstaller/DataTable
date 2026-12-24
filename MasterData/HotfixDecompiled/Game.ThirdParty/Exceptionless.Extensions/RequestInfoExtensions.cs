namespace Exceptionless.Extensions
{
	public static class RequestInfoExtensions
	{
		private static readonly char[] _uriRfc3986CharsToEscape = new char[5] { '!', '*', '\'', '(', ')' };

		public static string GetFullPath(this RequestInfo requestInfo, bool includeHttpMethod = false, bool includeHost = true, bool includeQueryString = true)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (includeHttpMethod)
			{
				stringBuilder.Append(requestInfo.HttpMethod).Append(" ");
			}
			if (includeHost)
			{
				stringBuilder.Append(requestInfo.IsSecure ? "https://" : "http://");
				stringBuilder.Append(requestInfo.Host);
				if (requestInfo.Port != 80 && requestInfo.Port != 443)
				{
					stringBuilder.Append(":").Append(requestInfo.Port);
				}
			}
			if (!requestInfo.Path.StartsWith("/"))
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(requestInfo.Path);
			if (includeQueryString && requestInfo.QueryString.Count > 0)
			{
				stringBuilder.Append("?").Append(CreateQueryString(requestInfo.QueryString));
			}
			return stringBuilder.ToString();
		}

		private static string CreateQueryString(IEnumerable<KeyValuePair<string, string>> args)
		{
			if (args == null)
			{
				return string.Empty;
			}
			if (!args.Any())
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(args.Count() * 10);
			foreach (KeyValuePair<string, string> arg in args)
			{
				if (!string.IsNullOrEmpty(arg.Key) || arg.Value != null)
				{
					if (!string.IsNullOrEmpty(arg.Key))
					{
						stringBuilder.Append(Uri.EscapeDataString(arg.Key));
						stringBuilder.Append('=');
					}
					if (arg.Value != null)
					{
						stringBuilder.Append(EscapeUriDataStringRfc3986(arg.Value));
					}
					stringBuilder.Append('&');
				}
			}
			stringBuilder.Length--;
			return stringBuilder.ToString();
		}

		private static string EscapeUriDataStringRfc3986(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return value;
		}
	}
}
