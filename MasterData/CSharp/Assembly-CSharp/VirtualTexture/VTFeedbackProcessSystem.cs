using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture;

public class VTFeedbackProcessSystem : IDisposable
{
	private readonly VTFeedbackProcessData _data;

	private NativeArray<int> _heapCountOutput;

	public VTFeedbackProcessSystem(VTFeedbackProcessData data)
	{
		_data = data;
		_heapCountOutput = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
	}

	public void OnReadbackMipBucketsWithCounter(AsyncGPUReadbackRequest request)
	{
		if (request.hasError || !_data.PageBucketsMip0.IsCreated || _data.FeedbackFrame >= Time.frameCount)
		{
			return;
		}
		_data.FeedbackFrame = Time.frameCount;
		NativeArray<uint4> data = request.GetData<uint4>();
		if (data.Length == 0)
		{
			return;
		}
		uint x = data.get_Item(0).x;
		if (x != 0)
		{
			NativeArray<uint4> subArray = data.GetSubArray(1, (int)x);
			_data.ClearOutput();
			if (_data.PageDataArray.IsCreated && _data.MipOffsets.IsCreated)
			{
				new VTFeedbackProcessJobs.VTBucketGPUDedupDataJob
				{
					InputPages = subArray,
					ActualCount = (int)x,
					PageData = _data.PageDataArray,
					MipOffsets = _data.MipOffsets,
					IndirectionSize = _data.IndirectionSize,
					MaxMip = _data.MaxMip,
					EnableLruRefresh = _data.EnableLruRefresh,
					PageBucketsMip0 = _data.PageBucketsMip0,
					PageBucketsMip1 = _data.PageBucketsMip1,
					PageBucketsMip2 = _data.PageBucketsMip2,
					PageBucketsMip3 = _data.PageBucketsMip3,
					PageBucketsMip4 = _data.PageBucketsMip4,
					LruRefreshPages = _data.LruRefreshPages
				}.Run();
			}
			if (_data.EnableLruRefresh)
			{
				ProcessLruRefreshPages();
			}
			ProcessBucketsByPriority();
		}
	}

	public void OnReadback(AsyncGPUReadbackRequest request)
	{
		if (!request.hasError && _data.DedupSet.IsCreated && _data.FeedbackFrame < Time.frameCount)
		{
			_data.FeedbackFrame = Time.frameCount;
			_data.ClearOutput();
			NativeArray<Color32> data = request.GetData<Color32>();
			if (_data.PageDataArray.IsCreated && _data.MipOffsets.IsCreated)
			{
				new VTFeedbackProcessJobs.VTBucketPixelDataJob
				{
					Colors = data,
					FeedbackKeys = _data.DedupSet,
					PageData = _data.PageDataArray,
					MipOffsets = _data.MipOffsets,
					CurrentLayerIndex = _data.LayerIndex,
					IndirectionSize = _data.IndirectionSize,
					MaxMip = _data.MaxMip,
					EnableLruRefresh = _data.EnableLruRefresh,
					PageBucketsMip0 = _data.PageBucketsMip0,
					PageBucketsMip1 = _data.PageBucketsMip1,
					PageBucketsMip2 = _data.PageBucketsMip2,
					PageBucketsMip3 = _data.PageBucketsMip3,
					PageBucketsMip4 = _data.PageBucketsMip4,
					LruRefreshPages = _data.LruRefreshPages
				}.Run();
			}
			if (_data.EnableLruRefresh)
			{
				ProcessLruRefreshPages();
			}
			ProcessBucketsByPriority();
		}
	}

	public void DispatchGPUDeduplicate(CommandBuffer cmd)
	{
		if (_data.GpuDeduplicateInitialized)
		{
			ComputeShader deduplicateShader = _data.DeduplicateShader;
			ComputeBuffer mipBucketsWithCounterGPU = _data.MipBucketsWithCounterGPU;
			ComputeBuffer visitedFlagsBuffer = _data.VisitedFlagsBuffer;
			ComputeBuffer mipOffsetsBuffer = _data.MipOffsetsBuffer;
			RenderTexture downSampleRT = _data.DownSampleRT;
			int totalPages = _data.TotalPages;
			cmd.SetComputeBufferParam(deduplicateShader, _data.ClearCounterKernelIndex, "_MipBucketsWithCounter", mipBucketsWithCounterGPU);
			cmd.DispatchCompute(deduplicateShader, _data.ClearCounterKernelIndex, 1, 1, 1);
			int threadGroupsX = (totalPages + 63) / 64;
			cmd.SetComputeBufferParam(deduplicateShader, _data.ClearKernelIndex, "_VisitedFlags", visitedFlagsBuffer);
			cmd.SetComputeIntParam(deduplicateShader, "_VisitedFlagsSize", totalPages);
			cmd.DispatchCompute(deduplicateShader, _data.ClearKernelIndex, threadGroupsX, 1, 1);
			cmd.SetComputeTextureParam(deduplicateShader, _data.DeduplicateKernelIndex, "_FeedbackTexture", downSampleRT);
			cmd.SetComputeBufferParam(deduplicateShader, _data.DeduplicateKernelIndex, "_MipBucketsWithCounter", mipBucketsWithCounterGPU);
			cmd.SetComputeBufferParam(deduplicateShader, _data.DeduplicateKernelIndex, "_VisitedFlags", visitedFlagsBuffer);
			cmd.SetComputeBufferParam(deduplicateShader, _data.DeduplicateKernelIndex, "_MipOffsets", mipOffsetsBuffer);
			cmd.SetComputeIntParam(deduplicateShader, "_TextureSizeX", downSampleRT.width);
			cmd.SetComputeIntParam(deduplicateShader, "_TextureSizeY", downSampleRT.height);
			cmd.SetComputeIntParam(deduplicateShader, "_CurrentLayerIndex", (int)_data.LayerIndex);
			cmd.SetComputeIntParam(deduplicateShader, "_IndirectionSize", _data.IndirectionSize);
			cmd.SetComputeIntParam(deduplicateShader, "_MaxMip", _data.MaxMip);
			int threadGroupsX2 = (downSampleRT.width * downSampleRT.height + 63) / 64;
			cmd.DispatchCompute(deduplicateShader, _data.DeduplicateKernelIndex, threadGroupsX2, 1, 1);
		}
	}

