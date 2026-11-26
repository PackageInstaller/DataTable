using AzurEngine.Streaming.BRG;
using Unity.Collections;

namespace Azur.Gameplay.World.BRG;

public struct BRGProviderData
{
	public NativeList<AoiPrototype> AoiPrototypeList;

	public NativeList<LodData> LodDataList;

	public NativeList<RendererData> RendererDataList;

	public NativeList<SubRendererData> SubRendererDataList;

	public NativeList<RangeFilter> RangeFilterList;
}
