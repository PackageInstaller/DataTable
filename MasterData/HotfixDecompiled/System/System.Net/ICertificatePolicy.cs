namespace System.Net
{
	public interface ICertificatePolicy
	{
		bool CheckValidationResult(ServicePoint srvPoint, System.Security.Cryptography.X509Certificates.X509Certificate certificate, WebRequest request, int certificateProblem);
	}
}
