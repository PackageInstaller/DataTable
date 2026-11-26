using System;

namespace Lens.Gameplay.Managers.CDNStrategy;

public interface ICdnProvider
{
	string cdnType { get; }

	ICdnSigner cdnSigner { get; }

	void InitProvider();

	void DownloadFromCdn(string keyPath, Action<byte[]> success, Action<string> failed);

	void UploadToCdn(string uploadKey, byte[] data, Action<string> success, Action<string> failed);

	void UploadToCdnByCustom(string uploadKey, byte[] data, Action<string> success, Action<string> failed, string fileName = "", string bucket = "", string contentType = "");
}
