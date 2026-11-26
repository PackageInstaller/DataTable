using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace WorldPartition;

public class RuntimeDataProvider : IDisposable
{
	public GridCellData GridCell;

	public CellData Cell;

	public DataLayerData DataLayer;

	private bool disposed;

	public unsafe void LoadFromBytes(byte[] data)
	{
		fixed (byte* ptr = data)
		{
			int num = 0;
			RuntimeDataHeader runtimeDataHeader = *(RuntimeDataHeader*)(ptr + num);
			num += UnsafeUtility.SizeOf<RuntimeDataHeader>();
			GridCell.Count = runtimeDataHeader.GridCellCount;
			GridCell.CacheUnloadDelay = runtimeDataHeader.CacheUnloadDelay;
			Cell.Count = runtimeDataHeader.CellCount;
			DataLayer.Count = runtimeDataHeader.DataLayerCount;
			GridCell.LoadingBoundsData = ReadStructArray<GridCellBoundsData>(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.CullingBoundsData = ReadStructArray<GridCellBoundsData>(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.NeighborStartIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.NeighborCounts = ReadIntArray(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.NeighborIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.NeighborTotalCount);
			GridCell.ParentGridCellIds = ReadIntArray(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.ChildStartIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.ChildCounts = ReadIntArray(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.ChildIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.ChildTotalCount);
			Cell.CellInfos = ReadStructArray<CellRuntimeInfo>(ptr, ref num, runtimeDataHeader.CellCount);
			Cell.CellDataLayerIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.CellDataLayerTotalCount);
			GridCell.GridCellInfos = ReadStructArray<GridCellCellInfo>(ptr, ref num, runtimeDataHeader.GridCellCount);
			GridCell.GridCellCellIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.GridCellCellTotalCount);
			DataLayer.RequestedStates = ReadStructArray<DataLayerState>(ptr, ref num, runtimeDataHeader.DataLayerCount);
			DataLayer.EffectiveStates = new NativeArray<DataLayerState>(DataLayer.RequestedStates, Allocator.Persistent);
			DataLayer.ParentDataLayerIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.DataLayerCount);
			DataLayer.DepthSortedIndices = ReadIntArray(ptr, ref num, runtimeDataHeader.DataLayerCount);
			DataLayer.HasDataLayerHierarchy = false;
			for (int i = 0; i < runtimeDataHeader.DataLayerCount; i++)
			{
				if (DataLayer.ParentDataLayerIndices.get_Item(i) >= 0)
				{
					DataLayer.HasDataLayerHierarchy = true;
					break;
				}
			}
			GridCell.HasHierarchy = false;
			for (int j = 0; j < runtimeDataHeader.GridCellCount; j++)
			{
				if (GridCell.ParentGridCellIds.get_Item(j) >= 0)
				{
					GridCell.HasHierarchy = true;
					break;
				}
			}
			Cell.CellStates = new NativeArray<CellStateData>(Cell.Count, Allocator.Persistent);
		}
	}

	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			GridCell.Dispose();
			Cell.Dispose();
			DataLayer.Dispose();
		}
	}

	private unsafe static NativeArray<T> ReadStructArray<T>(byte* ptr, ref int offset, int count) where T : unmanaged
	{
		NativeArray<T> nativeArray = new NativeArray<T>(count, Allocator.Persistent);
		int num = count * UnsafeUtility.SizeOf<T>();
		if (num > 0)
		{
			UnsafeUtility.MemCpy(nativeArray.GetUnsafePtr(), ptr + offset, num);
		}
		offset += num;
		return nativeArray;
	}

	private unsafe static NativeArray<int> ReadIntArray(byte* ptr, ref int offset, int count)
	{
		NativeArray<int> nativeArray = new NativeArray<int>(count, Allocator.Persistent);
		int num = count * 4;
		if (num > 0)
		{
			UnsafeUtility.MemCpy(nativeArray.GetUnsafePtr(), ptr + offset, num);
		}
		offset += num;
		return nativeArray;
	}
}
