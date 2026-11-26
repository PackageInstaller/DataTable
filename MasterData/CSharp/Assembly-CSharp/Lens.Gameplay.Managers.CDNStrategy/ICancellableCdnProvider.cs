using System;
using System.Threading;

namespace Lens.Gameplay.Managers.CDNStrategy;

public interface ICancellableCdnProvider
{
	void UploadToCdn(string uploadKey, byte[] data, CancellationToken cancellationToken, Action<string> success, Action<string> failed);
}
