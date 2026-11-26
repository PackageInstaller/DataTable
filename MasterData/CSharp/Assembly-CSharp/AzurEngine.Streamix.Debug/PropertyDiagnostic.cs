using AzurEngine.Streamix.Core;

namespace AzurEngine.Streamix.Debug;

public struct PropertyDiagnostic
{
	public DirtyFlags DirtyFlags;

	public bool HasDrawRenderInfos;

	public int DrawRenderInfoCount;

	public string Detail;
}
