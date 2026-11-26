using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class VTFeedbackProcessData : IDisposable
{
	private NativeList<uint4> _pageBucketsMip0;

	private NativeList<uint4> _pageBucketsMip1;

	private NativeList<uint4> _pageBucketsMip2;

	private NativeList<uint4> _pageBucketsMip3;

	private NativeList<uint4> _pageBucketsMip4;

	private NativeList<uint4> _lruRefreshPages;

	private NativeParallelHashSet<uint> _dedupSet;

	private NativeList<int> _processedPageIndices;

	private ComputeBuffer _mipBucketsWithCounterGPU;

	private ComputeBuffer _visitedFlagsBuffer;

	private ComputeBuffer _mipOffsetsBuffer;

	private NativeHashSet<int> _pendingFinalizerSet;

	public NativeList<uint4> PageBucketsMip0 => _pageBucketsMip0;

	public NativeList<uint4> PageBucketsMip1 => _pageBucketsMip1;

	public NativeList<uint4> PageBucketsMip2 => _pageBucketsMip2;

	public NativeList<uint4> PageBucketsMip3 => _pageBucketsMip3;

	public NativeList<uint4> PageBucketsMip4 => _pageBucketsMip4;

	public NativeList<uint4> LruRefreshPages => _lruRefreshPages;

	public NativeParallelHashSet<uint> DedupSet => _dedupSet;

	public NativeList<int> ProcessedPageIndices => _processedPageIndices;

	public bool GpuDeduplicateInitialized { get; private set; }

	public int TotalPages { get; private set; }

	public ComputeShader DeduplicateShader { get; private set; }

	public int DeduplicateKernelIndex { get; private set; }

	public int ClearKernelIndex { get; private set; }

	public int ClearCounterKernelIndex { get; private set; }

	public ComputeBuffer MipBucketsWithCounterGPU => _mipBucketsWithCounterGPU;

	public ComputeBuffer VisitedFlagsBuffer => _visitedFlagsBuffer;

	public ComputeBuffer MipOffsetsBuffer => _mipOffsetsBuffer;

	public NativeArray<VTPageData> PageDataArray { get; private set; }

	public NativeArray<TileData> TileDataArray { get; private set; }

	public NativeArray<int> MipOffsets { get; private set; }

	public VTPhysicalTable PhysicalTable { get; private set; }

	public NativeArray<int> HeapArray
	{
		get
		{
			VTPhysicalTable physicalTable = PhysicalTable;
			VTMinHeap? vTMinHeap = ((physicalTable != null) ? new VTMinHeap?(physicalTable.GetLruHeap()) : ((VTMinHeap?)null));
			if (!vTMinHeap.HasValue || !vTMinHeap.Value.IsCreated)
			{
				return default;
			}
			return vTMinHeap.Value.GetHeapArray();
		}
	}

	public NativeArray<int> PositionMapArray
	{
		get
		{
			VTPhysicalTable physicalTable = PhysicalTable;
			VTMinHeap? vTMinHeap = ((physicalTable != null) ? new VTMinHeap?(physicalTable.GetLruHeap()) : ((VTMinHeap?)null));
			if (!vTMinHeap.HasValue || !vTMinHeap.Value.IsCreated)
			{
				return default;
			}
			return vTMinHeap.Value.GetPositionMapArray();
		}
	}

	public NativeArray<int> LruKeysArray
	{
		get
		{
			VTPhysicalTable physicalTable = PhysicalTable;
			VTMinHeap? vTMinHeap = ((physicalTable != null) ? new VTMinHeap?(physicalTable.GetLruHeap()) : ((VTMinHeap?)null));
			if (!vTMinHeap.HasValue || !vTMinHeap.Value.IsCreated)
			{
				return default;
			}
			return vTMinHeap.Value.GetLruKeysArray();
		}
	}

	public int HeapCount
	{
		get
		{
			VTPhysicalTable physicalTable = PhysicalTable;
			VTMinHeap? vTMinHeap = ((physicalTable != null) ? new VTMinHeap?(physicalTable.GetLruHeap()) : ((VTMinHeap?)null));
			if (!vTMinHeap.HasValue)
			{
				return 0;
			}
			return vTMinHeap.Value.Count;
		}
	}

	public NativeHashSet<int> PendingFinalizerSet => _pendingFinalizerSet;

	public RenderTexture DownSampleRT { get; set; }

	public VTConfigs Configs { get; private set; }

	public VTFeedbackConfigs FeedbackConfigs { get; private set; }

	public int MaxProcessPerPageFrame { get; private set; }

	public int MaxMip { get; private set; }

	public int IndirectionSize { get; private set; }

	public int CurrentFrame { get; private set; }

	public int FeedbackFrame { get; set; } = -1;

	public int PhysicalReuseLatencyFrame { get; private set; }

	public uint LayerIndex { get; private set; }

	public bool EnableLruRefresh { get; private set; }

	public bool UseGPUDeduplication { get; private set; }

	public void Initialize(VTConfigs configs, VTFeedbackConfigs feedbackConfigs, VTPhysicalTable physicalTable, NativeArray<VTPageData> pageDataArray, NativeArray<TileData> tileDataArray, NativeArray<int> mipOffsets, uint layerIndex = 0u)
	{
		Configs = configs;
		FeedbackConfigs = feedbackConfigs;
		MaxProcessPerPageFrame = feedbackConfigs.MaxProcessPerPageFrame;
		MaxMip = configs.MaxMip;
		IndirectionSize = configs.IndirectionSize;
		PhysicalReuseLatencyFrame = configs.PhysicalReuseLatencyFrame;
		LayerIndex = layerIndex;
		EnableLruRefresh = feedbackConfigs.EnableLruRefresh;
		UseGPUDeduplication = feedbackConfigs.UseGPUDeduplication;
		PhysicalTable = physicalTable;
		PageDataArray = pageDataArray;
		TileDataArray = tileDataArray;
		MipOffsets = mipOffsets;
		_pendingFinalizerSet = configs.Data.FeedbackOutput;
		int num = configs.PTTileNum * configs.PTTileNum * configs.PhysicalDepth;
		_pageBucketsMip0 = new NativeList<uint4>(num, Allocator.Persistent);
		_pageBucketsMip1 = new NativeList<uint4>(num, Allocator.Persistent);
		_pageBucketsMip2 = new NativeList<uint4>(num, Allocator.Persistent);
		_pageBucketsMip3 = new NativeList<uint4>(num, Allocator.Persistent);
		_pageBucketsMip4 = new NativeList<uint4>(num, Allocator.Persistent);
		_lruRefreshPages = new NativeList<uint4>(num, Allocator.Persistent);
		_processedPageIndices = new NativeList<int>(num, Allocator.Persistent);
		int capacity = num * 4;
		_dedupSet = new NativeParallelHashSet<uint>(capacity, Allocator.Persistent);
	}

	public void InitGPUBuffers(int bufferCapacity, int totalPages, NativeArray<int> mipOffsets, ComputeShader deduplicateShader, int deduplicateKernelIndex, int clearKernelIndex, int clearCounterKernelIndex)
	{
		_mipBucketsWithCounterGPU?.Release();
		_visitedFlagsBuffer?.Release();
		_mipOffsetsBuffer?.Release();
		TotalPages = totalPages;
		DeduplicateShader = deduplicateShader;
		DeduplicateKernelIndex = deduplicateKernelIndex;
		ClearKernelIndex = clearKernelIndex;
		ClearCounterKernelIndex = clearCounterKernelIndex;
		_mipBucketsWithCounterGPU = new ComputeBuffer(bufferCapacity, 16);
		_visitedFlagsBuffer = new ComputeBuffer(totalPages, 4);
		_mipOffsetsBuffer = new ComputeBuffer(mipOffsets.Length, 4);
		_mipOffsetsBuffer.SetData(mipOffsets);
		GpuDeduplicateInitialized = true;
	}

	public void ClearOutput()
	{
		if (_pageBucketsMip0.IsCreated)
		{
			_pageBucketsMip0.Clear();
		}
		if (_pageBucketsMip1.IsCreated)
		{
			_pageBucketsMip1.Clear();
		}
		if (_pageBucketsMip2.IsCreated)
		{
			_pageBucketsMip2.Clear();
		}
		if (_pageBucketsMip3.IsCreated)
		{
			_pageBucketsMip3.Clear();
		}
		if (_pageBucketsMip4.IsCreated)
		{
			_pageBucketsMip4.Clear();
		}
		if (_lruRefreshPages.IsCreated)
		{
			_lruRefreshPages.Clear();
		}
		if (_processedPageIndices.IsCreated)
		{
			_processedPageIndices.Clear();
		}
		if (_dedupSet.IsCreated)
		{
			_dedupSet.Clear();
		}
	}

	public void Dispose()
	{
		_pendingFinalizerSet = default;
		if (_pageBucketsMip0.IsCreated)
		{
			_pageBucketsMip0.Dispose();
		}
		if (_pageBucketsMip1.IsCreated)
		{
			_pageBucketsMip1.Dispose();
		}
		if (_pageBucketsMip2.IsCreated)
		{
			_pageBucketsMip2.Dispose();
		}
		if (_pageBucketsMip3.IsCreated)
		{
			_pageBucketsMip3.Dispose();
		}
		if (_pageBucketsMip4.IsCreated)
		{
			_pageBucketsMip4.Dispose();
		}
		if (_lruRefreshPages.IsCreated)
		{
			_lruRefreshPages.Dispose();
		}
		if (_processedPageIndices.IsCreated)
		{
			_processedPageIndices.Dispose();
		}
		if (_dedupSet.IsCreated)
		{
			_dedupSet.Dispose();
		}
		_mipBucketsWithCounterGPU?.Release();
		_mipBucketsWithCounterGPU = null;
		_visitedFlagsBuffer?.Release();
		_visitedFlagsBuffer = null;
		_mipOffsetsBuffer?.Release();
		_mipOffsetsBuffer = null;
		GpuDeduplicateInitialized = false;
	}
}
