using System;
using Unity.Collections;

namespace AzurEngine.Streaming.BRG.WP;

public class CellBrgRuntimeData : IDisposable
{
	public int CellIndex;

	public NativeArray<InstObjCulling> InstObjCulling;

	public NativeArray<InstObjLod> InstObjLod;

	public NativeArray<InstObjMeta> InstObjMeta;

	public NativeArray<InstObjTransform> InstObjTransform;

	public int InstObjCount;

	public NativeArray<LodData> LodDataList;

	public NativeArray<int> LodDataIndexer;

	public NativeArray<SubRendererData> SubRendererDataList;

	public NativeArray<int> SubRendererDataIndexer;

	public NativeArray<RangeFilter> RangeFilterList;

	public NativeArray<int> RangeFilterIndexer;

	public NativeArray<SubRendererData> ShadowProxyList;

	public NativeArray<int> ShadowProxyIndexer;

	public void Dispose()
	{
		UnityContainerUtils.SafeDispose(ref InstObjCulling);
		UnityContainerUtils.SafeDispose(ref InstObjLod);
		UnityContainerUtils.SafeDispose(ref InstObjMeta);
		UnityContainerUtils.SafeDispose(ref InstObjTransform);
		UnityContainerUtils.SafeDispose(ref LodDataList);
		UnityContainerUtils.SafeDispose(ref LodDataIndexer);
		UnityContainerUtils.SafeDispose(ref SubRendererDataList);
		UnityContainerUtils.SafeDispose(ref SubRendererDataIndexer);
		UnityContainerUtils.SafeDispose(ref RangeFilterList);
		UnityContainerUtils.SafeDispose(ref RangeFilterIndexer);
		UnityContainerUtils.SafeDispose(ref ShadowProxyList);
		UnityContainerUtils.SafeDispose(ref ShadowProxyIndexer);
		InstObjCount = 0;
	}
}
