using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipFinalizer : IDisposable
{
	private ClipConfigs _configs;

	private VTConfigs _commonConfigs;

	private RVTConfigs _rvtConfigs;

	private int2 _rtSize;

	private ClipDatas _datas;

	private int _idleThreshold;

	public int AtlasCapacity
	{
		get
		{
			int atlasGridSize = _configs.AtlasGridSize;
			return atlasGridSize * atlasGridSize;
		}
	}

	public ClipFinalizer(ClipDatas datas, ClipConfigs configs, VTConfigs commonConfigs, RVTConfigs rvtConfigs)
	{
		_datas = datas;
		_configs = configs;
		_commonConfigs = commonConfigs;
		_rvtConfigs = rvtConfigs;
		_rtSize = new int2(commonConfigs.TileSizeWithBoarder, commonConfigs.TileSizeWithBoarder);
		_idleThreshold = rvtConfigs.FinalizerIdleThreshold;
	}

	public void DrawPage(CommandBuffer cmd, ClipPageData page, ClipTileData tile, VTRenderConfigs renderConfigs, RenderTargetIdentifier[] physicalTextures)
	{
		EnsureResources();
		ClipFinalizerDatas finalizerDatas = _datas.FinalizerDatas;
		cmd.SetRenderTarget(finalizerDatas.RTIds, finalizerDatas.RTIds[0]);
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.ClearRenderTarget(clearDepth: true, clearColor: true, Color.clear);
		cmd.DrawMesh(VTUtils.fullscreenMesh, Matrix4x4.identity, renderConfigs.Mat, 0, renderConfigs.RenderPass, renderConfigs.Block);
		int x = _rtSize.x;
		int dstX = tile.TileX * x;
		int dstY = tile.TileY * x;
		int num = Mathf.Min(finalizerDatas.Encoder.LayerCount, physicalTextures.Length);
		int groupCount = finalizerDatas.Encoder.GroupCount;
		for (int i = 0; i < num; i++)
		{
			finalizerDatas.Encoder.EncodeLayer(cmd, i);
			cmd.CopyTexture(finalizerDatas.Encoder.EncoderId, 0, 0, 0, 0, groupCount, groupCount, physicalTextures[i], tile.Depth, 0, dstX, dstY);
		}
	}

	public void DrawPagesAtlas(CommandBuffer cmd, ClipDatas datas, NativeList<int> drawPageIndices, int startIndex, int count, ClipPageRenderer pageRenderer)
	{
		EnsureResources();
		ClipFinalizerDatas finalizerDatas = _datas.FinalizerDatas;
		if (finalizerDatas.AtlasRT == null)
		{
			return;
		}
		int atlasGridSize = _configs.AtlasGridSize;
		int x = _rtSize.x;
		int y = _rtSize.y;
		cmd.SetRenderTarget(finalizerDatas.AtlasRTIds, finalizerDatas.AtlasRTIds[0]);
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.ClearRenderTarget(clearDepth: true, clearColor: true, Color.clear);
		NativeArray<ClipPageData> pages = datas.PageDatas.Pages;
		VTRenderConfigs renderConfigs = pageRenderer.RenderConfigs;
		for (int i = 0; i < count; i++)
		{
			int index = drawPageIndices.get_Item(startIndex + i);
			ClipPageData page = pages.get_Item(index);
			int num = i % atlasGridSize;
			int num2 = i / atlasGridSize;
			cmd.SetViewport(new Rect(num * x, num2 * y, x, y));
			pageRenderer.SetupPageUV(datas, page);
			cmd.DrawMesh(VTUtils.fullscreenMesh, Matrix4x4.identity, renderConfigs.Mat, 0, renderConfigs.RenderPass, renderConfigs.Block);
		}
		NativeArray<ClipTileData> tiles = datas.TileDatas.Tiles;
		int num3 = x;
		int num4 = Mathf.Min(finalizerDatas.AtlasEncoder.LayerCount, datas.PhysicalIds.Length);
		int groupCount = finalizerDatas.Encoder.GroupCount;
		for (int j = 0; j < num4; j++)
		{
			finalizerDatas.AtlasEncoder.EncodeLayer(cmd, j);
			for (int k = 0; k < count; k++)
			{
				int index2 = drawPageIndices.get_Item(startIndex + k);
				ClipTileData clipTileData = tiles.get_Item(pages.get_Item(index2).TargetTileIndex);
				int num5 = k % atlasGridSize;
				int num6 = k / atlasGridSize;
				int srcX = num5 * groupCount;
				int srcY = num6 * groupCount;
				int dstX = clipTileData.TileX * num3;
				int dstY = clipTileData.TileY * num3;
				cmd.CopyTexture(finalizerDatas.AtlasEncoder.EncoderId, 0, 0, srcX, srcY, groupCount, groupCount, datas.PhysicalIds[j], clipTileData.Depth, 0, dstX, dstY);
			}
		}
	}

	public void EnsureResources()
	{
		if (_idleThreshold == -1)
		{
			return;
		}
		ClipFinalizerDatas finalizerDatas = _datas.FinalizerDatas;
		if (finalizerDatas != null)
		{
			if (finalizerDatas.RT == null || finalizerDatas.RT.Length == 0 || finalizerDatas.RT[0] == null)
			{
				ClipInitSystem.CreateFinalizer(_datas, _commonConfigs, _rvtConfigs);
			}
			if (_configs != null && ClipGlobalConfigs.EffectiveUseAtlas(_configs.UseAtlas) && (finalizerDatas.AtlasRT == null || finalizerDatas.AtlasRT.Length == 0 || finalizerDatas.AtlasRT[0] == null))
			{
				EnsureAtlasResources(_configs.AtlasGridSize);
			}
			finalizerDatas.IdleFrameCount = 0;
		}
	}

	public void TickIdleCheck(bool hasDrawPages)
	{
		if (_idleThreshold == -1)
		{
			return;
		}
		ClipFinalizerDatas finalizerDatas = _datas.FinalizerDatas;
		if (finalizerDatas == null || !finalizerDatas.IsResourcesCreated)
		{
			return;
		}
		if (hasDrawPages)
		{
			finalizerDatas.IdleFrameCount = 0;
			return;
		}
		finalizerDatas.IdleFrameCount++;
		if (finalizerDatas.IdleFrameCount > _idleThreshold)
		{
			ClipInitSystem.ReleaseFinalizerResources(_datas);
		}
	}

	public void EnsureAtlasResources(int atlasGridSize)
	{
		ClipInitSystem.EnsureAtlasResources(_datas, _commonConfigs, _rvtConfigs, atlasGridSize);
	}

	public void Dispose()
	{
		_configs = null;
		_commonConfigs = null;
		_rvtConfigs = null;
		_datas = null;
	}
}
