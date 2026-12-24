namespace Exceptionless.Models.Data
{
	public class RequestInfo : IData
	{
		public static class KnownDataKeys
		{
			public const string Browser = "@browser";

			public const string BrowserVersion = "@browser_version";

			public const string BrowserMajorVersion = "@browser_major_version";

			public const string Device = "@device";

			public const string OS = "@os";

			public const string OSVersion = "@os_version";

			public const string OSMajorVersion = "@os_major_version";

			public const string IsBot = "@is_bot";
		}

		private static readonly ISet<string> _cookieHashCodeExclusions = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "__LastReferenceId" };

		public string UserAgent { get; set; }

		public string HttpMethod { get; set; }

		public bool IsSecure { get; set; }

		public string Host { get; set; }

		public int Port { get; set; }

		public string Path { get; set; }

		public string Referrer { get; set; }

		public string ClientIpAddress { get; set; }

		public Dictionary<string, string> Cookies { get; set; }

		public object PostData { get; set; }

		public Dictionary<string, string> QueryString { get; set; }

		public DataDictionary Data { get; set; }

		public RequestInfo()
		{
			Data = new DataDictionary();
			Cookies = new Dictionary<string, string>();
			QueryString = new Dictionary<string, string>();
		}

		protected bool Equals(RequestInfo other)
		{
			if (string.Equals(UserAgent, other.UserAgent) && string.Equals(HttpMethod, other.HttpMethod) && IsSecure == other.IsSecure && string.Equals(Host, other.Host) && Port == other.Port && string.Equals(Path, other.Path) && string.Equals(Referrer, other.Referrer) && string.Equals(ClientIpAddress, other.ClientIpAddress) && Cookies.CollectionEquals(other.Cookies) && QueryString.CollectionEquals(other.QueryString))
			{
				return object.Equals(Data, other.Data);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((RequestInfo)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((((((((((((((UserAgent != null) ? UserAgent.GetHashCode() : 0) * 397) ^ ((HttpMethod != null) ? HttpMethod.GetHashCode() : 0)) * 397) ^ IsSecure.GetHashCode()) * 397) ^ ((Host != null) ? Host.GetHashCode() : 0)) * 397) ^ Port) * 397) ^ ((Path != null) ? Path.GetHashCode() : 0)) * 397) ^ ((Referrer != null) ? Referrer.GetHashCode() : 0)) * 397) ^ ((ClientIpAddress != null) ? ClientIpAddress.GetHashCode() : 0)) * 397) ^ ((Cookies != null) ? Cookies.GetCollectionHashCode(_cookieHashCodeExclusions) : 0)) * 397) ^ ((QueryString != null) ? QueryString.GetCollectionHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0);
		}
	}
}
