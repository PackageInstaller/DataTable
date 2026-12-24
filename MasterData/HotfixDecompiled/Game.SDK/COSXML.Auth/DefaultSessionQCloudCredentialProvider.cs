namespace COSXML.Auth
{
	public class DefaultSessionQCloudCredentialProvider : QCloudCredentialProvider
	{
		private string tmpSecretId;

		private string tmpSecretKey;

		private string keyTime;

		private string token;

		public DefaultSessionQCloudCredentialProvider(string tmpSecretId, string tmpSecretKey, long tmpExpiredTime, string sessionToken)
			: this(tmpSecretId, tmpSecretKey, TimeUtils.GetCurrentTime(TimeUnit.Seconds), tmpExpiredTime, sessionToken)
		{
		}

		public DefaultSessionQCloudCredentialProvider(string tmpSecretId, string tmpSecretKey, long keyStartTimeSecond, long tmpExpiredTime, string sessionToken)
		{
			this.tmpSecretId = tmpSecretId;
			this.tmpSecretKey = tmpSecretKey;
			keyTime = $"{keyStartTimeSecond};{tmpExpiredTime}";
			token = sessionToken;
		}

		public override QCloudCredentials GetQCloudCredentials()
		{
			if (IsNeedUpdateNow())
			{
				Refresh();
			}
			if (tmpSecretId == null)
			{
				throw new CosClientException(10001, "secretId == null");
			}
			if (tmpSecretKey == null)
			{
				throw new CosClientException(10001, "secretKey == null");
			}
			if (keyTime == null)
			{
				throw new CosClientException(10001, "keyTime == null");
			}
			string hamcSha1ToHexString = DigestUtils.GetHamcSha1ToHexString(keyTime, Encoding.UTF8, tmpSecretKey, Encoding.UTF8);
			return new SessionQCloudCredentials(tmpSecretId, hamcSha1ToHexString, token, keyTime);
		}

		public override void Refresh()
		{
			QLog.Debug("DefaultSessionQCloudCredentialProvider", "need to update QCloudCredentials");
		}

		public bool IsNeedUpdateNow()
		{
			if (string.IsNullOrEmpty(keyTime) || string.IsNullOrEmpty(tmpSecretId) || string.IsNullOrEmpty(tmpSecretKey) || string.IsNullOrEmpty(token))
			{
				return true;
			}
			int num = keyTime.IndexOf(';');
			long result = -1L;
			long.TryParse(keyTime.Substring(num + 1), out result);
			long currentTime = TimeUtils.GetCurrentTime(TimeUnit.Seconds);
			if (result <= currentTime)
			{
				return true;
			}
			return false;
		}

		public void SetQCloudCredential(string tmpSecretId, string tmpSecretKey, string tmpkeyTime, string sessionToken)
		{
			this.tmpSecretId = tmpSecretId;
			this.tmpSecretKey = tmpSecretKey;
			token = sessionToken;
			keyTime = tmpkeyTime;
		}
	}
}
