namespace COSXML.Auth
{
	public class SessionQCloudCredentials : QCloudCredentials
	{
		public string Token { get; private set; }

		public SessionQCloudCredentials(string secretId, string signKey, string token, string keyTime)
			: base(secretId, signKey, keyTime)
		{
			Token = token;
		}
	}
}
