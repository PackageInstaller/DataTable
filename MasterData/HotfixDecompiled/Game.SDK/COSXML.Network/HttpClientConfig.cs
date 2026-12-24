namespace COSXML.Network
{
	public class HttpClientConfig
	{
		public class Builder
		{
			internal string userAgent = CosVersion.GetUserAgent();

			internal bool allowAutoRedirect = true;

			internal int connectionTimeoutMs = 45000;

			internal int readWriteTimeoutMs = 45000;

			internal int maxRetry = 3;

			internal int connectionLimit = 512;

			internal int proxyPort = -1;

			internal string proxyHost;

			internal string proxyUserName;

			internal string proxyUserPassword;

			internal string proxyDomain;

			internal bool keepAlive = true;

			public Builder AllowAutoRedirect(bool allow)
			{
				allowAutoRedirect = allow;
				return this;
			}

			public Builder SetConnectionLimit(int connectionLimit)
			{
				if (connectionLimit > 0)
				{
					this.connectionLimit = connectionLimit;
				}
				return this;
			}

			public Builder SetConnectionTimeoutMs(int connectionTimeoutMs)
			{
				if (connectionTimeoutMs > 0)
				{
					this.connectionTimeoutMs = connectionTimeoutMs;
				}
				return this;
			}

			public Builder SetReadWriteTimeoutMs(int readWriteTimeoutMs)
			{
				if (readWriteTimeoutMs > 0)
				{
					this.readWriteTimeoutMs = readWriteTimeoutMs;
				}
				return this;
			}

			public Builder SetProxyHost(string host)
			{
				proxyHost = host;
				return this;
			}

			public Builder SetProxyPort(int port)
			{
				proxyPort = port;
				return this;
			}

			public Builder SetProxyUserName(string userName)
			{
				proxyUserName = userName;
				return this;
			}

			public Builder SetProxyUserPassword(string password)
			{
				proxyUserPassword = password;
				return this;
			}

			public Builder SetProxyDomain(string domain)
			{
				proxyDomain = domain;
				return this;
			}

			public Builder SetHttpKeepAlive(bool keepAlive)
			{
				this.keepAlive = keepAlive;
				return this;
			}

			public Builder SetMaxRetry(int maxRetry)
			{
				this.maxRetry = maxRetry;
				return this;
			}

			public HttpClientConfig Build()
			{
				return new HttpClientConfig(this);
			}
		}

		private string userAgent;

		private bool allowAutoRedirect;

		private int connectionTimeoutMs;

		private int readWriteTimeoutMs;

		private int maxRetry;

		private int connectionLimit;

		private string proxyHost;

		private int proxyPort;

		private string proxyUserName;

		private string proxyUserPassword;

		private string proxyDomain;

		private bool keepAlive;

		public string UserAgnet => userAgent;

		public bool AllowAutoRedirect => allowAutoRedirect;

		public int ConnectionTimeoutMs => connectionTimeoutMs;

		public int ReadWriteTimeoutMs => readWriteTimeoutMs;

		public int ConnectionLimit => connectionLimit;

		public string ProxyHost => proxyHost;

		public int ProxyPort => proxyPort;

		public string ProxyUserName => proxyUserName;

		public string ProxyUserPassword => proxyUserPassword;

		public string ProxyDomain => proxyDomain;

		public bool KeepAlive => keepAlive;

		public int MaxRetry => maxRetry;

		private HttpClientConfig(Builder builder)
		{
			userAgent = builder.userAgent;
			allowAutoRedirect = builder.allowAutoRedirect;
			connectionTimeoutMs = builder.connectionTimeoutMs;
			readWriteTimeoutMs = builder.readWriteTimeoutMs;
			maxRetry = builder.maxRetry;
			connectionLimit = builder.connectionLimit;
			proxyHost = builder.proxyHost;
			proxyPort = builder.proxyPort;
			proxyUserName = builder.proxyUserName;
			proxyUserPassword = builder.proxyUserPassword;
			proxyDomain = builder.proxyDomain;
			keepAlive = builder.keepAlive;
		}
	}
}
