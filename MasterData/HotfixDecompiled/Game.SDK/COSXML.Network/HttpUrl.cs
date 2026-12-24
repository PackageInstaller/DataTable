namespace COSXML.Network
{
	public sealed class HttpUrl
	{
		private string scheme;

		private string userName = "";

		private string userPwd = "";

		private string host;

		private int port = -1;

		private string path = "/";

		private Dictionary<string, string> queryParameters;

		private string fragment;

		public string Scheme
		{
			get
			{
				return scheme;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("scheme == null");
				}
				if (value.Equals("http", StringComparison.OrdinalIgnoreCase))
				{
					scheme = "http";
					return;
				}
				if (value.Equals("https", StringComparison.OrdinalIgnoreCase))
				{
					scheme = "https";
					return;
				}
				throw new ArgumentException("unexpected scheme: " + scheme);
			}
		}

		public string UserName
		{
			get
			{
				return userName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("userName == null");
				}
				userName = value;
			}
		}

		public string UserPassword
		{
			get
			{
				return userPwd;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("userPwd == null");
				}
				userPwd = value;
			}
		}

		public string Host
		{
			get
			{
				return host;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("host == null");
				}
				host = value;
			}
		}

		public int Port
		{
			get
			{
				return port;
			}
			set
			{
				if (value <= 0 || value >= 65535)
				{
					throw new ArgumentException("unexpected port: " + port);
				}
				port = value;
			}
		}

		public string Path
		{
			get
			{
				return path;
			}
			set
			{
				if (value != null)
				{
					path = value;
				}
			}
		}

		public string Fragment
		{
			get
			{
				return fragment;
			}
			set
			{
				fragment = value;
			}
		}

		public HttpUrl()
		{
			queryParameters = new Dictionary<string, string>();
		}

		public void SetQueryParameters(Dictionary<string, string> queryParameters)
		{
			if (queryParameters == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> queryParameter in queryParameters)
			{
				this.queryParameters.Add(queryParameter.Key, queryParameter.Value);
			}
		}

		public Dictionary<string, string> GetQueryParameters()
		{
			return queryParameters;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(scheme).Append("://");
			if (userName != string.Empty || userPwd != string.Empty)
			{
				stringBuilder.Append(userName);
				if (userPwd != string.Empty)
				{
					stringBuilder.Append(':').Append(userPwd);
				}
				stringBuilder.Append('@');
			}
			if (host.IndexOf(':') != -1)
			{
				stringBuilder.Append('[').Append(host).Append(']');
			}
			else
			{
				stringBuilder.Append(host);
			}
			int num = EffecivePort();
			if (num != DefaultPort(scheme))
			{
				stringBuilder.Append(':').Append(num);
			}
			stringBuilder.Append(path);
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (KeyValuePair<string, string> queryParameter in queryParameters)
			{
				stringBuilder2.Append(queryParameter.Key);
				if (!string.IsNullOrEmpty(queryParameter.Value))
				{
					stringBuilder2.Append('=').Append(queryParameter.Value);
				}
				stringBuilder2.Append('&');
			}
			string text = stringBuilder2.ToString();
			if (text.EndsWith("&"))
			{
				text = text.Remove(text.Length - 1);
				stringBuilder.Append('?');
				stringBuilder.Append(text);
			}
			if (fragment != null)
			{
				stringBuilder.Append('#').Append(fragment);
			}
			return stringBuilder.ToString();
		}

		public int EffecivePort()
		{
			if (port == -1)
			{
				return DefaultPort(scheme);
			}
			return port;
		}

		private int DefaultPort(string scheme)
		{
			if (scheme.Equals("http", StringComparison.OrdinalIgnoreCase))
			{
				return 80;
			}
			if (scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
			{
				return 443;
			}
			return -1;
		}
	}
}
