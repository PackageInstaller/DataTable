using System;
using Unity.Collections;

namespace WorldPartition;

public struct CellData : IDisposable
{
	public NativeArray<CellRuntimeInfo> CellInfos;

	public NativeArray<int> CellDataLayerIndices;

	public NativeArray<CellStateData> CellStates;

	public int Count;

	public void Dispose()
	{
		if (CellInfos.IsCreated)
		{
			CellInfos.Dispose();
		}
		if (CellDataLayerIndices.IsCreated)
		{
			CellDataLayerIndices.Dispose();
		}
		if (CellStates.IsCreated)
		{
			CellStates.Dispose();
		}
	}
}
