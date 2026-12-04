using UnityEngine;

namespace IQIGame.Rendering;

public class LODSetting : ScriptableObject
{
	public int unityQuality;

	public int AddtionalLightCount = 4;

	public int VegetationAddtionalLightCount = 4;

	public GameRender.ShadowType shadow;

	public bool useHDR = true;

	public GameRender.AntiAliasing antiAliasingMode;

	[Min(0f)]
	public float AdaptiveShadowMaxDetectDistance = 12f;

	[Min(0f)]
	public float AdaptiveShadowMinDetectDistance = 1.5f;

	[Min(0f)]
	public float AdaptiveShadowMaxDistance = 10f;

	[Min(0f)]
	public float AdaptiveShadowMinDistance = 2.5f;

	public int VegetationFieldLength = 60;

	public int VegetationFieldTolerance = 40;

	public bool VegetationEnable = true;

	public bool CelLightEnable = true;

	public bool VolumeEnable = true;

	public bool WeatherEnable = true;

	public bool PrepassEnable = true;

	public bool SortingPassEnable = true;

	public bool ToneShapeEnable = true;

	public bool ProceduralSkyBox = true;

	private void OnValidate()
	{
		if (AdaptiveShadowMaxDetectDistance < AdaptiveShadowMinDetectDistance)
		{
			AdaptiveShadowMaxDetectDistance = AdaptiveShadowMinDetectDistance;
		}
		if (AdaptiveShadowMaxDistance < AdaptiveShadowMinDistance)
		{
			AdaptiveShadowMaxDistance = AdaptiveShadowMinDistance;
		}
	}
}
