using UnityEngine;

public class WeatherSubSystem_SkyColor : WeatherSubSystemBase
{
	private Color m_LastSkyTint;

	private Color m_LastGroundColor;

	private Color m_LastNightSkyTint;

	private float m_LastAtmosphereThickness;

	private float m_LastExposure;

	private float m_LastHDRIMix;

	private float m_LastHDRIIntensity;

	private Color m_CurrentSkyTint;

	private Color m_CurrentGroundColor;

	private Color m_CurrentNightSkyTint;

	private float m_CurrentAtmosphereThickness;

	private float m_CurrentExposure;

	private bool m_CurrentHDRIMixOpen;

	private float m_CurrentHDRIMix;

	private float m_CurrentHDRIIntensity;

	private float m_CurrentTwoHDRIBlend;

	private Cubemap m_CurrentHDRIMap;

	private Cubemap m_CurrentSecondHDRIMap;

	private Texture m_FirstDistortMap;

	private float m_FirstDistortScale;

	private float m_FirstMapScale;

	private float m_FirstDistortSpeed;

	private Texture m_SecondDistortMap;

	private float m_SecondDistortScale;

	private float m_SecondMapScale;

	private float m_SecondDistortSpeed;

	private float m_DistortMix;

	private Color m_TargetSkyTint;

	private Color m_TargetGroundColor;

	private Color m_TargetNightSkyTint;

	private float m_TargetAtmosphereThickness;

	private float m_TargetExposure;

	private float m_TargetHDRIMix;

