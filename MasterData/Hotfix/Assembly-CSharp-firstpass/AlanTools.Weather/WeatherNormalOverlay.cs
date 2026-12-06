using System;
using UnityEngine;

namespace AlanTools.Weather;

[Serializable]
public class WeatherNormalOverlay
{
	[Tooltip("分布覆盖率。值越大=效果覆盖范围越大。0=无效果，1=全覆盖")]
	[Range(0f, 1f)]
	[Header("分布阈值")]
	public float maskThreshold = 0.5f;

	[Range(0.01f, 0.3f)]
	[Tooltip("smoothstep 过渡带半宽。阈值较低时（如 <0.1）调大到 0.08~0.15 消除 banding")]
	public float maskSoftness = 0.03f;

	[Tooltip("遮罩→视觉过渡锐度。值越小边缘越硬（贴图抠像感），越大过渡越柔和")]
	[Range(0.01f, 1f)]
	public float edgeTransition = 0.15f;

	[Tooltip("表面朝上程度对覆盖的影响权重。0=物理渐变（saturate(normal.y)，越平越满），1=硬阈值（法线朝上即全覆盖，植被友好）。lerp(saturate, step(0), weight)")]
	[Range(0f, 1f)]
	public float facingWeight;

	[Tooltip("RG=法线, A=分布遮罩。null 时效果不渲染")]
	[Header("贴图")]
	public Texture2D normalTex;

	[Tooltip("法线贴图世界空间覆盖尺寸（米）。uv = worldPos.xz / scale + offset。值越大覆盖越大、重复越稀疏。仅作用于 RG 法线通道")]
	[Header("法线 UV")]
	public Vector2 normalScale = new Vector2(5f, 5f);

	[Tooltip("法线贴图 UV 偏移（米）。仅作用于 RG 法线通道")]
	public Vector2 normalOffset = Vector2.zero;

	[Header("遮罩 UV")]
	[Tooltip("遮罩贴图世界空间覆盖尺寸（米）。独立于法线 Scale，可大尺度控分布 + 小尺度法线细节。仅作用于 A 通道")]
	public Vector2 maskScale = new Vector2(5f, 5f);

	[Tooltip("遮罩贴图 UV 偏移（米）。仅作用于 A 通道")]
	public Vector2 maskOffset = Vector2.zero;

	[Range(0f, 2f)]
	[Tooltip("法线强度倍乘。0=平面，1=默认，2=双倍凹凸")]
	[Header("法线参数")]
	public float normalStrength = 1f;

	[Range(0f, 1f)]
	[Tooltip("底面法线保留度。0=完全替换为贴图法线，1=底面细节完全透出")]
	public float normalBlend = 0.3f;

	public void KJPAEIEDGPN(string DOBECFGDNCH)
	{
		if (!(normalTex == null))
		{
			Shader.SetGlobalTexture(DOBECFGDNCH + "TexBase", normalTex);
			Shader.SetGlobalVector(DOBECFGDNCH + "NormalScale", normalScale);
			Shader.SetGlobalVector(DOBECFGDNCH + "NormalOffset", normalOffset);
			Shader.SetGlobalVector(DOBECFGDNCH + "MaskScale", maskScale);
			Shader.SetGlobalVector(DOBECFGDNCH + "MaskOffset", maskOffset);
			Shader.SetGlobalFloat(DOBECFGDNCH + "NormalStrength", normalStrength);
			Shader.SetGlobalFloat(DOBECFGDNCH + "NormalBlend", normalBlend);
			Shader.SetGlobalFloat(DOBECFGDNCH + "Amount", 1f - maskThreshold);
			Shader.SetGlobalFloat(DOBECFGDNCH + "MaskSoftness", maskSoftness);
			Shader.SetGlobalFloat(DOBECFGDNCH + "ThinEdge", edgeTransition);
			Shader.SetGlobalFloat(DOBECFGDNCH + "FacingWeight", facingWeight);
		}
	}

	public void EPHKKNJJCAB(string DOBECFGDNCH)
	{
		Shader.SetGlobalTexture(DOBECFGDNCH + "TexBase", null);
		Shader.SetGlobalFloat(DOBECFGDNCH + "Amount", 1f);
	}
}
