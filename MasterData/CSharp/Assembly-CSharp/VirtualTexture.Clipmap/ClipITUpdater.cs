using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipITUpdater
{
	private sealed class MipDescendingComparer : IComparer<int>
	{
		private readonly ClipITUpdater _owner;

		public MipDescendingComparer(ClipITUpdater owner)
		{
			_owner = owner;
		}

		public int Compare(int indexA, int indexB)
		{
			int[] sortKeys = _owner._sortKeys;
			int num = sortKeys[indexB].CompareTo(sortKeys[indexA]);
			if (num == 0)
			{
				return indexA.CompareTo(indexB);
			}
			return num;
		}
	}

	public ClipFileLogger Logger;

	public int DebugMip = -1;

	private static readonly int RequestsPID = Shader.PropertyToID("_Requests");

	private static readonly int ITTexPID = Shader.PropertyToID("_ITTex");

	private static readonly int RequestCountPID = Shader.PropertyToID("_RequestCount");

	private static readonly int ITSizePID = Shader.PropertyToID("_ITSize");

	private ClipDatas _datas;

	private ITWriteRequest[] _sortSortedBuffer;

	private int[] _sortKeys;

	private int[] _sortOrder;

	private MipDescendingComparer _sortComparer;

	public void Init(ClipDatas datas)
	{
		_datas = datas;
		_sortComparer = new MipDescendingComparer(this);
	}

	public void BeginITUpdate()
	{
		ClipITTempDatas iTTempDatas = _datas.ITTempDatas;
		iTTempDatas.FrameActive = true;
		iTTempDatas.WriteRequests.Clear();
	}

	public void DispatchITUpdate(CommandBuffer cmd, RenderTargetIdentifier itTexture, bool enableGPUProfiler = true)
	{
		ClipITDatas iTDatas = _datas.ITDatas;
		ClipITTempDatas iTTempDatas = _datas.ITTempDatas;
		if (iTTempDatas.WriteRequests.Length > 0)
		{
			int length = iTTempDatas.WriteRequests.Length;
			ITWriteRequest[] data = SortWriteRequestsByMipDescending(iTTempDatas.WriteRequests, length);
			if (length > iTDatas.RequestBufferCapacity)
			{
				iTDatas.RequestBuffer.Release();
				iTDatas.RequestBufferCapacity = length * 2;
				iTDatas.RequestBuffer = new ComputeBuffer(iTDatas.RequestBufferCapacity, Marshal.SizeOf<ITWriteRequest>());
			}
			iTDatas.RequestBuffer.SetData(data, 0, 0, length);
			cmd.SetComputeBufferParam(iTDatas.ITComputeShader, iTDatas.WriteITKernel, RequestsPID, iTDatas.RequestBuffer);
			cmd.SetComputeTextureParam(iTDatas.ITComputeShader, iTDatas.WriteITKernel, ITTexPID, itTexture);
			cmd.SetComputeIntParam(iTDatas.ITComputeShader, RequestCountPID, length);
			cmd.SetComputeIntParam(iTDatas.ITComputeShader, ITSizePID, iTDatas.ITSize);
			int threadGroupsX = 1;
			cmd.DispatchCompute(iTDatas.ITComputeShader, iTDatas.WriteITKernel, threadGroupsX, 1, 1);
		}
	}

	public void EndITUpdate()
	{
		ClipITTempDatas iTTempDatas = _datas.ITTempDatas;
		if (iTTempDatas.FrameActive)
		{
			iTTempDatas.FrameActive = false;
		}
	}

	public void CollectLoadedPagesIT(ClipConfigs configs, ClipDatas datas, NativeList<int> pageIndices)
	{
		if (pageIndices.Length <= 0)
		{
			return;
		}
		using (ClipProfilerHelper.ITUpdaterUpdateIndirectionTexture.Auto())
		{
			new ClipITCollectLoadedJob
			{
				Pages = datas.PageDatas.Pages,
				Tiles = datas.TileDatas.Tiles,
				PageIndices = pageIndices,
				WriteRequests = datas.ITTempDatas.WriteRequests,
				ItSize = datas.ITDatas.ITSize,
				SkipMipMask = configs.GetSkipMipMask()
			}.Run();
		}
	}

	public void CollectFallbackPagesIT(ClipConfigs configs, ClipDatas datas, NativeList<int> pageIndices)
	{
		if (pageIndices.Length <= 0)
		{
			return;
		}
		using (ClipProfilerHelper.ITUpdaterWriteFallbackIT.Auto())
		{
			new ClipITCollectFallbackJob
			{
				Pages = datas.PageDatas.Pages,
				Mips = datas.PageDatas.Mips,
				Tiles = datas.TileDatas.Tiles,
				PageIndices = pageIndices,
				WriteRequests = datas.ITTempDatas.WriteRequests,
				ItSize = datas.ITDatas.ITSize,
				MaxMip = configs.MaxMip,
				SkipMipMask = configs.GetSkipMipMask()
			}.Run();
		}
	}

	public void RebuildIndirectionTexture(CommandBuffer cmd, ClipConfigs configs, float3 terrainPos)
	{
		using (ClipProfilerHelper.ITUpdaterRebuildIndirectionTexture.Auto())
		{
			ClipITTempDatas iTTempDatas = _datas.ITTempDatas;
			iTTempDatas.WriteRequests.Clear();
			cmd.SetRenderTarget(_datas.PageDatas.IndirectionId);
			cmd.ClearRenderTarget(clearDepth: false, clearColor: true, Color.white);
			new ClipITRebuildJob
			{
				Pages = _datas.PageDatas.Pages,
				Mips = _datas.PageDatas.Mips,
				Tiles = _datas.TileDatas.Tiles,
				WriteRequests = iTTempDatas.WriteRequests,
				ItSize = _datas.ITDatas.ITSize,
				MaxMip = configs.MaxMip,
				PageWorldSize = configs.PageWorldSize,
				TerrainPos = terrainPos,
				SkipMipMask = configs.GetSkipMipMask()
			}.Run();
			cmd.SetRenderTarget(new RenderTargetIdentifier(BuiltinRenderTextureType.None));
			DispatchITUpdate(cmd, _datas.PageDatas.IndirectionId, enableGPUProfiler: false);
		}
	}

	public void CollectEvictPagesIT(ClipConfigs configs, ClipDatas datas)
	{
		using (ClipProfilerHelper.ITUpdaterProcessEvictPages.Auto())
		{
			NativeList<int> evictPages = datas.PageTempDatas.EvictPages;
			if (evictPages.Length > 0)
			{
				new ClipITCollectEvictJob
				{
					Pages = datas.PageDatas.Pages,
					Mips = datas.PageDatas.Mips,
					Tiles = datas.TileDatas.Tiles,
					EvictPages = evictPages,
					WriteRequests = datas.ITTempDatas.WriteRequests,
					ItSize = datas.ITDatas.ITSize,
					MaxMip = configs.MaxMip,
					SkipMipMask = configs.GetSkipMipMask()
				}.Run();
			}
		}
	}

	public void CollectClearPagesIT(ClipConfigs configs, ClipDatas datas)
	{
		using (ClipProfilerHelper.ITUpdaterProcessClearPages.Auto())
		{
			NativeList<int> clearPages = datas.PageTempDatas.ClearPages;
			if (clearPages.Length > 0)
			{
				new ClipITCollectClearJob
				{
					Pages = datas.PageDatas.Pages,
					Mips = datas.PageDatas.Mips,
					Tiles = datas.TileDatas.Tiles,
					ClearPages = clearPages,
					WriteRequests = datas.ITTempDatas.WriteRequests,
					ItSize = datas.ITDatas.ITSize,
					MaxMip = configs.MaxMip,
					SkipMipMask = configs.GetSkipMipMask()
				}.Run();
			}
		}
	}

	public void ResetClearPagesBookkeeping(ClipDatas datas)
	{
		NativeList<int> clearPages = datas.PageTempDatas.ClearPages;
		if (clearPages.Length > 0)
		{
			new ClipResetClearPagesBookkeepingJob
			{
				Pages = datas.PageDatas.Pages,
				ClearPages = clearPages
			}.Run();
		}
	}

	private ITWriteRequest[] SortWriteRequestsByMipDescending(NativeList<ITWriteRequest> requests, int count)
	{
		if (_sortSortedBuffer == null || _sortSortedBuffer.Length < count)
		{
			_sortSortedBuffer = new ITWriteRequest[count];
			_sortKeys = new int[count];
			_sortOrder = new int[count];
		}
		NativeArray<ITWriteRequest> nativeArray = requests.AsArray();
		for (int i = 0; i < count; i++)
		{
			_sortKeys[i] = nativeArray.get_Item(i).BlockSize.x;
			_sortOrder[i] = i;
		}
		Array.Sort(_sortOrder, 0, count, _sortComparer);
		for (int j = 0; j < count; j++)
		{
			_sortSortedBuffer[j] = nativeArray.get_Item(_sortOrder[j]);
		}
		return _sortSortedBuffer;
	}

	public static int FindLoadedAncestorPageIndex(ClipConfigs configs, ClipDatas datas, int2 worldCoord, int mip)
	{
		return ClipJobUtility.FindLoadedAncestorPageIndex(datas.PageDatas.Pages, datas.PageDatas.Mips, worldCoord, mip, configs.MaxMip, configs.GetSkipMipMask());
	}

	public void Dispose()
	{
		_datas = null;
		_sortSortedBuffer = null;
		_sortKeys = null;
		_sortOrder = null;
		_sortComparer = null;
	}
}