	public void RequestGPUDeduplicateReadback()
	{
		AsyncGPUReadback.Request(_data.MipBucketsWithCounterGPU, OnReadbackMipBucketsWithCounter);
	}

	public void ProcessLruRefreshPages()
	{
		if (_data.LruRefreshPages.IsCreated && _data.LruRefreshPages.Length != 0)
		{
			NativeArray<uint4> pages = _data.LruRefreshPages.AsArray();
			int length = pages.Length;
			int heapCount = _data.HeapCount;
			int num = ((heapCount <= 0) ? 1 : (heapCount / 4));
			if (length < num)
			{
				new VTComputeAndSiftDownJob
				{
					Pages = pages,
					MipOffsets = _data.MipOffsets,
					PageDataArray = _data.PageDataArray,
					Heap = _data.HeapArray,
					PositionMap = _data.PositionMapArray,
					LruKeys = _data.LruKeysArray,
					CurrentFrame = Time.frameCount,
					IndirectionSize = _data.IndirectionSize,
					HeapCount = heapCount
				}.Run();
			}
			else
			{
				new VTComputeAndRebuildJob
				{
					Pages = pages,
					MipOffsets = _data.MipOffsets,
					PageDataArray = _data.PageDataArray,
					Heap = _data.HeapArray,
					PositionMap = _data.PositionMapArray,
					LruKeys = _data.LruKeysArray,
					CurrentFrame = Time.frameCount,
					IndirectionSize = _data.IndirectionSize,
					HeapCount = heapCount
				}.Run();
			}
		}
	}

	public void ProcessBucketsByPriority()
	{
		if (!VTFeedbackProcessHelper.IsMipBucketsInitialized(_data))
		{
			return;
		}
		int num = 0;
		int maxProcessPerPageFrame = _data.MaxProcessPerPageFrame;
		int num2 = _data.MaxMip;
		while (num2 >= 0 && num < maxProcessPerPageFrame)
		{
			NativeList<uint4> mipBucket = VTFeedbackProcessHelper.GetMipBucket(_data, num2);
			if (mipBucket.Length != 0)
			{
				num = ProcessFeedbackPages(mipBucket.AsArray(), maxProcessPerPageFrame - num);
			}
			num2--;
		}
	}

	private int ProcessFeedbackPages(NativeArray<uint4> pages, int maxProcess)
	{
		if (!VTFeedbackProcessHelper.IsPageDataInitialized(_data))
		{
			return 0;
		}
		if (!VTFeedbackProcessHelper.IsHeapDataInitialized(_data))
		{
			return 0;
		}
		VTPhysicalTable physicalTable = _data.PhysicalTable;
		VTMinHeap? vTMinHeap = ((physicalTable != null) ? new VTMinHeap?(physicalTable.GetLruHeap()) : ((VTMinHeap?)null));
		if (!vTMinHeap.HasValue || !vTMinHeap.Value.IsCreated)
		{
			return 0;
		}
		int count = vTMinHeap.Value.Count;
		_heapCountOutput.set_Item(0, count);
		new VTProcessFlagNoneBatchJob
		{
			InputPages = pages,
			MipOffsets = _data.MipOffsets,
			MaxMip = _data.MaxMip,
			MaxProcess = maxProcess,
			MinCacheFrame = _data.PhysicalReuseLatencyFrame,
			CurrentFrame = Time.frameCount,
			PageData = _data.PageDataArray,
			TileData = _data.TileDataArray,
			Heap = _data.HeapArray,
			PositionMap = _data.PositionMapArray,
			LruKeys = _data.LruKeysArray,
			HeapCount = count,
			HeapCountOutput = _heapCountOutput,
			ValidPageIndices = _data.ProcessedPageIndices,
			PendingSet = _data.PendingFinalizerSet,
			OldPageMap = _data.Configs.Data.IndirectionData.OldPageMap
		}.Run();
		vTMinHeap.Value.SetCount(_heapCountOutput.get_Item(0));
		return _data.ProcessedPageIndices.Length;
	}

	public void Dispose()
	{
		if (_heapCountOutput.IsCreated)
		{
			_heapCountOutput.Dispose();
		}
	}
}
