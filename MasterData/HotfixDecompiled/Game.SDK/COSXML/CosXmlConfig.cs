namespace COSXML
{
	public sealed class CosXmlConfig
	{
		public sealed class Builder
		{
			internal string appid;

			internal string region;

			internal bool isHttps = true;

			internal HttpClientConfig.Builder httpClientConfigBuilder;

			internal bool isDebug;

			internal string endpointSuffix;

			internal string host;

			public Builder()
			{
				httpClientConfigBuilder = new HttpClientConfig.Builder();
			}

			public Builder SetAppid(string appid)
			{
				this.appid = appid;
				return this;
			}

			public Builder SetRegion(string region)
			{
				if (region == null || region == "")
				{
					throw new CosClientException(10000, "region cannot be empty");
				}
				if (region.Contains("@"))
				{
					throw new CosClientException(10000, "region中不能包含特殊字符@");
				}
				this.region = region;
				return this;
			}

			public Builder IsHttps(bool isHttps)
			{
				this.isHttps = isHttps;
				return this;
			}

			public Builder SetConnectionLimit(int connectionLimit)
			{
				httpClientConfigBuilder.SetConnectionLimit(connectionLimit);
				return this;
			}

			public Builder SetConnectionTimeoutMs(int connectionTimeoutMs)
			{
				httpClientConfigBuilder.SetConnectionTimeoutMs(connectionTimeoutMs);
				return this;
			}

			public Builder SetReadWriteTimeoutMs(int readWriteTimeoutMs)
			{
				httpClientConfigBuilder.SetReadWriteTimeoutMs(readWriteTimeoutMs);
				return this;
			}

			public Builder SetHttpKeepAlive(bool keepAlive)
			{
				httpClientConfigBuilder.SetHttpKeepAlive(keepAlive);
				return this;
			}

			public Builder SetProxyHost(string host)
			{
				httpClientConfigBuilder.SetProxyHost(host);
				return this;
			}

			public Builder SetProxyPort(int port)
			{
				httpClientConfigBuilder.SetProxyPort(port);
				return this;
			}

			public Builder SetProxyUserName(string userName)
			{
				httpClientConfigBuilder.SetProxyUserName(userName);
				return this;
			}

			public Builder SetProxyUserPassword(string password)
			{
				httpClientConfigBuilder.SetProxyUserPassword(password);
				return this;
			}

			public Builder SetProxyDomain(string domain)
			{
				httpClientConfigBuilder.SetProxyDomain(domain);
				return this;
			}

			public Builder SetAllowAutoRedirect(bool isAllow)
			{
				httpClientConfigBuilder.AllowAutoRedirect(isAllow);
				return this;
			}

			public Builder SetDebugLog(bool isDebug)
			{
				this.isDebug = isDebug;
				return this;
			}

			public Builder SetEndpointSuffix(string suffix)
			{
				endpointSuffix = suffix;
				return this;
			}

			public Builder SetHost(string host)
			{
				this.host = host;
				return this;
			}

			public CosXmlConfig Build()
			{
				return new CosXmlConfig(this);
			}
		}

		private HttpClientConfig httpConfig;

		private string appid;

		private string region;

		private bool isHttps = true;

		private bool isDebug;

		public string endpointSuffix { get; private set; }

		public string host { get; private set; }

		public string Appid => appid;

		public string Region => region;

		public bool IsHttps => isHttps;

		public HttpClientConfig HttpConfig => httpConfig;

		public bool IsDebugLog => isDebug;

		private CosXmlConfig(Builder builder)
		{
			appid = builder.appid;
			region = builder.region;
			isHttps = builder.isHttps;
			httpConfig = builder.httpClientConfigBuilder.Build();
			isDebug = builder.isDebug;
			endpointSuffix = builder.endpointSuffix;
			host = builder.host;
		}
	}
}
