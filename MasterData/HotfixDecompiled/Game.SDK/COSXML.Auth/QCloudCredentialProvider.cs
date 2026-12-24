namespace COSXML.Auth
{
	public abstract class QCloudCredentialProvider
	{
		public virtual QCloudCredentials GetQCloudCredentials()
		{
			return null;
		}

		public abstract void Refresh();

		public virtual QCloudCredentials GetQCloudCredentialsWithRequest(Request request)
		{
			return null;
		}

		public QCloudCredentials GetQCloudCredentialsCompat(Request request)
		{
			QCloudCredentials qCloudCredentials = GetQCloudCredentialsWithRequest(request);
			if (qCloudCredentials == null)
			{
				qCloudCredentials = GetQCloudCredentials();
			}
			return qCloudCredentials;
		}
	}
}
