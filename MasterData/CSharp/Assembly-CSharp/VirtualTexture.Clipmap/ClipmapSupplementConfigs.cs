using System;
using System.Collections.Generic;
using UnityEngine;

namespace VirtualTexture.Clipmap;

[Serializable]
public class ClipmapSupplementConfigs
{
	[Header("IT ComputeShader")]
	[Tooltip("IT 写入 ComputeShader（ClipITUpdate.compute），由调用方在 Inspector 中赋值")]
	public ComputeShader ITComputeShader;

	[Header("LoadRange")]
	[Tooltip("默认 LoadRange，控制每个 Mip 级别的 Page 加载范围")]
	public int DefaultLoadRange = 1;

	[Tooltip("按 Mip 级别覆盖 LoadRange，数组索引对应 Mip 级别；null 或长度不足时回退到 DefaultLoadRange")]
	public int[] OverrideLoadRanges;

	[Header("Page 更新模式")]
	[Tooltip("勾选使用 ClipPageValidateJob（全量遍历所有Page），否则使用 ClipPageUpdateJob（仅遍历LoadRange内）")]
	public bool UseFullValidate;

	[Header("IT 更新模式")]
	[Tooltip("Rebuild=每帧全量重建IT, Incremental=事件驱动增量补丁, Auto=自动选择")]
	public EClipITUpdateMode ITUpdateMode = EClipITUpdateMode.Auto;

	public int MaxPagePerFrame = 4;

	[Header("Atlas 批次渲染")]
	[Tooltip("是否启用 Atlas 批次渲染。启用后多 Page 渲染时使用 Atlas 合批路径，禁用则逐个 DrawPage")]
	public bool UseAtlas = true;

	[Tooltip("Atlas 网格大小（2=2x2=4个slot, 3=3x3=9个slot）。多 Page 渲染时使用 Atlas 批次路径，超过容量自动分批")]
	public int AtlasGridSize = 2;

	[Header("Mip 跳过")]
	[Tooltip("需要跳过的 Mip 级别列表（最低 Mip 0 和最高 Mip MaxMip 不能被跳过）")]
	public List<int> SkipMips = new List<int>();

	[Tooltip("累计 page 更新数达到此阈值时触发 Rebuild（0=不触发）")]
	public int AutoRebuildAccumulatedThreshold = 50;

	[Tooltip("单帧 page 更新数达到此阈值时触发 Rebuild（0=不触发）")]
	public int AutoRebuildFrameThreshold = 20;

	[Header("Finalizer 资源释放")]
	[Tooltip("Finalizer RT/Encoder 空闲释放阈值。-1=常驻(默认), 0=用完即释放, >0=连续N帧未使用则释放")]
	public int FinalizerIdleThreshold = -1;
}
