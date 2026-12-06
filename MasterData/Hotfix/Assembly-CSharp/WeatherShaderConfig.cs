using UnityEngine;

public class WeatherShaderConfig
{
	public static readonly int ScreenRain_AmountPropertyId = Shader.PropertyToID("_TotalRainRatio");

	public static readonly int ScreenRain_ScalePropertyId = Shader.PropertyToID("_RainScale");

	public static readonly int ScreenRain_SpeedPropertyId = Shader.PropertyToID("_DropSpeed");

	public static readonly int ScreenRain_TurbulencePropertyId = Shader.PropertyToID("_DropTurbulence");

	public static readonly int Rain_WaterHeightPropertyId = Shader.PropertyToID("_WaterHeight");

	public static readonly int Rain_TotalSmoothnessPropertyId = Shader.PropertyToID("_SmoothnessInCode");

	public static readonly int Rain_ControlFactorPropertyId = Shader.PropertyToID("_ControlFactorByCode");

	public static readonly int Rain_RoughnessWaterPropertyId = Shader.PropertyToID("_RoughnessWaterInCode");

	public static readonly int Rain_RoughnessWaterPowerPropertyId = Shader.PropertyToID("_RoughnessWaterPowerInCode");

	public static readonly int Rain_NormalScalePropertyId = Shader.PropertyToID("_WaterNormalScaleInCode");

	public static readonly int Rain_RippleTilingPropertyId = Shader.PropertyToID("_RippleTilingInCode");

	public static readonly int Rain_WaterColorSensitivityPropertyId = Shader.PropertyToID("_WaterColorSensitivity");

	public static readonly int Rain_TerrainFeaterPropertyId = Shader.PropertyToID("_TerrainFeater");

	public static readonly int Rain_TerrainWaterColorPropertyId = Shader.PropertyToID("_TerrainWaterColor");

	public static readonly int Skybox_SunColorPropertyId = Shader.PropertyToID("_SunColor");

	public static readonly int Skybox_SunRadiusPropertyId = Shader.PropertyToID("_SunSize");

	public static readonly int Skybox_HaloPropertyId = Shader.PropertyToID("_SunBrightness");

	public static readonly int Skybox_MoonTexturePropertyId = Shader.PropertyToID("_MoonTex");

	public static readonly int Skybox_MoonColorPropertyId = Shader.PropertyToID("_MoonColor");

	public static readonly int Skybox_MoonBrightnessPropertyId = Shader.PropertyToID("_MoonBrightness");

	public static readonly int Skybox_GradientDayPropertyId = Shader.PropertyToID("_gradientDay");

	public static readonly int Skybox_SkyHdrPropertyId = Shader.PropertyToID("_SkyHdr");

	public static readonly int Skybox_HorizonColorDayPropertyId = Shader.PropertyToID("_HorizonColorDay");

	public static readonly int Skybox_HorizonColorNightPropertyId = Shader.PropertyToID("_HorizonColorNight");

	public static readonly int Skybox_StarsCutoffPropertyId = Shader.PropertyToID("_StarsCutoff");

	public static readonly int Skybox_StarsSpeedPropertyId = Shader.PropertyToID("_StarsSpeed");

	public static readonly int Skybox_OffsetHorizonPropertyId = Shader.PropertyToID("_OffsetHorizon");

	public static readonly int Skybox_HorizonIntensityPropertyId = Shader.PropertyToID("_HorizonIntensity");

	public static readonly int Skybox_DayTintPropertyId = Shader.PropertyToID("_SkyTint");

	public static readonly int Skybox_NightTintPropertyId = Shader.PropertyToID("_NightSkyTint");

	public static readonly int Skybox_GroundColorPropertyId = Shader.PropertyToID("_GroundColor");

	public static readonly int Skybox_AtmosphereThicknessPropertyId = Shader.PropertyToID("_AtmosphereThickness");

	public static readonly int Skybox_ExposurePropertyId = Shader.PropertyToID("_Exposure");

	public static readonly int Skybox_HDRIMixPropertyId = Shader.PropertyToID("_HDRIMix");

	public static readonly int Skybox_HDRIIntensityPropertyId = Shader.PropertyToID("_HDRIIntensity");

	public static readonly int Skybox_HDRITexturePropertyId = Shader.PropertyToID("_HDRITex");

	public static readonly int Skybox_SecondHDRIBlendPropertyId = Shader.PropertyToID("_SecondHDRIBlend");

	public static readonly int Skybox_SecondHDRITexturePropertyId = Shader.PropertyToID("_HDRITexSecond");

	public static readonly int Skybox_FirstDistortMapPropertyId = Shader.PropertyToID("_DistortTex");

	public static readonly int Skybox_FirstDistortScalePropertyId = Shader.PropertyToID("_DistortScale");

	public static readonly int Skybox_FirstMapScalePropertyId = Shader.PropertyToID("_Scale");

	public static readonly int Skybox_FirstDistortSpeedPropertyId = Shader.PropertyToID("_Speed");

	public static readonly int Skybox_SecondDistortMapPropertyId = Shader.PropertyToID("_DistortTex02");

