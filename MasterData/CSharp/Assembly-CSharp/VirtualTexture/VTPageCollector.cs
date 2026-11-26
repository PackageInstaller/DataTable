using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class VTPageCollector : IDisposable
{
	private NativeHashMap<int, int> _oldPageMap;

	private VTConfigs _configs;

	private VTPhysicalTable _physicalTable;

	private VTIndirectionTable _indirectTable;

	private VTIndirectionUpdater _indirectUpdater;

	private VTUpdater _updater;

	private int _pageWidth;

	private NativeParallelHashSet<int> _pendingSubPageIndices;

	private NativeParallelHashSet<int> _pendingSubPageIndicesNoSelf;

	private int _lastProcessPendingFrame = -1;

	private NativeList<int> _lruUpdatedTileIndices;

	private NativeList<int> _validPageIndices;

	private NativeArray<int> _heapCountOutput;

	public VTPageCollector(VTConfigs configs, VTIndirectionTable indirection, VTPhysicalTable physical, VTIndirectionUpdater indirectUpdater, VTUpdater updater)
	{
		_configs = configs;
		_indirectTable = indirection;
		_physicalTable = physical;
		_indirectUpdater = indirectUpdater;
		_pageWidth = _configs.TileSizeWithBoarder;
		_updater = updater;
		_pendingSubPageIndices = new NativeParallelHashSet<int>(16, Allocator.Persistent);
		_pendingSubPageIndicesNoSelf = new NativeParallelHashSet<int>(16, Allocator.Persistent);
		int initialCapacity = configs.PTTileNum * configs.PTTileNum * configs.PhysicalDepth;
		_lruUpdatedTileIndices = new NativeList<int>(initialCapacity, Allocator.Persistent);
		_validPageIndices = new NativeList<int>(initialCapacity, Allocator.Persistent);
		_heapCountOutput = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		InitPageStatus();
	}

	private void InitPageStatus()
	{
		_configs.Data.Init(_configs, _indirectTable, _configs.VTIndex, _configs.IndirectionSize, _configs.MaxMip);
		VTPhysicalTable.PageTileBinder.OnPageLoadFlagReset += OnPageLoadFlagReset;
		VTPhysicalTable.PageTileBinder.OnPageTileIndexChanged += OnPageTileIndexChanged;
		VTPhysicalTable.PageTileBinder.CurrentLayerIndex = _configs.VTIndex;
	}

	private void OnPageTileIndexChanged(int pageIndex, int tileIndex)
	{
		_configs.Data.SetPageTileIndex(pageIndex, tileIndex);
	}

	public void SetPageStatus(int pageIndex, LoadFlag newFlag)
	{
		_configs.Data.SetPageLoadFlag(pageIndex, newFlag);
	}

	private void SyncPageStatus(int pageIndex, LoadFlag flag)
	{
		if (_configs.Data.IsInitialized)
		{
			_configs.Data.SetPageLoadFlag(pageIndex, flag);
		}
	}

	private void OnPageLoadFlagReset(int pageIndex, uint layerIndex)
	{
		if (layerIndex == _configs.Data.LayerIndex)
		{
			SyncPageStatus(pageIndex, LoadFlag.FLAG_NONE);
		}
	}

	public int ProcessForFlagNone(int pageIndex)
	{
		if (!_physicalTable.AllocAddress(pageIndex, out var oldPageIndex, _configs.PhysicalReuseLatencyFrame, this))
		{
			return 0;
		}
		UpdateCachedPhysData(pageIndex);
		VTPageData pageData = _configs.Data.GetPageData(pageIndex);
		_configs.Data.GetTexObj(pageData.texObjIndex);
		_configs.Data.FeedbackOutput.Add(pageIndex);
		SetPageStatus(pageIndex, LoadFlag.FLAG_REQUEST);
		if (oldPageIndex >= 0)
		{
			_oldPageMap = _configs.Data.IndirectionData.OldPageMap;
			_oldPageMap.Remove(pageIndex);
			_oldPageMap.TryAdd(pageIndex, oldPageIndex);
		}
		return 1;
	}

	public void ProcessLruRefresh(NativeArray<uint4> pages)
	{
		int length = pages.Length;
		if (length != 0)
		{
			VTMinHeap lruHeap = _physicalTable.GetLruHeap();
			int count = lruHeap.Count;
			int frameCount = Time.frameCount;
			int num = ((count <= 0) ? 1 : (count / 4));
			if (length < num)
			{
				new VTComputeAndSiftDownJob
				{
					Pages = pages,
					MipOffsets = _configs.Data.GetMipOffsets(),
					PageDataArray = _configs.Data.GetPageDataArray(),
					Heap = lruHeap.GetHeapArray(),
					PositionMap = lruHeap.GetPositionMapArray(),
					LruKeys = lruHeap.GetLruKeysArray(),
					CurrentFrame = frameCount,
					IndirectionSize = _configs.Data.IndirectionSize,
					HeapCount = count
				}.Run();
			}
			else
			{
				new VTComputeAndRebuildJob
				{
					Pages = pages,
					MipOffsets = _configs.Data.GetMipOffsets(),
					PageDataArray = _configs.Data.GetPageDataArray(),
					Heap = lruHeap.GetHeapArray(),
					PositionMap = lruHeap.GetPositionMapArray(),
					LruKeys = lruHeap.GetLruKeysArray(),
					CurrentFrame = frameCount,
					IndirectionSize = _configs.Data.IndirectionSize,
					HeapCount = count
				}.Run();
			}
		}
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
		VTMinHeap lruHeap = _physicalTable.GetLruHeap();
		new VTProcessFlagNoneBatchJob
		{
			InputPages = pages,
			MaxProcess = maxProcess,
			MaxMip = _configs.MaxMip,
			MinCacheFrame = _configs.PhysicalReuseLatencyFrame,
			CurrentFrame = Time.frameCount,
			PageData = _configs.Data.GetPageDataArray(),
			TileData = _configs.Data.GetTileDataArray(),
			MipOffsets = _configs.Data.GetMipOffsets(),
			Heap = lruHeap.GetHeapArray(),
			PositionMap = lruHeap.GetPositionMapArray(),
			LruKeys = lruHeap.GetLruKeysArray(),
			HeapCount = lruHeap.GetCount(),
			ValidPageIndices = _validPageIndices,
			OldPageMap = _oldPageMap,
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
			VTPageData pageData = _configs.Data.GetPageData(_validPageIndices.get_Item(i));
			VTTextureObject texObj = _configs.Data.GetTexObj(pageData.texObjIndex);
			if (texObj?.Finalizer != null)
			{
				vTFinalizer = texObj.Finalizer;
				break;
			}
		}
		vTFinalizer?.RequestBatch(_validPageIndices.AsArray());
		return _validPageIndices.Length;
	}

	public void UpdateCachedPhysData(int pageIndex)
	{
		VTPageData pageData = _configs.Data.GetPageData(pageIndex);
		if (pageData.tileIndex >= 0)
		{
			TileData tileData = _physicalTable.GetTileData(pageData.tileIndex);
			pageData.cachedPhysData.x = tileData.cachedX;
			pageData.cachedPhysData.y = tileData.cachedY;
			pageData.cachedPhysData.z = pageData.cachedMip;
			pageData.cachedPhysData.w = tileData.cachedDepth;
		}
		else
		{
			pageData.cachedPhysData = new float4(1f, 1f, 1f, 1f);
		}
		_configs.Data.SetPageData(pageIndex, pageData);
	}

	public bool TryGetOldPage(int newPageIndex, out int oldPageIndex)
	{
		return _configs.Data.IndirectionData.OldPageMap.TryGetValue(newPageIndex, out oldPageIndex);
	}

	public void RemoveOldPage(int newPageIndex)
	{
		_configs.Data.IndirectionData.OldPageMap.Remove(newPageIndex);
	}

	[MethodImpl((MethodImplOptions)256)]
	private void AddPageToAllMipLevels(int pageIndex, int? startMip = null, int? endMip = null)
	{
		VTPageData pageData = _configs.Data.GetPageData(pageIndex);
		int num = startMip ?? pageData.mip;
		int valueOrDefault = endMip.GetValueOrDefault();
		for (int num2 = num; num2 >= valueOrDefault; num2--)
		{
			_indirectUpdater.AddIndirectUpdatePage(pageIndex, num2, this);
		}
	}

	public void RemapSubPageIndirect(int oldPageIndex)
	{
		if (oldPageIndex < 0)
		{
			return;
		}
		VTPageData pageData = _configs.Data.GetPageData(oldPageIndex);
		if (pageData.texObjIndex >= 0)
		{
			SetPageStatus(oldPageIndex, LoadFlag.FLAG_NONE);
			int num = _indirectTable.FindValidParent(oldPageIndex, _configs);
			if (num >= 0)
			{
				_configs.Data.GetPageData(num);
				AddPageToAllMipLevels(num, pageData.mip);
				_pendingSubPageIndicesNoSelf.Add(num);
			}
		}
	}

	public void UpdateSubPageIndirect(int updatePageIndex, bool includeSelf = true)
	{
		VTPageData pageData = _configs.Data.GetPageData(updatePageIndex);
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
					PageData = _configs.Data.GetPageDataArray(),
					MipOffsets = _configs.Data.GetMipOffsets(),
					MaxMip = _configs.Data.MaxMip + 1,
					PendingUpdates = _indirectUpdater.GetPendingUpdatesWriter(),
					TempSubPageIndices = tempSubPageIndices
				}.Run();
			}
			_indirectUpdater.ProcessPendingUpdatesJobified(this).Complete();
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
				PageData = _configs.Data.GetPageDataArray(),
				MipOffsets = _configs.Data.GetMipOffsets(),
				MaxMip = _configs.Data.MaxMip + 1,
				PendingUpdates = _indirectUpdater.GetPendingUpdates()
			}.Run();
		}
		_pendingSubPageIndices.Clear();
		_pendingSubPageIndicesNoSelf.Clear();
		_indirectUpdater.ProcessPendingUpdatesJobified(this).Complete();
	}

	public void Dispose()
	{
		VTPhysicalTable.PageTileBinder.OnPageLoadFlagReset -= OnPageLoadFlagReset;
		VTPhysicalTable.PageTileBinder.OnPageTileIndexChanged -= OnPageTileIndexChanged;
		if (_configs?.Data != null)
		{
			_configs.Data.Dispose();
			_configs.Data = null;
		}
		if (_oldPageMap.IsCreated)
		{
			_oldPageMap = default;
		}
		if (_pendingSubPageIndices.IsCreated)
		{
			_pendingSubPageIndices.Dispose();
		}
		if (_pendingSubPageIndicesNoSelf.IsCreated)
		{
			_pendingSubPageIndicesNoSelf.Dispose();
		}
		if (_lruUpdatedTileIndices.IsCreated)
		{
			_lruUpdatedTileIndices.Dispose();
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
		_physicalTable = null;
		_indirectTable = null;
		_indirectUpdater = null;
	}
}
