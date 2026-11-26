using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class VTPageCollectorSystem : IDisposable
{
	private VTConfigs _configs;

	private VTData _data;

	private VTIndirectionSystem _indirectionSystem;

	private VTPhysicalSystem _physicalSystem;

	private NativeParallelHashSet<int> _pendingSubPageIndices;

	private NativeParallelHashSet<int> _pendingSubPageIndicesNoSelf;

	private int _lastProcessPendingFrame = -1;

	private NativeList<int> _validPageIndices;

	private NativeArray<int> _heapCountOutput;

	public VTPageCollectorSystem(VTConfigs configs, VTData data, VTIndirectionSystem indirectionSystem, VTPhysicalSystem physicalSystem)
	{
		_configs = configs;
		_data = data;
		_indirectionSystem = indirectionSystem;
		_physicalSystem = physicalSystem;
		_pendingSubPageIndices = new NativeParallelHashSet<int>(16, Allocator.Persistent);
		_pendingSubPageIndicesNoSelf = new NativeParallelHashSet<int>(16, Allocator.Persistent);
		int initialCapacity = configs.PTTileNum * configs.PTTileNum * configs.PhysicalDepth;
		_validPageIndices = new NativeList<int>(initialCapacity, Allocator.Persistent);
		_heapCountOutput = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
	}

	public void SetPageStatus(int pageIndex, LoadFlag newFlag)
	{
		_data.SetPageLoadFlag(pageIndex, newFlag);
	}

	public int ProcessForFlagNone(int pageIndex)
	{
		if (!_physicalSystem.AllocTile(pageIndex, out var oldPageIndex, _configs.PhysicalReuseLatencyFrame))
		{
			return 0;
		}
		UpdateCachedPhysData(pageIndex);
		VTPageData pageData = _data.GetPageData(pageIndex);
		_data.GetTexObj(pageData.texObjIndex);
		_data.FeedbackOutput.Add(pageIndex);
		SetPageStatus(pageIndex, LoadFlag.FLAG_REQUEST);
		if (oldPageIndex >= 0)
		{
			NativeHashMap<int, int> oldPageMap = _data.IndirectionData.OldPageMap;
			oldPageMap.Remove(pageIndex);
			oldPageMap.TryAdd(pageIndex, oldPageIndex);
		}
		return 1;
	}

	public int ProcessForFlagNoneBatch(NativeArray<uint4> pages, int maxProcess)
	{
		if (pages.Length == 0 || maxProcess <= 0)
		{
			return 0;
		}
		_validPageIndices.Clear();
		int num = math.min(pages.Length, maxProcess);
		if (_validPageIndices.Capacity < num)
		{
			_validPageIndices.Capacity = num;
		}
		_heapCountOutput.set_Item(0, 0);
		VTMinHeap lruHeap = _data.PhysicalData.LruHeap;
		new VTProcessFlagNoneBatchJob
		{
			InputPages = pages,
			MaxProcess = maxProcess,
			MaxMip = _configs.MaxMip,
			MinCacheFrame = _configs.PhysicalReuseLatencyFrame,
			CurrentFrame = Time.frameCount,
			PageData = _data.GetPageDataArray(),
			TileData = _data.GetTileDataArray(),
			MipOffsets = _data.GetMipOffsets(),
			Heap = lruHeap.GetHeapArray(),
			PositionMap = lruHeap.GetPositionMapArray(),
			LruKeys = lruHeap.GetLruKeysArray(),
			HeapCount = lruHeap.GetCount(),
			ValidPageIndices = _validPageIndices,
			OldPageMap = _data.IndirectionData.OldPageMap,
			HeapCountOutput = _heapCountOutput,
			PendingSet = default
		}.Run();
		lruHeap.SetCount(_heapCountOutput.get_Item(0));
		if (_validPageIndices.Length == 0)
		{
			return 0;
		}
		VTFinalizer vTFinalizer = null;
		for (int i = 0; i < _validPageIndices.Length; i++)
		{
			VTPageData pageData = _data.GetPageData(_validPageIndices.get_Item(i));
			VTTextureObject texObj = _data.GetTexObj(pageData.texObjIndex);
			if (texObj?.Finalizer != null)
			{
				vTFinalizer = texObj.Finalizer;
				break;
			}
		}
		vTFinalizer?.RequestBatch(_validPageIndices.AsArray());
		return _validPageIndices.Length;
	}

	public void ProcessLruRefresh(NativeArray<uint4> pages)
	{
		int length = pages.Length;
		if (length != 0)
		{
			VTMinHeap lruHeap = _data.PhysicalData.LruHeap;
			int count = lruHeap.Count;
			int frameCount = Time.frameCount;
			int num = ((count <= 0) ? 1 : (count / 4));
			if (length < num)
			{
				new VTComputeAndSiftDownJob
				{
					Pages = pages,
					MipOffsets = _data.GetMipOffsets(),
					PageDataArray = _data.GetPageDataArray(),
					Heap = lruHeap.GetHeapArray(),
					PositionMap = lruHeap.GetPositionMapArray(),
					LruKeys = lruHeap.GetLruKeysArray(),
					CurrentFrame = frameCount,
					IndirectionSize = _data.IndirectionSize,
					HeapCount = count
				}.Run();
			}
			else
			{
				new VTComputeAndRebuildJob
				{
					Pages = pages,
					MipOffsets = _data.GetMipOffsets(),
					PageDataArray = _data.GetPageDataArray(),
					Heap = lruHeap.GetHeapArray(),
					PositionMap = lruHeap.GetPositionMapArray(),
					LruKeys = lruHeap.GetLruKeysArray(),
					CurrentFrame = frameCount,
					IndirectionSize = _data.IndirectionSize,
					HeapCount = count
				}.Run();
			}
		}
	}

	public void UpdateCachedPhysData(int pageIndex)
	{
		VTPageData pageData = _data.GetPageData(pageIndex);
		if (pageData.tileIndex >= 0)
		{
			TileData tileData = _data.PhysicalData.GetTileData(pageData.tileIndex);
			pageData.cachedPhysData.x = tileData.cachedX;
			pageData.cachedPhysData.y = tileData.cachedY;
			pageData.cachedPhysData.z = pageData.cachedMip;
			pageData.cachedPhysData.w = tileData.cachedDepth;
		}
		else
		{
			pageData.cachedPhysData = new float4(1f, 1f, 1f, 1f);
		}
		_data.SetPageData(pageIndex, pageData);
	}

	public bool TryGetOldPage(int newPageIndex, out int oldPageIndex)
	{
		return _data.IndirectionData.OldPageMap.TryGetValue(newPageIndex, out oldPageIndex);
	}

	public void RemoveOldPage(int newPageIndex)
	{
		_data.IndirectionData.OldPageMap.Remove(newPageIndex);
	}

	public void RemapSubPageIndirect(int oldPageIndex)
	{
		if (oldPageIndex < 0)
		{
			return;
		}
		VTPageData pageData = _data.GetPageData(oldPageIndex);
		if (pageData.texObjIndex >= 0)
		{
			SetPageStatus(oldPageIndex, LoadFlag.FLAG_NONE);
			int num = _indirectionSystem.FindValidParent(oldPageIndex);
			if (num >= 0)
			{
				_data.GetPageData(num);
				AddPageToAllMipLevels(num, pageData.mip);
				_pendingSubPageIndicesNoSelf.Add(num);
			}
		}
	}

	public void UpdateSubPageIndirect(int updatePageIndex, bool includeSelf = true)
	{
		VTPageData pageData = _data.GetPageData(updatePageIndex);
		if (pageData.mip != 0)
		{
			int num = ((1 << (pageData.mip + 1) * 2) - 4) / 3;
			num = Mathf.Max(256, num + 64);
			using (NativeList<int> tempSubPageIndices = new NativeList<int>(num, Allocator.TempJob))
			{
				new UpdateSubPageIndirectJob
				{
					UpdatePageIndex = updatePageIndex,
					IncludeSelf = includeSelf,
					PageData = _data.GetPageDataArray(),
					MipOffsets = _data.GetMipOffsets(),
					MaxMip = _data.MaxMip + 1,
					PendingUpdates = _indirectionSystem.GetPendingUpdatesWriter(),
					TempSubPageIndices = tempSubPageIndices
				}.Run();
			}
			_indirectionSystem.ProcessPendingUpdatesJobified().Complete();
		}
	}

	public void AddToPendingSubPageUpdates(int pageIndex)
	{
		_pendingSubPageIndices.Add(pageIndex);
	}

	public void ProcessPendingSubPageUpdates()
	{
		int frameCount = Time.frameCount;
		if (_lastProcessPendingFrame == frameCount)
		{
			return;
		}
		_lastProcessPendingFrame = frameCount;
		if (_pendingSubPageIndices.IsEmpty && _pendingSubPageIndicesNoSelf.IsEmpty)
		{
			return;
		}
		using (NativeArray<int> pageIndicesWithSelf = _pendingSubPageIndices.ToNativeArray(Allocator.TempJob))
		{
			using NativeArray<int> pageIndicesNoSelf = _pendingSubPageIndicesNoSelf.ToNativeArray(Allocator.TempJob);
			new BatchUpdateSubPageIndirectJob
			{
				PageIndicesWithSelf = pageIndicesWithSelf,
				PageIndicesNoSelf = pageIndicesNoSelf,
				PageData = _data.GetPageDataArray(),
				MipOffsets = _data.GetMipOffsets(),
				MaxMip = _data.MaxMip + 1,
				PendingUpdates = _indirectionSystem.GetPendingUpdates()
			}.Run();
		}
		_pendingSubPageIndices.Clear();
		_pendingSubPageIndicesNoSelf.Clear();
		_indirectionSystem.ProcessPendingUpdatesJobified().Complete();
	}

	[MethodImpl((MethodImplOptions)256)]
	private void AddPageToAllMipLevels(int pageIndex, int? startMip = null, int? endMip = null)
	{
		VTPageData pageData = _data.GetPageData(pageIndex);
		int num = startMip ?? pageData.mip;
		int valueOrDefault = endMip.GetValueOrDefault();
		for (int num2 = num; num2 >= valueOrDefault; num2--)
		{
			_indirectionSystem.AddIndirectUpdatePage(pageIndex, num2);
		}
	}

	public void Dispose()
	{
		if (_pendingSubPageIndices.IsCreated)
		{
			_pendingSubPageIndices.Dispose();
		}
		if (_pendingSubPageIndicesNoSelf.IsCreated)
		{
			_pendingSubPageIndicesNoSelf.Dispose();
		}
		if (_validPageIndices.IsCreated)
		{
			_validPageIndices.Dispose();
		}
		if (_heapCountOutput.IsCreated)
		{
			_heapCountOutput.Dispose();
		}
		_configs = null;
		_data = null;
		_indirectionSystem = null;
		_physicalSystem = null;
	}
}
