using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GLC_Data", menuName = "AlanTool/Ground Light Capture/Data")]
public class GLC_Data : ScriptableObject
{
	[Header("Texture")]
	[Tooltip("捕获的烘焙间接光照。RGBM 编码（默认）或 LinearRGB。")]
	public Texture2D GroundBakedLight;

	[Tooltip("低频地表颜色。RGB=颜色，A=Contact AO。")]
	public Texture2D GroundLowFreqAlbedo;

	[Tooltip("捕获的 Shadow Mask。R8 线性空间，0=完全阴影，1=完全光照。")]
	public Texture2D GroundShadowMask;

	[Tooltip("GroundBakedLight 的存储编码。")]
	[Header("Texture Encoding")]
	public JCINBJHHOMC BakedLightEncoding = JCINBJHHOMC.RGBM;

	[Tooltip("RGBM 解码范围。运行时解码: rgb * a * range。降低可提升阴影区量化精度。")]
	[Range(1f, 32f)]
	public float BakedLightRGBMRange = 4f;

	[Header("World Layout")]
	[Tooltip("纹理左下角的世界空间原点（XZ）。")]
	public Vector3 WorldOrigin;

	[Tooltip("纹理覆盖的世界尺寸 XZ（米）。双轴独立，支持非正方形地图。")]
	public Vector2 WorldRangeXZ = new Vector2(256f, 256f);

	[Tooltip("高度下限。范围外的对象不采样此地表光照数据。")]
	[Header("Height Layer")]
	public float HeightMin = -100000f;

	[Tooltip("高度上限。用于桥梁、洞穴等多层场景。")]
	public float HeightMax = 100000f;

	[Header("Capture Resolution")]
	[Tooltip("最大光照分辨率上限。实际分辨率双轴独立计算 = Clamp(CeilToInt(WorldRangeXZ/采样精度), 32, 此值)。")]
	public int MaxBakedLightRes = 1024;

	[Tooltip("低频色分辨率 = Clamp(CeilToInt(光照分辨率 × 此比例), 16, 光照分辨率)。不做 2 的幂上取整。")]
	[Range(0.1f, 1f)]
	public float LowFreqAlbedoRatio = 0.5f;

	[Range(0f, 2f)]
	[Tooltip("间接光照强度乘数。")]
	[Header("Runtime Strength")]
	public float BakedLightStrength = 0.15f;

	[Tooltip("捕获间接光照的色饱和度。0=灰度, 1=原始色。降低可减轻阴影区的色彩深度。")]
	[Range(0f, 1f)]
	public float BakedLightSaturation = 1f;

	[Tooltip("GLC 阴影区方向性环境光调制。负数压暗，正数提亮，0=关闭。算法同 GFShadowAmbientBoost。")]
	[Range(-1f, 1f)]
	public float ShadowBoost;

	[Range(0f, 1f)]
	[Tooltip("ShadowBoost 着色强度。0=灰色增强, 1=主光色增强。")]
	public float ShadowBoostColorInfluence;

	[Tooltip("草/小道具向低频地表色融合的权重。")]
	[Range(0f, 1f)]
	public float LowFreqAlbedoBlend;

	[Range(0f, 2f)]
	[Tooltip("Contact AO 压暗强度（来自 LowFreqAlbedo.A）。")]
	public float ContactAOStrength = 1f;

	[Header("ShadowMask")]
	[Tooltip("ShadowMask 烘焙阴影的贡献权重。0=关闭 baked shadow, 1=全量。与实时阴影取 min 使用。")]
	[Range(0f, 1f)]
	public float ShadowMaskStrength = 1f;

	[NonSerialized]
	public bool _suppressOnValidate;

	public bool HasBakedLight => GroundBakedLight != null;

	public bool HasLowFreqAlbedo => GroundLowFreqAlbedo != null;

	public bool HasShadowMask => GroundShadowMask != null;
}
