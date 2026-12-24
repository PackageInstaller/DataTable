namespace COSXML.Auth
{
	public sealed class CosXmlSigner : IQCloudSigner
	{
		public void Sign(Request request, IQCloudSignSource qcloudSignSource, QCloudCredentials qcloudCredentials)
		{
			if (request == null)
			{
				throw new ArgumentNullException("Request == null");
			}
			if (qcloudCredentials == null)
			{
				throw new ArgumentNullException("QCloudCredentials == null");
			}
			if (qcloudSignSource == null || !(qcloudSignSource is CosXmlSignSourceProvider))
			{
				throw new ArgumentNullException("CosXmlSourceProvider == null");
			}
			CosXmlSignSourceProvider cosXmlSignSourceProvider = (CosXmlSignSourceProvider)qcloudSignSource;
			string text = cosXmlSignSourceProvider.GetSignTime();
			if (text == null)
			{
				text = qcloudCredentials.KeyTime;
				cosXmlSignSourceProvider.SetSignTime(text);
			}
			string hamcSha1ToHexString = DigestUtils.GetHamcSha1ToHexString(cosXmlSignSourceProvider.Source(request), Encoding.UTF8, qcloudCredentials.SignKey, Encoding.UTF8);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("q-sign-algorithm").Append('=').Append("sha1")
				.Append('&')
				.Append("q-ak")
				.Append('=')
				.Append(qcloudCredentials.SecretId)
				.Append('&')
				.Append("q-sign-time")
				.Append('=')
				.Append(text)
				.Append('&')
				.Append("q-key-time")
				.Append('=')
				.Append(qcloudCredentials.KeyTime)
				.Append('&')
				.Append("q-header-list")
				.Append('=')
				.Append(cosXmlSignSourceProvider.GetHeaderList())
				.Append('&')
				.Append("q-url-param-list")
				.Append('=')
				.Append(cosXmlSignSourceProvider.GetParameterList())
				.Append('&')
				.Append("q-signature")
				.Append('=')
				.Append(hamcSha1ToHexString);
			string text2 = stringBuilder.ToString();
			request.AddHeader("Authorization", text2);
			if (qcloudCredentials is SessionQCloudCredentials)
			{
				request.AddHeader("x-cos-security-token", ((SessionQCloudCredentials)qcloudCredentials).Token);
			}
			if (cosXmlSignSourceProvider.onGetSign != null)
			{
				cosXmlSignSourceProvider.onGetSign(request, text2);
			}
		}

		public static string GenerateSign(string method, string path, Dictionary<string, string> queryParameters, Dictionary<string, string> headers, string signTime, string keyTime, QCloudCredentials qcloudCredentials)
		{
			if (qcloudCredentials == null)
			{
				throw new ArgumentNullException("QCloudCredentials == null");
			}
			CosXmlSignSourceProvider cosXmlSignSourceProvider = new CosXmlSignSourceProvider();
			if (signTime == null)
			{
				signTime = qcloudCredentials.KeyTime;
			}
			if (keyTime == null)
			{
				keyTime = qcloudCredentials.KeyTime;
			}
			cosXmlSignSourceProvider.SetSignTime(signTime);
			if (headers != null)
			{
				foreach (string key in headers.Keys)
				{
					cosXmlSignSourceProvider.AddHeaderKey(key);
				}
			}
			if (queryParameters != null)
			{
				foreach (string key2 in queryParameters.Keys)
				{
					cosXmlSignSourceProvider.AddParameterKey(key2);
				}
			}
			string hamcSha1ToHexString = DigestUtils.GetHamcSha1ToHexString(cosXmlSignSourceProvider.GenerateSource(method, path, queryParameters, headers), Encoding.UTF8, qcloudCredentials.SignKey, Encoding.UTF8);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("q-sign-algorithm").Append('=').Append("sha1")
				.Append('&')
				.Append("q-ak")
				.Append('=')
				.Append(qcloudCredentials.SecretId)
				.Append('&')
				.Append("q-sign-time")
				.Append('=')
				.Append(cosXmlSignSourceProvider.GetSignTime())
				.Append('&')
				.Append("q-key-time")
				.Append('=')
				.Append(keyTime)
				.Append('&')
				.Append("q-header-list")
				.Append('=')
				.Append(cosXmlSignSourceProvider.GetHeaderList())
				.Append('&')
				.Append("q-url-param-list")
				.Append('=')
				.Append(cosXmlSignSourceProvider.GetParameterList())
				.Append('&')
				.Append("q-signature")
				.Append('=')
				.Append(hamcSha1ToHexString);
			if (qcloudCredentials is SessionQCloudCredentials)
			{
				stringBuilder.Append("&").Append("x-cos-security-token").Append("=")
					.Append(((SessionQCloudCredentials)qcloudCredentials).Token);
			}
			return stringBuilder.ToString();
		}
	}
}
