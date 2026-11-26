using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipDebugFinalizer
{
	public string AssetPath;

	public Texture2D DebugTexture;

	public Vector2 TexWorldSize;

	public ClipFileLogger Logger;

	public int DebugMip = -1;

	private CommandBuffer _ptCmdBuffer;

	private List<Texture2D> _ptTempTextures;

	private Color32[] _cachedDebugPixels;

	private int _cachedDebugTextureWidth;

	private int _cachedDebugTextureHeight;

	public ClipITUpdater ITUpdater { get; private set; }

	public ClipDebugFinalizer()
	{
		ITUpdater = new ClipITUpdater();
		_ptCmdBuffer = new CommandBuffer
		{
			name = "Clipmap.PTUpdate"
		};
		_ptTempTextures = new List<Texture2D>();
	}

	public void SyncSubModules()
	{
		ITUpdater.Logger = Logger;
		ITUpdater.DebugMip = DebugMip;
	}

	public void Update(ClipConfigs configs, ClipDatas datas, bool isRebuildMode = false)
	{
		SyncSubModules();
		using (ClipProfilerHelper.FinalizerUpdate.Auto())
		{
			NativeList<int> addPages = datas.PageTempDatas.AddPages;
			NativeList<int> pendingPages = datas.PageTempDatas.PendingPages;
			if (addPages.Length <= 0 && pendingPages.Length <= 0)
			{
				return;
			}
			NativeArray<ClipPageData> pages = datas.PageDatas.Pages;
			_ = datas.PageDatas.Mips;
			int maxMip = configs.MaxMip;
			int maxPagePerFrame = configs.MaxPagePerFrame;
			if (HasPhysicalUpdateNeeded(configs, datas))
			{
				CacheDebugTexturePixels();
			}
			NativeList<int> pageIndices = new NativeList<int>(Allocator.TempJob);
			NativeList<int> pageIndices2 = new NativeList<int>(Allocator.TempJob);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < pendingPages.Length; i++)
			{
				int value = pendingPages.get_Item(i);
				ClipPageData clipPageData = pages.get_Item(value);
				if (clipPageData.Status == EClipPageStatus.Fallback && (DebugMip < 0 || clipPageData.Mip == DebugMip) && (clipPageData.Mip == maxMip || num < maxPagePerFrame))
				{
					UpdatePhysicalTexture(configs, datas, clipPageData);
					if (!isRebuildMode)
					{
						pageIndices.Add(in value);
					}
					clipPageData.Status = EClipPageStatus.Loaded;
					pages.set_Item(value, clipPageData);
					num++;
				}
			}
			for (int j = 0; j < addPages.Length; j++)
			{
				int value2 = addPages.get_Item(j);
				ClipPageData clipPageData2 = pages.get_Item(value2);
				if (DebugMip >= 0 && clipPageData2.Mip != DebugMip)
				{
					continue;
				}
				if (clipPageData2.Mip != maxMip && num >= maxPagePerFrame)
				{
					if (isRebuildMode)
					{
						clipPageData2.Status = EClipPageStatus.Fallback;
					}
					else
					{
						clipPageData2.Status = EClipPageStatus.Fallback;
						pageIndices2.Add(in value2);
					}
					pages.set_Item(value2, clipPageData2);
					num2++;
					continue;
				}
				if (Logger != null)
				{
					ClipTileData clipTileData = datas.TileDatas.Tiles.get_Item(clipPageData2.TargetTileIndex);
					Logger.Log($"[ClipDebugFinalizer] AddPage[{j}] pageIndex={value2} mip={clipPageData2.Mip} worldCoord=({clipPageData2.WorldCoord.x},{clipPageData2.WorldCoord.y}) localCoord=({clipPageData2.LocalCoord.x},{clipPageData2.LocalCoord.y}) tile=({clipTileData.TileX},{clipTileData.TileY},d{clipTileData.Depth}) status={clipPageData2.Status}");
				}
				UpdatePhysicalTexture(configs, datas, clipPageData2);
				if (!isRebuildMode)
				{
					pageIndices.Add(in value2);
				}
				clipPageData2.Status = EClipPageStatus.Loaded;
				pages.set_Item(value2, clipPageData2);
				num++;
			}
			if (!isRebuildMode)
			{
				ITUpdater.CollectLoadedPagesIT(configs, datas, pageIndices);
				ITUpdater.CollectFallbackPagesIT(configs, datas, pageIndices2);
				CommandBuffer commandBuffer = CommandBufferPool.Get("Clipmap Debug IT Update");
				ITUpdater.DispatchITUpdate(commandBuffer, datas.PageDatas.IndirectionId);
				Graphics.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				CommandBufferPool.Release(commandBuffer);
			}
			pageIndices.Dispose();
			pageIndices2.Dispose();
			ExecutePTCommands();
			if (Logger != null && (num > 0 || num2 > 0))
			{
				Logger.Log($"[ClipDebugFinalizer] Update summary: processed={num} deferred={num2} totalAddPages={addPages.Length} mode={configs.ITUpdateMode}");
			}
			addPages.Clear();
		}
	}

	private void CacheDebugTexturePixels()
	{
		using (ClipProfilerHelper.PTUpdaterCacheDebugTexture.Auto())
		{
			_cachedDebugPixels = DebugTexture.GetPixels32();
			_cachedDebugTextureWidth = DebugTexture.width;
			_cachedDebugTextureHeight = DebugTexture.height;
		}
	}

	private void UpdatePhysicalTexture(ClipConfigs configs, ClipDatas datas, ClipPageData page)
	{
		using (ClipProfilerHelper.PTUpdaterUpdatePhysicalTexture.Auto())
		{
			int targetTileIndex = page.TargetTileIndex;
			ClipTileData clipTileData = datas.TileDatas.Tiles.get_Item(targetTileIndex);
			int pagePhysicalSize = configs.PagePhysicalSize;
			int dstX = clipTileData.TileX * pagePhysicalSize;
			int dstY = clipTileData.TileY * pagePhysicalSize;
			int depth = clipTileData.Depth;
			float xMin = page.WorldRect.xMin;
			float yMin = page.WorldRect.yMin;
			float width = page.WorldRect.width;
			float height = page.WorldRect.height;
			Color32[] array = new Color32[pagePhysicalSize * pagePhysicalSize];
			for (int i = 0; i < pagePhysicalSize; i++)
			{
				float num = (yMin + (float)i / (float)pagePhysicalSize * height) % TexWorldSize.y / TexWorldSize.y;
				if (num < 0f)
				{
					num++;
				}
				int num2 = (int)(num * (float)_cachedDebugTextureHeight) % _cachedDebugTextureHeight;
				for (int j = 0; j < pagePhysicalSize; j++)
				{
					float num3 = (xMin + (float)j / (float)pagePhysicalSize * width) % TexWorldSize.x / TexWorldSize.x;
					if (num3 < 0f)
					{
						num3++;
					}
					int num4 = (int)(num3 * (float)_cachedDebugTextureWidth) % _cachedDebugTextureWidth;
					array[i * pagePhysicalSize + j] = _cachedDebugPixels[num2 * _cachedDebugTextureWidth + num4];
				}
			}
			Texture2D texture2D = new Texture2D(pagePhysicalSize, pagePhysicalSize, DefaultFormat.LDR, 0, TextureCreationFlags.None);
			texture2D.SetPixels32(array);
			texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
			_ptTempTextures.Add(texture2D);
			_ptCmdBuffer.CopyTexture(texture2D, 0, 0, 0, 0, pagePhysicalSize, pagePhysicalSize, datas.PhysicalIds[0], depth, 0, dstX, dstY);
		}
	}

	private void ExecutePTCommands()
	{
		if (_ptCmdBuffer.sizeInBytes > 0)
		{
			using (ClipProfilerHelper.PTUpdaterExecute.Auto())
			{
				Graphics.ExecuteCommandBuffer(_ptCmdBuffer);
			}
		}
		_ptCmdBuffer.Clear();
		CleanupPTTempTextures();
	}

	private void CleanupPTTempTextures()
	{
		for (int i = 0; i < _ptTempTextures.Count; i++)
		{
			Object.Destroy(_ptTempTextures.get_Item(i));
		}
		_ptTempTextures.Clear();
	}

	private bool HasPhysicalUpdateNeeded(ClipConfigs configs, ClipDatas datas)
	{
		NativeList<int> addPages = datas.PageTempDatas.AddPages;
		NativeList<int> pendingPages = datas.PageTempDatas.PendingPages;
		NativeArray<ClipPageData> pages = datas.PageDatas.Pages;
		int maxMip = configs.MaxMip;
		int maxPagePerFrame = configs.MaxPagePerFrame;
		int num = 0;
		for (int i = 0; i < pendingPages.Length; i++)
		{
			ClipPageData clipPageData = pages.get_Item(pendingPages.get_Item(i));
			if (clipPageData.Status == EClipPageStatus.Fallback)
			{
				if (clipPageData.Mip == maxMip)
				{
					return true;
				}
				num++;
				if (num <= maxPagePerFrame)
				{
					return true;
				}
			}
		}
		for (int j = 0; j < addPages.Length; j++)
		{
			if (pages.get_Item(addPages.get_Item(j)).Mip == maxMip)
			{
				return true;
			}
			num++;
			if (num <= maxPagePerFrame)
			{
				return true;
			}
		}
		return false;
	}

	public void RebuildIndirectionTexture(ClipConfigs configs, ClipDatas datas, float3 terrainPos)
	{
		SyncSubModules();
		CommandBuffer commandBuffer = CommandBufferPool.Get("Clipmap Debug IT Rebuild");
		ITUpdater.RebuildIndirectionTexture(commandBuffer, configs, terrainPos);
		Graphics.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public void ProcessEvictPages(ClipConfigs configs, ClipDatas datas)
	{
		SyncSubModules();
		ITUpdater.CollectEvictPagesIT(configs, datas);
	}

	public void ProcessClearPages(ClipConfigs configs, ClipDatas datas)
	{
		SyncSubModules();
		ITUpdater.CollectClearPagesIT(configs, datas);
	}

	public void ResetClearPagesBookkeeping(ClipDatas datas)
	{
		ITUpdater.ResetClearPagesBookkeeping(datas);
	}
}
