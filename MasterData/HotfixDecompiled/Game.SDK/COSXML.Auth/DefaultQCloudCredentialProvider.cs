namespace COSXML.Auth
{
	public class DefaultQCloudCredentialProvider : QCloudCredentialProvider
	{
		private string secretId;

		private string secretKey;

		private long keyTimDuration;

		public DefaultQCloudCredentialProvider(string secretId, string secretKey, long keyDurationSecond)
		{
			if (secretId == null || secretId.Length == 0)
			{
				throw new CosClientException(10000, "secretId is null or length is zero");
			}
			if (secretKey == null || secretKey.Length == 0)
			{
				throw new CosClientException(10000, "secretKey is null or length is zero");
			}
			this.secretId = secretId.Trim();
			this.secretKey = secretKey.Trim();
			keyTimDuration = keyDurationSecond;
		}

		public override QCloudCredentials GetQCloudCredentials()
		{
			long currentTime = TimeUtils.GetCurrentTime(TimeUnit.Seconds);
			long num = currentTime + keyTimDuration;
			string text = $"{currentTime};{num}";
			if (secretId == null)
			{
				throw new CosClientException(10001, "secretId == null");
			}
			if (secretKey == null)
			{
				throw new CosClientException(10001, "secretKey == null");
			}
			string hamcSha1ToHexString = DigestUtils.GetHamcSha1ToHexString(text, Encoding.UTF8, secretKey, Encoding.UTF8);
			return new QCloudCredentials(secretId, hamcSha1ToHexString, text);
		}

		public override void Refresh()
		{
			QLog.Debug("DefaultQCloudCredentialProvider", "need to update QCloudCredentials");
		}
	}
}
