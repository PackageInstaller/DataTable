using System;
using UnityEngine;

namespace AlanTools.Weather;

[CreateAssetMenu(fileName = "SkyOcclusionData", menuName = "AlanTool/SkyOcclusionData")]
public class SkyOcclusionData : ScriptableObject
{
	private static readonly int SKY_OCCLUSION_ID = Shader.PropertyToID("_RoadTexBase");

	private static readonly int SKY_OCCLUSION_ORIGIN_ID = Shader.PropertyToID("_WeatherSkyOcclusionOrigin");

	private static readonly int SKY_OCCLUSION_WORLD_PARAMS_ID = Shader.PropertyToID("_WeatherSkyOcclusionWorldParams");

	private static readonly int SKY_OCCLUSION_ENABLED_ID = Shader.PropertyToID("_WeatherSkyOcclusionEnabled");

	private static readonly int SDF_PARAMS_ID = Shader.PropertyToID("_WeatherSkyOcclusionSdfParams");

	public float signedDistanceRangeMeters = 4f;

	[Tooltip("以遮挡边界为中心的完整过渡宽度。修改立即生效，无需重新烘焙；不能超过编码范围的两倍。")]
	[Min(0.01f)]
	public float softEdgeWidthMeters = 0.5f;

	[Tooltip("GLC 烘焙的 R8 距离场：小于0.5为遮挡，大于0.5为露天")]
	public Texture2D skyOcclusionTexture;

	[Tooltip("纹理左下角的世界空间原点 XZ。烘焙时自动填入")]
	public Vector2 skyOcclusionOrigin;

	[Tooltip("纹理覆盖的世界尺寸 XZ（米）。烘焙时自动填入")]
	public Vector2 skyOcclusionWorldRange = new Vector2(256f, 256f);

	public event Action NGHMHHLCKCF;

	public void KJPAEIEDGPN()
	{
		if (skyOcclusionTexture != null)
		{
			float num = Mathf.Max(0.01f, signedDistanceRangeMeters);
			float y = Mathf.Clamp(softEdgeWidthMeters, 0.01f, 2f * num);
			Shader.SetGlobalVector(SDF_PARAMS_ID, new Vector4(num, y, 0f, 0f));
			Shader.SetGlobalTexture(SKY_OCCLUSION_ID, skyOcclusionTexture);
			float x = 1f / Mathf.Max(0.001f, skyOcclusionWorldRange.x);
			float y2 = 1f / Mathf.Max(0.001f, skyOcclusionWorldRange.y);
			Shader.SetGlobalVector(SKY_OCCLUSION_ORIGIN_ID, new Vector4(skyOcclusionOrigin.x, skyOcclusionOrigin.y, 0f, 0f));
			Shader.SetGlobalVector(SKY_OCCLUSION_WORLD_PARAMS_ID, new Vector4(x, y2, 0f, 0f));
			Shader.SetGlobalVector(SKY_OCCLUSION_ENABLED_ID, new Vector4(1f, 1f, 1f, 1f));
		}
		else
		{
			EPHKKNJJCAB();
		}
	}

	public void EPHKKNJJCAB()
	{
		Shader.SetGlobalVector(SDF_PARAMS_ID, Vector4.zero);
		Shader.SetGlobalTexture(SKY_OCCLUSION_ID, null);
		Shader.SetGlobalVector(SKY_OCCLUSION_ENABLED_ID, Vector4.zero);
	}
}
