namespace COSXML.Network
{
	public sealed class Request
	{
		private static string TAG = "Request";

		private string method;

		private HttpUrl url;

		private Dictionary<string, string> headers;

		private RequestBody body;

		private object tag;

		private bool isHttps;

		private string userAgent;

		private string host;

		private string urlString;

		private HttpWebRequest realeHttpRequest;

		public OnNotifyGetResponse onNotifyGetResponse;

		public string Method
		{
			get
			{
				return method;
			}
			set
			{
				method = value;
			}
		}

		public bool IsHttps
		{
			get
			{
				return isHttps;
			}
			set
			{
				isHttps = value;
			}
		}

		public string UserAgent
		{
			get
			{
				if (userAgent != null)
				{
					return userAgent;
				}
				return CosVersion.GetUserAgent();
			}
			set
			{
				userAgent = value;
			}
		}

		public string Host
		{
			get
			{
				if (host != null)
				{
					return host;
				}
				return url.Host;
			}
			set
			{
				host = value;
			}
		}

		public HttpUrl Url
		{
			get
			{
				return url;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("httpUrl == null");
				}
				url = value;
			}
		}

		public string RequestUrlString
		{
			get
			{
				if (urlString == null)
				{
					urlString = url.ToString();
				}
				return urlString;
			}
			set
			{
				urlString = value;
			}
		}

		public Dictionary<string, string> Headers
		{
			get
			{
				return headers;
			}
			private set
			{
			}
		}

		public RequestBody Body
		{
			get
			{
				return body;
			}
			set
			{
				body = value;
			}
		}

		public Request()
		{
			headers = new Dictionary<string, string>();
			onNotifyGetResponse = HandleGetResponse;
		}

		public void AddHeader(string name, string value)
		{
			try
			{
				headers.Add(name, value);
			}
			catch (ArgumentNullException)
			{
				QLog.Debug(TAG, "AddHeader: name is null");
			}
			catch (ArgumentException)
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (!string.IsNullOrEmpty(headers[name]))
					{
						headers[name] = headers[name] + "," + value;
					}
					else
					{
						headers[name] = value;
					}
				}
			}
		}

		private void HandleGetResponse()
		{
			if (body != null)
			{
				body.OnNotifyGetResponse();
			}
		}

		public void BindHttpWebRequest(HttpWebRequest httpWebRequest)
		{
			realeHttpRequest = httpWebRequest;
		}

		public void Cancel()
		{
			if (realeHttpRequest != null)
			{
				realeHttpRequest.Abort();
			}
		}
	}
}
