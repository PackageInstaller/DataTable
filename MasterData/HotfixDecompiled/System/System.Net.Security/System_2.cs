namespace System.Net.Security
{
	internal delegate System.Security.Cryptography.X509Certificates.X509Certificate LocalCertSelectionCallback(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers);
}