	private float m_TargetHDRIIntensity;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.skyLutSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.skyLutSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			Color a = m_ActiveWeatherAsset.daySkyTint.Evaluate(startPoint);
			Color b = m_NextWeatherAsset.daySkyTint.Evaluate(0f);
			m_CurrentSkyTint = Color.Lerp(a, b, interpolatePhase);
			Color a2 = m_ActiveWeatherAsset.nightSkyTint.Evaluate(startPoint);
			Color b2 = m_NextWeatherAsset.nightSkyTint.Evaluate(0f);
			m_CurrentNightSkyTint = Color.Lerp(a2, b2, interpolatePhase);
			Color a3 = m_ActiveWeatherAsset.groundColor.Evaluate(startPoint);
			Color b3 = m_NextWeatherAsset.groundColor.Evaluate(0f);
			m_CurrentGroundColor = Color.Lerp(a3, b3, interpolatePhase);
			float a4 = m_ActiveWeatherAsset.atmosphereThickness.Evaluate(startPoint);
			float b4 = m_NextWeatherAsset.atmosphereThickness.Evaluate(0f);
			m_CurrentAtmosphereThickness = Mathf.Lerp(a4, b4, interpolatePhase);
			float a5 = m_ActiveWeatherAsset.exposureIntensity.Evaluate(startPoint);
			float b5 = m_NextWeatherAsset.exposureIntensity.Evaluate(0f);
			m_CurrentExposure = Mathf.Lerp(a5, b5, interpolatePhase);
			float a6 = m_ActiveWeatherAsset.HDRIMix.Evaluate(startPoint);
			float b6 = m_NextWeatherAsset.HDRIMix.Evaluate(0f);
			m_CurrentHDRIMix = Mathf.Lerp(a6, b6, interpolatePhase);
			float a7 = m_ActiveWeatherAsset.HDRIIntensity.Evaluate(startPoint);
			float b7 = m_NextWeatherAsset.HDRIIntensity.Evaluate(0f);
			m_CurrentHDRIIntensity = Mathf.Lerp(a7, b7, interpolatePhase);
		}
		else
		{
			m_CurrentSkyTint = m_ActiveWeatherAsset.daySkyTint.Evaluate(dayPercent);
			m_CurrentNightSkyTint = m_ActiveWeatherAsset.nightSkyTint.Evaluate(dayPercent);
			m_CurrentGroundColor = m_ActiveWeatherAsset.groundColor.Evaluate(dayPercent);
			m_CurrentAtmosphereThickness = m_ActiveWeatherAsset.atmosphereThickness.Evaluate(dayPercent);
			m_CurrentExposure = m_ActiveWeatherAsset.exposureIntensity.Evaluate(dayPercent);
			m_CurrentHDRIMix = m_ActiveWeatherAsset.HDRIMix.Evaluate(dayPercent);
			m_CurrentHDRIIntensity = m_ActiveWeatherAsset.HDRIIntensity.Evaluate(dayPercent);
		}
		m_CurrentHDRIMixOpen = m_ActiveWeatherAsset.HDRIMixOpen;
		m_CurrentTwoHDRIBlend = m_ActiveWeatherAsset.TwoHDRIBlend.Evaluate(dayPercent);
		m_CurrentHDRIMap = m_ActiveWeatherAsset.HDRIMap;
		m_CurrentSecondHDRIMap = m_NextWeatherAsset.HDRIMap;
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentSkyTint = m_CurrentWeatherNode.daySkyTint;
			m_CurrentNightSkyTint = m_CurrentWeatherNode.nightSkyTint;
			m_CurrentGroundColor = m_CurrentWeatherNode.groundColor;
			m_CurrentAtmosphereThickness = m_CurrentWeatherNode.atmosphereThickness;
			m_CurrentExposure = m_CurrentWeatherNode.exposureIntensity;
			m_CurrentHDRIMix = m_CurrentWeatherNode.HDRIMix;
			m_CurrentHDRIIntensity = m_CurrentWeatherNode.HDRIIntensity;
			m_CurrentTwoHDRIBlend = 0f;
			m_CurrentHDRIMap = m_CurrentWeatherNode.HDRIMap;
		}
		else
		{
			m_CurrentSkyTint = Color.Lerp(m_PreviousWeatherNode.daySkyTint, m_CurrentWeatherNode.daySkyTint, percent);
			m_CurrentNightSkyTint = Color.Lerp(m_PreviousWeatherNode.nightSkyTint, m_CurrentWeatherNode.nightSkyTint, percent);
			m_CurrentGroundColor = Color.Lerp(m_PreviousWeatherNode.groundColor, m_CurrentWeatherNode.groundColor, percent);
			m_CurrentAtmosphereThickness = Mathf.Lerp(m_PreviousWeatherNode.atmosphereThickness, m_CurrentWeatherNode.atmosphereThickness, percent);
			m_CurrentExposure = Mathf.Lerp(m_PreviousWeatherNode.exposureIntensity, m_CurrentWeatherNode.exposureIntensity, percent);
			m_CurrentHDRIMix = Mathf.Lerp(m_PreviousWeatherNode.HDRIMix, m_CurrentWeatherNode.HDRIMix, percent);
			m_CurrentHDRIIntensity = Mathf.Lerp(m_PreviousWeatherNode.HDRIIntensity, m_CurrentWeatherNode.HDRIIntensity, percent);
			m_CurrentTwoHDRIBlend = percent;
			m_CurrentHDRIMap = m_PreviousWeatherNode.HDRIMap;
			m_CurrentSecondHDRIMap = m_CurrentWeatherNode.HDRIMap;
		}
		m_CurrentHDRIMixOpen = m_CurrentWeatherNode.HDRIMixOpen;
		m_FirstDistortMap = m_CurrentWeatherNode.firstSkyDistortMap;
		m_FirstDistortScale = m_CurrentWeatherNode.firstSkyDistortScale;
		m_FirstMapScale = m_CurrentWeatherNode.firstSkyMapScale;
		m_FirstDistortSpeed = m_CurrentWeatherNode.firstSkyDistortSpeed;
		m_SecondDistortMap = m_CurrentWeatherNode.secondSkyDistortMap;
		m_SecondDistortScale = m_CurrentWeatherNode.secondSkyDistortScale;
		m_SecondMapScale = m_CurrentWeatherNode.secondSkyMapScale;
		m_SecondDistortSpeed = m_CurrentWeatherNode.secondSkyDistortSpeed;
		m_DistortMix = m_CurrentWeatherNode.skyDistortMix;
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastSkyTint = m_CurrentSkyTint;
		m_LastNightSkyTint = m_CurrentNightSkyTint;
		m_LastGroundColor = m_CurrentGroundColor;
		m_LastAtmosphereThickness = m_CurrentAtmosphereThickness;
		m_LastExposure = m_CurrentExposure;
		m_LastHDRIMix = m_CurrentHDRIMix;
		m_LastHDRIIntensity = m_CurrentHDRIIntensity;
	}

	protected override void executeOutOfControl()
	{
		if (m_Material != null)
		{
			m_Material.SetColor(WeatherShaderConfig.Skybox_DayTintPropertyId, m_CurrentSkyTint);
			m_Material.SetColor(WeatherShaderConfig.Skybox_NightTintPropertyId, m_CurrentNightSkyTint);
			m_Material.SetColor(WeatherShaderConfig.Skybox_GroundColorPropertyId, m_CurrentGroundColor);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_AtmosphereThicknessPropertyId, m_CurrentAtmosphereThickness);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_ExposurePropertyId, m_CurrentExposure);
			if (m_CurrentHDRIMixOpen && m_CurrentHDRIMix > 0.001f)
			{
				m_Material.EnableKeyword("_HDRIBLEND_ON");
				m_Material.SetFloat(WeatherShaderConfig.Skybox_HDRIMixPropertyId, m_CurrentHDRIMix);
				m_Material.SetFloat(WeatherShaderConfig.Skybox_HDRIIntensityPropertyId, m_CurrentHDRIIntensity);
				m_Material.SetTexture(WeatherShaderConfig.Skybox_HDRITexturePropertyId, m_CurrentHDRIMap);
			}
			else
			{
				m_Material.DisableKeyword("_HDRIBLEND_ON");
				m_Material.SetFloat(WeatherShaderConfig.Skybox_HDRIMixPropertyId, 0f);
			}
			if (m_CurrentTwoHDRIBlend > 0.001f)
			{
				m_Material.EnableKeyword("_TWOHDRIBLEND_ON");
				m_Material.SetFloat(WeatherShaderConfig.Skybox_SecondHDRIBlendPropertyId, m_CurrentTwoHDRIBlend);
				m_Material.SetTexture(WeatherShaderConfig.Skybox_SecondHDRITexturePropertyId, m_CurrentSecondHDRIMap);
			}
			else
			{
				m_Material.DisableKeyword("_TWOHDRIBLEND_ON");
				m_Material.SetFloat(WeatherShaderConfig.Skybox_SecondHDRIBlendPropertyId, 0f);
			}
			m_Material.SetTexture(WeatherShaderConfig.Skybox_FirstDistortMapPropertyId, m_FirstDistortMap);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_FirstDistortScalePropertyId, m_FirstDistortScale);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_FirstMapScalePropertyId, m_FirstMapScale);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_FirstDistortSpeedPropertyId, m_FirstDistortSpeed);
			m_Material.SetTexture(WeatherShaderConfig.Skybox_SecondDistortMapPropertyId, m_SecondDistortMap);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_SecondDistortScalePropertyId, m_SecondDistortScale);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_SecondMapScalePropertyId, m_SecondMapScale);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_SecondDistortSpeedPropertyId, m_SecondDistortSpeed);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_DistortMixPropertyId, m_DistortMix);
		}
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentSkyTint = Color.Lerp(m_LastSkyTint, m_TargetSkyTint, percent);
		m_CurrentNightSkyTint = Color.Lerp(m_LastNightSkyTint, m_TargetNightSkyTint, percent);
		m_CurrentGroundColor = Color.Lerp(m_LastGroundColor, m_TargetGroundColor, percent);
		m_CurrentAtmosphereThickness = Mathf.Lerp(m_LastAtmosphereThickness, m_TargetAtmosphereThickness, percent);
		m_CurrentExposure = Mathf.Lerp(m_LastExposure, m_TargetExposure, percent);
		m_CurrentHDRIMix = Mathf.Lerp(m_LastHDRIMix, m_TargetHDRIMix, percent);
		m_CurrentHDRIIntensity = Mathf.Lerp(m_LastHDRIIntensity, m_TargetHDRIIntensity, percent);
	}
}
