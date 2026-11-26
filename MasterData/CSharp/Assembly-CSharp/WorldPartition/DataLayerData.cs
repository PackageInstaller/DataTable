using System;
using Unity.Collections;

namespace WorldPartition;

public struct DataLayerData : IDisposable
{
	public NativeArray<DataLayerState> RequestedStates;

	public NativeArray<DataLayerState> EffectiveStates;

	public NativeArray<int> ParentDataLayerIndices;

	public NativeArray<int> DepthSortedIndices;

	public bool HasDataLayerHierarchy;

	public int Count;

	public void Dispose()
	{
		if (RequestedStates.IsCreated)
		{
			RequestedStates.Dispose();
		}
		if (EffectiveStates.IsCreated)
		{
			EffectiveStates.Dispose();
		}
		if (ParentDataLayerIndices.IsCreated)
		{
			ParentDataLayerIndices.Dispose();
		}
		if (DepthSortedIndices.IsCreated)
		{
			DepthSortedIndices.Dispose();
		}
	}
}
