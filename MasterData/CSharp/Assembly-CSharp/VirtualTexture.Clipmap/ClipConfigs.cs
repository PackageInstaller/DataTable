using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace VirtualTexture.Clipmap;

[Serializable]
public class ClipConfigs
{
	public int DefaultLoadRange = 1;

	public int[] OverrideLoadRanges;

	[Header("每个Page对应的世界大小，需要能够被地块大小（256）整除")]
	public int PageWorldSize = 8;

	public int MaxMip = 5;

	public int PagePhysicalSize = 256;

	[Header("Physical Texture")]
	public int PhysicalTextureSize = 1024;

	[Header("IT ComputeShader")]
	[Tooltip("IT 写入 ComputeShader（ClipITUpdate.compute），由调用方在 Inspector 中赋值")]
	public ComputeShader ITComputeShader;

	[Header("纹理格式（由VTConfigs同步）")]
	public GraphicsFormat[] Formats;

	public int BoarderSize = 4;

	public int TileSize = 256;

	[Header("分帧")]
	public int MaxPagePerFrame = 4;

	[Header("Atlas 批次渲染")]
	[Tooltip("是否启用 Atlas 批次渲染。启用后多 Page 渲染时使用 Atlas 合批路径，禁用则逐个 DrawPage")]
	public bool UseAtlas = true;

	[Tooltip("Atlas 网格大小（2=2x2=4个slot, 3=3x3=9个slot）。多 Page 渲染时使用 Atlas 批次路径，超过容量自动分批")]
	public int AtlasGridSize = 2;

	[Header("更新模式")]
	[Tooltip("勾选使用 ClipPageValidateJob（全量遍历所有Page），否则使用 ClipPageUpdateJob（仅遍历LoadRange内）")]
	public bool UseFullValidate;

	[Header("IT 更新模式")]
	[Tooltip("Rebuild=每帧全量重建IT, Incremental=事件驱动增量补丁, Auto=自动选择")]
	public EClipITUpdateMode ITUpdateMode = EClipITUpdateMode.Auto;

	[Header("Auto 模式 Rebuild 触发条件")]
	[Tooltip("累计 page 更新数达到此阈值时触发 Rebuild（0=不触发）")]
	public int AutoRebuildAccumulatedThreshold = 50;

	[Tooltip("单帧 page 更新数达到此阈值时触发 Rebuild（0=不触发）")]
	public int AutoRebuildFrameThreshold = 20;

	[Header("Finalizer 资源释放")]
	[Tooltip("Finalizer RT/Encoder 空闲释放阈值。-1=常驻(默认), 0=用完即释放, >0=连续N帧未使用则释放")]
	public int FinalizerIdleThreshold = -1;

	public TerrainConfigs terrainConfigs = new TerrainConfigs();

	public List<int> SkipMips;

	public int TileSizeWithBoarder => TileSize + BoarderSize * 2;

	public int IndirectionSize => terrainConfigs.SectorSize * 4 / PageWorldSize;

	public Vector4 BoarderPrm
	{
		get
		{
			float num = (float)TileSize / (float)TileSizeWithBoarder;
			float num2 = (float)BoarderSize / (float)PhysicalTextureSize;
			return new Vector4(num, num, num2, num2);
		}
	}

	public int GetSkipMipMask()
	{
		int num = 0;
		if (SkipMips != null)
		{
			foreach (int skipMip in SkipMips)
			{
				num |= 1 << skipMip;
			}
		}
		return num;
	}

	public int GetLoadRange(int mip)
	{
		if (OverrideLoadRanges == null || OverrideLoadRanges.Length <= mip)
		{
			return DefaultLoadRange;
		}
		return OverrideLoadRanges[mip];
	}
}
