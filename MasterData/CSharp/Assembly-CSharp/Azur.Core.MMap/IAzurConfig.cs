using Azur.Core.Collection;

namespace Azur.Core.MMap;

public interface IAzurConfig
{
	int pointerOffset { get; set; }

	bool isValidConfig { get; }

	Hash128Key fingerprint { get; }
}
