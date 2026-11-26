using Unity.Collections;

namespace VirtualTexture.Clipmap;

public class ClipPageTempDatas
{
	public NativeList<int> AddPages;

	public NativeList<int> ClearPages;

	public NativeList<int> PendingPages;

	public NativeList<int> EvictPages;

	public NativeList<int> DrawPageIndices;

	public NativeList<int> FallbackPageIndices;
}
