using AzurEngine.Streaming.BRG;
using Unity.Collections;

namespace Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;

public class BrgDebugBakedDatas
{
	public NativeArray<Level> levelList;

	public NativeArray<int> levelStatus;

	public NativeArray<Tile> tileArr;

	public NativeHashMap<TileBaseInfo, int> tileCoordDict;

	public NativeArray<InstObj> instIdObjList;

	public InstObjSoA instObjSoA;

	public NativeArray<int> instObjIndexer;

	public NativeArray<LodData> lodDataList;

	public NativeArray<int> lodDataIndexer;

	public NativeArray<SubRendererData> subRendererDataList;

	public NativeArray<int> subRendererDataIndexer;

	public NativeArray<RangeFilter> rangeFilterList;

	public NativeArray<int> rangeFilterIndexer;

	public NativeArray<SubRendererData> shadowProxyList;

	public NativeArray<int> shadowProxyIndexer;
}
