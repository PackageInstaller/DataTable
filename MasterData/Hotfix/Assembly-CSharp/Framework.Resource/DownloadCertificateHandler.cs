using UnityEngine.Networking;

namespace Framework.Resource;

public class DownloadCertificateHandler : CertificateHandler
{
	protected override bool ValidateCertificate(byte[] certificateData)
	{
		return true;
	}
}
