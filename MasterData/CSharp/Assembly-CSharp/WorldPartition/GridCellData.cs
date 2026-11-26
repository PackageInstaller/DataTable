using System;
using Unity.Collections;

namespace WorldPartition;

public struct GridCellData : IDisposable
{
	public NativeArray<GridCellBoundsData> LoadingBoundsData;

	public NativeArray<GridCellBoundsData> CullingBoundsData;

	public NativeArray<int> NeighborStartIndices;

	public NativeArray<int> NeighborCounts;

	public NativeArray<int> NeighborIndices;

	public NativeArray<int> ParentGridCellIds;

	public NativeArray<int> ChildStartIndices;

	public NativeArray<int> ChildCounts;

	public NativeArray<int> ChildIndices;

	public NativeArray<GridCellCellInfo> GridCellInfos;

	public NativeArray<int> GridCellCellIndices;

	public int Count;

	public float CacheUnloadDelay;

	public bool HasHierarchy;

	public void Dispose()
	{
		if (LoadingBoundsData.IsCreated)
		{
			LoadingBoundsData.Dispose();
		}
		if (CullingBoundsData.IsCreated)
		{
			CullingBoundsData.Dispose();
		}
		if (NeighborStartIndices.IsCreated)
		{
			NeighborStartIndices.Dispose();
		}
		if (NeighborCounts.IsCreated)
		{
			NeighborCounts.Dispose();
		}
		if (NeighborIndices.IsCreated)
		{
			NeighborIndices.Dispose();
		}
		if (ParentGridCellIds.IsCreated)
		{
			ParentGridCellIds.Dispose();
		}
		if (ChildStartIndices.IsCreated)
		{
			ChildStartIndices.Dispose();
		}
		if (ChildCounts.IsCreated)
		{
			ChildCounts.Dispose();
		}
		if (ChildIndices.IsCreated)
		{
			ChildIndices.Dispose();
		}
		if (GridCellInfos.IsCreated)
		{
			GridCellInfos.Dispose();
		}
		if (GridCellCellIndices.IsCreated)
		{
			GridCellCellIndices.Dispose();
		}
	}
}
