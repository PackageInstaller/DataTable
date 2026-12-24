namespace Exceptionless
{
	public class CertificateData
	{
		public X509Certificate2 Certificate { get; }

		public X509Chain Chain { get; }

		public SslPolicyErrors SslPolicyErrors { get; }

		public HttpRequestMessage Request { get; }

		public CertificateData(HttpRequestMessage request, X509Certificate2 certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
			: this(chain, sslPolicyErrors)
		{
			Request = request;
			Certificate = certificate;
		}

		private CertificateData(X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			Chain = chain;
			SslPolicyErrors = sslPolicyErrors;
		}
	}
}
