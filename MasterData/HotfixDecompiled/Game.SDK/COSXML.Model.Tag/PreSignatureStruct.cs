namespace COSXML.Model.Tag
{
	public sealed class PreSignatureStruct
	{
		public string appid;

		public string bucket;

		public string region;

		public string host;

		public string key;

		public bool isHttps;

		public bool signHost;

		public string httpMethod;

		public Dictionary<string, string> queryParameters;

		public Dictionary<string, string> headers;

		public long signDurationSecond;

		public long keyDurationSecond;
	}
}
