using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Core;

[CreateAssetMenu(fileName = "ast_terrain_vt_config_override", menuName = "VT/Configs/TerrainOverride")]
public class VTTerrainConfigOverride : ScriptableObject
{
	[Header("VT 贴图尺寸")]
	[Tooltip("Tile有效像素大小（不含Boarder），-1表示不覆盖")]
	public int TileSize = -1;

	[Tooltip("边缘外扩像素数，-1表示不覆盖")]
	public int BoarderSize = -1;

	[Tooltip("物理纹理大小，-1表示不覆盖")]
	public int PhysicalSize = -1;

	[Header("Terrain")]
	[Tooltip("每个Page对应的世界大小，-1表示不覆盖")]
	public int PageWorldSize = -1;

	[Header("加载范围")]
	[Tooltip("默认 LoadRange，-1表示不覆盖")]
	public int DefaultLoadRange = -1;

	[Tooltip("按 Mip 级别覆盖 LoadRange，null表示不覆盖")]
	public int[] OverrideLoadRanges;

	[Tooltip("每帧最大Page处理数，-1表示不覆盖")]
	public int MaxPagePerFrame = -1;

	[Header("Mip 跳过")]
	[Tooltip("需要跳过的 Mip 级别列表，null 表示不覆盖")]
	public List<int> SkipMips;

	[Header("Finalizer 资源释放")]
	[Tooltip("Finalizer RT/Encoder 空闲释放阈值。-1=不覆盖(使用默认), 0=用完即释放, >0=连续N帧未使用则释放")]
	public int FinalizerIdleThreshold = -2;
}
