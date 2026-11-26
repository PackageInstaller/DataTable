using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace VirtualTexture;

public static class VTPageSystem
{
	public static void LockAndProcess(int pageIndex, VTConfigs configs)
	{
		configs.Data.SetPageAlwaysInCache(pageIndex, value: true);
		ProcessForFlagNone(pageIndex, configs);
	}

	public static bool ProcessForFlagNone(int pageIndex, VTConfigs configs)
	{
		VTData data = configs.Data;
		if (data.PhysicalTable == null)
		{
			return false;
		}
		ref VTMinHeap lruHeap = ref data.PhysicalTable.GetLruHeap();
		if (!lruHeap.IsCreated)
		{
			return false;
		}
		int count = lruHeap.Count;
		NativeArray<int> heapCountOutput = new NativeArray<int>(1, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeArray<int> oldPageIndexOutput = new NativeArray<int>(1, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeArray<int> successOutput = new NativeArray<int>(1, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		new VTProcessFlagNoneJob
		{
			PageIndex = pageIndex,
			MinCacheFrame = configs.PhysicalReuseLatencyFrame,
			CurrentFrame = Time.frameCount,
			HeapCount = count,
			PageData = data.GetPageDataArray(),
			TileData = data.GetTileDataArray(),
			Heap = lruHeap.GetHeapArray(),
			PositionMap = lruHeap.GetPositionMapArray(),
			LruKeys = lruHeap.GetLruKeysArray(),
			OldPageMap = configs.Data.IndirectionData.OldPageMap,
			HeapCountOutput = heapCountOutput,
			OldPageIndexOutput = oldPageIndexOutput,
			SuccessOutput = successOutput
		}.Run();
		lruHeap.SetCount(heapCountOutput.get_Item(0));
		oldPageIndexOutput.get_Item(0);
		bool flag = successOutput.get_Item(0) == 1;
		heapCountOutput.Dispose();
		oldPageIndexOutput.Dispose();
		successOutput.Dispose();
		if (flag)
		{
			configs.Data.FeedbackOutput.Add(pageIndex);
		}
		return flag;
	}
}
