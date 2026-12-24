namespace COSXML.Auth
{
	public interface IQCloudSigner
	{
		void Sign(Request request, IQCloudSignSource qcloudSignSource, QCloudCredentials qcloudCredentials);
	}
}