	public static readonly int Skybox_SecondDistortScalePropertyId = Shader.PropertyToID("_DistortScale02");

	public static readonly int Skybox_SecondMapScalePropertyId = Shader.PropertyToID("_Scale02");

	public static readonly int Skybox_SecondDistortSpeedPropertyId = Shader.PropertyToID("_Speed02");

	public static readonly int Skybox_DistortMixPropertyId = Shader.PropertyToID("_Mix");

	public static readonly int Skybox_BaseNoiseScalePropertyId = Shader.PropertyToID("_BaseNoiseScale");

	public static readonly int Skybox_SecNoiseScalePropertyId = Shader.PropertyToID("_SecNoiseScale");

	public static readonly int Skybox_DistortScalePropertyId = Shader.PropertyToID("_DistortScale");

	public static readonly int Cloud_CoveragePropertyId = Shader.PropertyToID("_uCloudsCoverage");

	public static readonly int Cloud_CoverageBiasPropertyId = Shader.PropertyToID("_uCloudsCoverageBias");

	public static readonly int Cloud_HeightPropertyId = Shader.PropertyToID("_uCloudsBottom");

	public static readonly int Cloud_BaseSoftnessPropertyId = Shader.PropertyToID("_uCloudsBottomSoftness");

	public static readonly int Cloud_EdgeSoftnessPropertyId = Shader.PropertyToID("_uCloudsBaseEdgeSoftness");

	public static readonly int Cloud_DetailStrengthPropertyId = Shader.PropertyToID("_uCloudsDetailStrength");

	public static readonly int Cloud_DensityPropertyId = Shader.PropertyToID("_uCloudsDensity");

	public static readonly int Cloud_SpeedPropertyId = Shader.PropertyToID("_uCloudsMovementSpeed");

	public static readonly int Cloud_TurbulencePropertyId = Shader.PropertyToID("_uCloudsTurbulenceSpeed");

	public static readonly int Cloud_ColorPropertyId = Shader.PropertyToID("_uCloudsColor");

	public static readonly int Cloud_TopColorPropertyId = Shader.PropertyToID("_uCloudsAmbientColorTop");

	public static readonly int Cloud_BottomColorPropertyId = Shader.PropertyToID("_uCloudsAmbientColorBottom");

	public static readonly int Cloud_LightningPropertyId = Shader.PropertyToID("_uLightning");

	public static readonly int Cloud_LightningColorPropertyId = Shader.PropertyToID("_uLightningColor");

	public static readonly int Cloud_LightningTimerPropertyId = Shader.PropertyToID("_uLightningTimer");

	public static readonly int Cloud_BaseNoisePropertyId = Shader.PropertyToID("_uBaseNoise");

	public static readonly int Cloud_DetailNoisePropertyId = Shader.PropertyToID("_uDetailNoise");

	public static readonly int Cloud_CurlNoisePropertyId = Shader.PropertyToID("_uCurlNoise");

	public static readonly int Cloud_BaseCloudOffsetPropertyId = Shader.PropertyToID("_uBaseCloudOffset");

	public static readonly int Cloud_DetailCloudOffsetPropertyId = Shader.PropertyToID("_uDetailCloudOffset");

	public static readonly int Cloud_SizePropertyId = Shader.PropertyToID("_uSize");

	public static readonly int Cloud_CountPropertyId = Shader.PropertyToID("_uCount");

	public static readonly int Cloud_JitterPropertyId = Shader.PropertyToID("_uJitter");

	public static readonly int Cloud_RaymarchOffsetPropertyId = Shader.PropertyToID("_uRaymarchOffset");

	public static readonly int Cloud_SunColorPropertyId = Shader.PropertyToID("_uSunColor");

	public static readonly int Cloud_MoonColorPropertyId = Shader.PropertyToID("_uMoonColor");

	public static readonly int Cloud_SunDirPropertyId = Shader.PropertyToID("_uSunDir");

	public static readonly int Cloud_MoonDirPropertyId = Shader.PropertyToID("_uMoonDir");

	public static readonly int Cloud_WorldSpaceCameraPosPropertyId = Shader.PropertyToID("_uWorldSpaceCameraPos");

	public static readonly int Cloud_MainTexPropertyId = Shader.PropertyToID("_MainTex");

	public static readonly int Cloud_LowresTexPropertyId = Shader.PropertyToID("_uLowresCloudTex");

	public static readonly int Cloud_PreviousTexPropertyId = Shader.PropertyToID("_uPreviousCloudTex");

	public static readonly int Cloud_AlphaPropertyId = Shader.PropertyToID("_CloudAlpha");

	public static readonly int DayNight_GIFactorPropertyId = Shader.PropertyToID("_GIFadeByCode");

	public static readonly int DayNight_GIColorControlPropertyId = Shader.PropertyToID("_GIColorControl");

	public static readonly int DayNight_GIColorPropertyId = Shader.PropertyToID("_GIColorByCode");

	public static readonly int DayNight_EmissionFadePropertyId = Shader.PropertyToID("_GlobalEmissionFade");
}
