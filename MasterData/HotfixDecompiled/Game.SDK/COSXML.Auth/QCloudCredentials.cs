namespace COSXML.Auth
{
	public class QCloudCredentials
	{
		public string SecretId { get; private set; }

		public string SignKey { get; private set; }

		public string KeyTime { get; private set; }

		public QCloudCredentials(string secretId, string signKey, string keyTime)
		{
			SecretId = secretId;
			SignKey = signKey;
			KeyTime = keyTime;
		}
	}
}
