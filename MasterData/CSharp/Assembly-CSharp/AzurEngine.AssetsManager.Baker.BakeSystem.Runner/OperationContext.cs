using Cache;
using P4;

namespace AzurEngine.AssetsManager.Baker.BakeSystem.Runner;

public sealed class OperationContext
{
	public HashCache Cache { get; set; }

	public P4StateService P4 { get; set; }
}
