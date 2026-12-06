using UnityEngine;

public class WeatherSubSystem_Cloud : WeatherSubSystemBase
{
	private float m_LastCloudCoverage;

	private float m_LastCloudCoverageBias;

	private float m_LastCloudHeight;

	private float m_LastCloudBaseSoftness;

	private float m_LastCloudEdgeSoftness;

	private float m_LastCloudDetailStrength;

	private float m_LastCloudDensity;

	private float m_LastCloudAlpha;

	private float m_LastCloudSpeed;

	private float m_LastCloudTurbulence;

	private Color m_LastCloudBaseColor;

	private Color m_LastCloudLightColor;

	private Color m_LastRainyCloudBaseColor;

	private Color m_LastRainyCloudLightColor;

	private float m_LastRainyLerp;

	private float m_CurrentCloudCoverage;

	private float m_CurrentCloudCoverageBias;

	private float m_CurrentCloudHeight;

	private float m_CurrentCloudBaseSoftness;

	private float m_CurrentCloudEdgeSoftness;

	private float m_CurrentCloudDetailStrength;

	private float m_CurrentCloudDensity;

	private float m_CurrentCloudAlpha;

	private float m_CurrentCloudSpeed;

	private float m_CurrentCloudTurbulence;

	private Color m_CurrentCloudBaseColor;

	private Color m_CurrentCloudLightColor;

	private Color m_CurrentRainyCloudBaseColor;

	private Color m_CurrentRainyCloudLightColor;

	private float m_CurrentRainyLerp;

	private Color m_CurrentFinalBaseColor;

	private Color m_CurrentFinalLightColor;

	private float m_TargetCloudCoverage;

	private float m_TargetCloudCoverageBias;

	private float m_TargetCloudHeight;

	private float m_TargetCloudBaseSoftness;

	private float m_TargetCloudEdgeSoftness;

	private float m_TargetCloudDetailStrength;

	private float m_TargetCloudDensity;

	private float m_TargetCloudAlpha;

	private float m_TargetCloudSpeed;

	private float m_TargetCloudTurbulence;

	private Color m_TargetCloudBaseColor;

	private Color m_TargetCloudLightColor;

	private Color m_TargetRainyCloudBaseColor;

	private Color m_TargetRainyCloudLightColor;

	private float m_TargetRainyLerp;

	private float m_RevertCloudCoverage;

	private float m_RevertRainyLerp;

	private WeatherCloudType m_LimitCloudType = WeatherCloudType.Volumetric;

	private WeatherCloudQuality m_LimitQuality = WeatherCloudQuality.High;

	private WeatherCloudType m_CurrentCloudType;

	private WeatherCloudQuality m_CurrentCloudQuality;

	private WeatherComponent_Cloud m_CloudComponent;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.cloudSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.cloudSwitch);
		}
	}

	public void AttachComponent(WeatherComponent_Cloud cloudComponent)
	{
		m_CloudComponent = cloudComponent;
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			float a = m_ActiveWeatherAsset.cloudCoverageBias.Evaluate(startPoint);
			float b = m_NextWeatherAsset.cloudCoverageBias.Evaluate(0f);
			m_CurrentCloudCoverageBias = Mathf.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.cloudHeight.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.cloudHeight.Evaluate(0f);
			m_CurrentCloudHeight = Mathf.Lerp(a2, b2, interpolatePhase);
			float a3 = m_ActiveWeatherAsset.cloudBaseSoftness.Evaluate(startPoint);
			float b3 = m_NextWeatherAsset.cloudBaseSoftness.Evaluate(0f);
			m_CurrentCloudBaseSoftness = Mathf.Lerp(a3, b3, interpolatePhase);
			float a4 = m_ActiveWeatherAsset.cloudEdgeSoftness.Evaluate(startPoint);
			float b4 = m_NextWeatherAsset.cloudEdgeSoftness.Evaluate(0f);
			m_CurrentCloudEdgeSoftness = Mathf.Lerp(a4, b4, interpolatePhase);
			float a5 = m_ActiveWeatherAsset.cloudDetailStrength.Evaluate(startPoint);
			float b5 = m_NextWeatherAsset.cloudDetailStrength.Evaluate(0f);
			m_CurrentCloudDetailStrength = Mathf.Lerp(a5, b5, interpolatePhase);
			float a6 = m_ActiveWeatherAsset.cloudDensity.Evaluate(startPoint);
			float b6 = m_NextWeatherAsset.cloudDensity.Evaluate(0f);
			m_CurrentCloudDensity = Mathf.Lerp(a6, b6, interpolatePhase);
			float a7 = m_ActiveWeatherAsset.cloudAlpha.Evaluate(startPoint);
			float b7 = m_NextWeatherAsset.cloudAlpha.Evaluate(0f);
			m_CurrentCloudAlpha = Mathf.Lerp(a7, b7, interpolatePhase);
			float a8 = m_ActiveWeatherAsset.cloudSpeed.Evaluate(startPoint);
			float b8 = m_NextWeatherAsset.cloudSpeed.Evaluate(0f);
			m_CurrentCloudSpeed = Mathf.Lerp(a8, b8, interpolatePhase);
			float a9 = m_ActiveWeatherAsset.cloudTurbulence.Evaluate(startPoint);
			float b9 = m_NextWeatherAsset.cloudTurbulence.Evaluate(0f);
			m_CurrentCloudTurbulence = Mathf.Lerp(a9, b9, interpolatePhase);
			Color a10 = m_ActiveWeatherAsset.cloudColor.Evaluate(startPoint);
			Color b10 = m_NextWeatherAsset.cloudColor.Evaluate(0f);
			m_CurrentCloudBaseColor = Color.Lerp(a10, b10, interpolatePhase);
			Color a11 = m_ActiveWeatherAsset.cloudLightColor.Evaluate(startPoint);
			Color b11 = m_NextWeatherAsset.cloudLightColor.Evaluate(0f);
			m_CurrentCloudLightColor = Color.Lerp(a11, b11, interpolatePhase);
			Color a12 = m_ActiveWeatherAsset.rainyCloudColor.Evaluate(startPoint);
			Color b12 = m_NextWeatherAsset.rainyCloudColor.Evaluate(0f);
			m_CurrentRainyCloudBaseColor = Color.Lerp(a12, b12, interpolatePhase);
			Color a13 = m_ActiveWeatherAsset.rainyCloudLightColor.Evaluate(startPoint);
			Color b13 = m_NextWeatherAsset.rainyCloudLightColor.Evaluate(0f);
			m_CurrentRainyCloudLightColor = Color.Lerp(a13, b13, interpolatePhase);
			if (canUpdateControlProperty())
			{
				float a14 = m_ActiveWeatherAsset.cloudCoverage.Evaluate(startPoint);
				float b14 = m_NextWeatherAsset.cloudCoverage.Evaluate(0f);
				m_CurrentCloudCoverage = Mathf.Lerp(a14, b14, interpolatePhase);
				float a15 = m_ActiveWeatherAsset.rainyPercent.Evaluate(startPoint);
				float b15 = m_NextWeatherAsset.rainyPercent.Evaluate(0f);
				m_CurrentRainyLerp = Mathf.Lerp(a15, b15, interpolatePhase);
			}
		}
		else
		{
			m_CurrentCloudCoverageBias = m_ActiveWeatherAsset.cloudCoverageBias.Evaluate(dayPercent);
			m_CurrentCloudHeight = m_ActiveWeatherAsset.cloudHeight.Evaluate(dayPercent);
			m_CurrentCloudBaseSoftness = m_ActiveWeatherAsset.cloudBaseSoftness.Evaluate(dayPercent);
			m_CurrentCloudEdgeSoftness = m_ActiveWeatherAsset.cloudEdgeSoftness.Evaluate(dayPercent);
			m_CurrentCloudDetailStrength = m_ActiveWeatherAsset.cloudDetailStrength.Evaluate(dayPercent);
			m_CurrentCloudDensity = m_ActiveWeatherAsset.cloudDensity.Evaluate(dayPercent);
			m_CurrentCloudAlpha = m_ActiveWeatherAsset.cloudAlpha.Evaluate(dayPercent);
			m_CurrentCloudSpeed = m_ActiveWeatherAsset.cloudSpeed.Evaluate(dayPercent);
			m_CurrentCloudTurbulence = m_ActiveWeatherAsset.cloudTurbulence.Evaluate(dayPercent);
			m_CurrentCloudBaseColor = m_ActiveWeatherAsset.cloudColor.Evaluate(dayPercent);
			m_CurrentCloudLightColor = m_ActiveWeatherAsset.cloudLightColor.Evaluate(dayPercent);
			m_CurrentRainyCloudBaseColor = m_ActiveWeatherAsset.rainyCloudColor.Evaluate(dayPercent);
			m_CurrentRainyCloudLightColor = m_ActiveWeatherAsset.rainyCloudLightColor.Evaluate(dayPercent);
			if (canUpdateControlProperty())
			{
				m_CurrentCloudCoverage = m_ActiveWeatherAsset.cloudCoverage.Evaluate(dayPercent);
				m_CurrentRainyLerp = m_ActiveWeatherAsset.rainyPercent.Evaluate(dayPercent);
			}
		}
		m_CurrentCloudType = m_ActiveWeatherAsset.cloudType;
		m_CurrentCloudQuality = m_ActiveWeatherAsset.cloudQuality;
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentCloudCoverageBias = m_CurrentWeatherNode.cloudCoverageBias;
			m_CurrentCloudHeight = m_CurrentWeatherNode.cloudHeight;
			m_CurrentCloudBaseSoftness = m_CurrentWeatherNode.cloudBaseSoftness;
			m_CurrentCloudEdgeSoftness = m_CurrentWeatherNode.cloudEdgeSoftness;
			m_CurrentCloudDetailStrength = m_CurrentWeatherNode.cloudDetailStrength;
			m_CurrentCloudDensity = m_CurrentWeatherNode.cloudDensity;
			m_CurrentCloudAlpha = m_CurrentWeatherNode.cloudAlpha;
			m_CurrentCloudSpeed = m_CurrentWeatherNode.cloudSpeed;
			m_CurrentCloudTurbulence = m_CurrentWeatherNode.cloudTurbulence;
			m_CurrentCloudBaseColor = m_CurrentWeatherNode.cloudColor;
			m_CurrentCloudLightColor = m_CurrentWeatherNode.cloudLightColor;
			m_CurrentRainyCloudBaseColor = m_CurrentWeatherNode.rainyCloudColor;
			m_CurrentRainyCloudLightColor = m_CurrentWeatherNode.rainyCloudLightColor;
			if (canUpdateControlProperty())
			{
				m_CurrentCloudCoverage = m_CurrentWeatherNode.cloudCoverage;
				m_CurrentRainyLerp = m_CurrentWeatherNode.rainyPercent;
			}
		}
		else
		{
			m_CurrentCloudCoverageBias = Mathf.Lerp(m_PreviousWeatherNode.cloudCoverageBias, m_CurrentWeatherNode.cloudCoverageBias, percent);
			m_CurrentCloudHeight = Mathf.Lerp(m_PreviousWeatherNode.cloudHeight, m_CurrentWeatherNode.cloudHeight, percent);
			m_CurrentCloudBaseSoftness = Mathf.Lerp(m_PreviousWeatherNode.cloudBaseSoftness, m_CurrentWeatherNode.cloudBaseSoftness, percent);
			m_CurrentCloudEdgeSoftness = Mathf.Lerp(m_PreviousWeatherNode.cloudEdgeSoftness, m_CurrentWeatherNode.cloudEdgeSoftness, percent);
			m_CurrentCloudDetailStrength = Mathf.Lerp(m_PreviousWeatherNode.cloudDetailStrength, m_CurrentWeatherNode.cloudDetailStrength, percent);
			m_CurrentCloudDensity = Mathf.Lerp(m_PreviousWeatherNode.cloudDensity, m_CurrentWeatherNode.cloudDensity, percent);
			m_CurrentCloudAlpha = Mathf.Lerp(m_PreviousWeatherNode.cloudAlpha, m_CurrentWeatherNode.cloudAlpha, percent);
			m_CurrentCloudSpeed = Mathf.Lerp(m_PreviousWeatherNode.cloudSpeed, m_CurrentWeatherNode.cloudSpeed, percent);
			m_CurrentCloudTurbulence = Mathf.Lerp(m_PreviousWeatherNode.cloudTurbulence, m_CurrentWeatherNode.cloudTurbulence, percent);
			m_CurrentCloudBaseColor = Color.Lerp(m_PreviousWeatherNode.cloudColor, m_CurrentWeatherNode.cloudColor, percent);
			m_CurrentCloudLightColor = Color.Lerp(m_PreviousWeatherNode.cloudLightColor, m_CurrentWeatherNode.cloudLightColor, percent);
			m_CurrentRainyCloudBaseColor = Color.Lerp(m_PreviousWeatherNode.rainyCloudColor, m_CurrentWeatherNode.rainyCloudColor, percent);
			m_CurrentRainyCloudLightColor = Color.Lerp(m_PreviousWeatherNode.rainyCloudLightColor, m_CurrentWeatherNode.rainyCloudLightColor, percent);
			if (canUpdateControlProperty())
			{
				m_CurrentCloudCoverage = Mathf.Lerp(m_PreviousWeatherNode.cloudCoverage, m_CurrentWeatherNode.cloudCoverage, percent);
				m_CurrentRainyLerp = Mathf.Lerp(m_PreviousWeatherNode.rainyPercent, m_CurrentWeatherNode.rainyPercent, percent);
			}
		}
		m_CurrentCloudType = m_CurrentWeatherNode.cloudType;
		m_CurrentCloudQuality = m_CurrentWeatherNode.cloudQuality;
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastCloudCoverage = m_CurrentCloudCoverage;
		m_LastCloudCoverageBias = m_CurrentCloudCoverageBias;
		m_LastCloudHeight = m_CurrentCloudHeight;
		m_LastCloudBaseSoftness = m_CurrentCloudBaseSoftness;
		m_LastCloudEdgeSoftness = m_CurrentCloudEdgeSoftness;
		m_LastCloudDetailStrength = m_CurrentCloudDetailStrength;
		m_LastCloudDensity = m_CurrentCloudDensity;
		m_LastCloudAlpha = m_CurrentCloudAlpha;
		m_LastCloudSpeed = m_CurrentCloudSpeed;
		m_LastCloudTurbulence = m_CurrentCloudTurbulence;
		m_LastCloudBaseColor = m_CurrentCloudBaseColor;
		m_LastCloudLightColor = m_CurrentCloudLightColor;
		m_LastRainyCloudBaseColor = m_CurrentRainyCloudBaseColor;
		m_LastRainyCloudLightColor = m_CurrentRainyCloudLightColor;
		m_LastRainyLerp = m_CurrentRainyLerp;
	}

	protected override void executeOutOfControl()
	{
		if (m_Material != null)
		{
			setCloudQuality();
			setFinalCloudColor();
			m_Material.SetColor(WeatherShaderConfig.Cloud_BottomColorPropertyId, m_CurrentFinalBaseColor);
			m_Material.SetColor(WeatherShaderConfig.Cloud_TopColorPropertyId, m_CurrentFinalLightColor);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_CoverageBiasPropertyId, m_CurrentCloudCoverageBias);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_HeightPropertyId, m_CurrentCloudHeight);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_BaseSoftnessPropertyId, m_CurrentCloudBaseSoftness);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_EdgeSoftnessPropertyId, m_CurrentCloudEdgeSoftness);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_DetailStrengthPropertyId, m_CurrentCloudDetailStrength);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_DensityPropertyId, m_CurrentCloudDensity);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_SpeedPropertyId, m_CurrentCloudSpeed);
			m_Material.SetFloat(WeatherShaderConfig.Cloud_TurbulencePropertyId, m_CurrentCloudTurbulence);
			Light sunLight = m_WeatherMgr.GetSunLight();
			if (sunLight != null)
			{
				m_Material.SetColor(WeatherShaderConfig.Cloud_SunColorPropertyId, sunLight.color);
			}
			Light moonLight = m_WeatherMgr.GetMoonLight();
			if (moonLight != null)
			{
				m_Material.SetColor(WeatherShaderConfig.Cloud_MoonColorPropertyId, moonLight.color);
			}
		}
		Material weatherMaterial = m_WeatherMgr.GetWeatherMaterial(WeatherMaterialType.CloudCompute);
		if (weatherMaterial != null)
		{
			weatherMaterial.SetFloat(WeatherShaderConfig.Cloud_AlphaPropertyId, m_CurrentCloudAlpha);
		}
		if (m_CloudComponent != null)
		{
			m_CloudComponent.SetCloudSetting(m_CurrentCloudType, m_CurrentCloudQuality, WeatherCloudShadowType.Off);
		}
	}

	protected override void executeInControl()
	{
		base.executeInControl();
		if (m_Material != null)
		{
			m_Material.SetFloat(WeatherShaderConfig.Cloud_CoveragePropertyId, m_CurrentCloudCoverage);
		}
	}

	private void setFinalCloudColor()
	{
		if (m_ExecutingTransition && canUpdateControlProperty())
		{
			m_CurrentFinalBaseColor = Color.Lerp(m_CurrentCloudBaseColor, m_CurrentRainyCloudBaseColor, m_TargetRainyLerp);
			m_CurrentFinalLightColor = Color.Lerp(m_CurrentCloudLightColor, m_CurrentRainyCloudLightColor, m_TargetRainyLerp);
		}
		else
		{
			m_CurrentFinalBaseColor = Color.Lerp(m_CurrentCloudBaseColor, m_CurrentRainyCloudBaseColor, m_CurrentRainyLerp);
			m_CurrentFinalLightColor = Color.Lerp(m_CurrentCloudLightColor, m_CurrentRainyCloudLightColor, m_CurrentRainyLerp);
		}
	}

	public override void SetTotalTransitionFactor(float factor, float transitionInterval = 3f, bool resetData = false)
	{
		base.SetTotalTransitionFactor(factor, transitionInterval, resetData);
		WeatherMinMaxParam weatherClampConfig = m_WeatherMgr.GetWeatherClampConfig();
		if (weatherClampConfig != null)
		{
			float targetCoverage = weatherClampConfig.cloudCoverageClampCurve.Evaluate(factor);
			setTransitionTarget(targetCoverage, factor);
		}
	}

	private void setTransitionTarget(float targetCoverage, float targetRainLerp)
	{
		m_TargetCloudCoverage = targetCoverage;
		m_TargetCloudCoverageBias = m_CurrentCloudCoverageBias;
		m_TargetCloudHeight = m_CurrentCloudHeight;
		m_TargetCloudBaseSoftness = m_CurrentCloudBaseSoftness;
		m_TargetCloudEdgeSoftness = m_CurrentCloudEdgeSoftness;
		m_TargetCloudDetailStrength = m_CurrentCloudDetailStrength;
		m_TargetCloudDensity = m_CurrentCloudDensity;
		m_TargetCloudAlpha = m_CurrentCloudAlpha;
		m_TargetCloudSpeed = m_CurrentCloudSpeed;
		m_TargetCloudTurbulence = m_CurrentCloudTurbulence;
		m_TargetCloudBaseColor = m_CurrentCloudBaseColor;
		m_TargetCloudLightColor = m_CurrentCloudLightColor;
		m_TargetRainyCloudBaseColor = m_CurrentRainyCloudBaseColor;
		m_TargetRainyCloudLightColor = m_CurrentRainyCloudLightColor;
		m_TargetRainyLerp = targetRainLerp;
	}

	protected override void setRevertTargetParam()
	{
		base.setRevertTargetParam();
		m_TargetCloudCoverage = m_RevertCloudCoverage;
		m_TargetRainyLerp = m_RevertRainyLerp;
	}

	protected override void recordRevertData()
	{
		base.recordRevertData();
		m_RevertCloudCoverage = m_CurrentCloudCoverage;
		m_RevertRainyLerp = m_CurrentRainyLerp;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentCloudCoverage = Mathf.Lerp(m_LastCloudCoverage, m_TargetCloudCoverage, percent);
		m_CurrentCloudCoverageBias = Mathf.Lerp(m_LastCloudCoverageBias, m_TargetCloudCoverageBias, percent);
		m_CurrentCloudHeight = Mathf.Lerp(m_LastCloudHeight, m_TargetCloudHeight, percent);
		m_CurrentCloudBaseSoftness = Mathf.Lerp(m_LastCloudBaseSoftness, m_TargetCloudBaseSoftness, percent);
		m_CurrentCloudEdgeSoftness = Mathf.Lerp(m_LastCloudEdgeSoftness, m_TargetCloudEdgeSoftness, percent);
		m_CurrentCloudDetailStrength = Mathf.Lerp(m_LastCloudDetailStrength, m_TargetCloudDetailStrength, percent);
		m_CurrentCloudDensity = Mathf.Lerp(m_LastCloudDensity, m_TargetCloudDensity, percent);
		m_CurrentCloudAlpha = Mathf.Lerp(m_LastCloudAlpha, m_TargetCloudAlpha, percent);
		m_CurrentCloudSpeed = Mathf.Lerp(m_LastCloudSpeed, m_TargetCloudSpeed, percent);
		m_CurrentCloudTurbulence = Mathf.Lerp(m_LastCloudTurbulence, m_TargetCloudTurbulence, percent);
		m_CurrentCloudBaseColor = Color.Lerp(m_LastCloudBaseColor, m_TargetCloudBaseColor, percent);
		m_CurrentCloudLightColor = Color.Lerp(m_LastCloudLightColor, m_TargetCloudLightColor, percent);
		m_CurrentRainyCloudBaseColor = Color.Lerp(m_LastRainyCloudBaseColor, m_TargetRainyCloudBaseColor, percent);
		m_CurrentRainyCloudLightColor = Color.Lerp(m_LastRainyCloudLightColor, m_TargetRainyCloudLightColor, percent);
		m_CurrentRainyLerp = Mathf.Lerp(m_LastRainyLerp, m_TargetRainyLerp, percent);
	}

	public void SetLightningCloud(float intensity, Color targetColor)
	{
		float num = intensity * 0.5f;
		num = ((num <= 0.5f) ? 0f : num);
		Shader.SetGlobalFloat(WeatherShaderConfig.Cloud_LightningPropertyId, num);
		if (m_Material != null)
		{
			m_Material.SetColor(WeatherShaderConfig.Cloud_LightningColorPropertyId, targetColor);
		}
	}

	public void ResetLock()
	{
	}

	private void checkCloudLimit()
	{
		if (m_CurrentCloudType > m_LimitCloudType)
		{
			m_CurrentCloudType = m_LimitCloudType;
		}
		if (m_CurrentCloudQuality > m_LimitQuality)
		{
			m_CurrentCloudQuality = m_LimitQuality;
		}
	}

	private void setCloudQuality()
	{
		checkCloudLimit();
	}

	protected override void onTierChange()
	{
		if (m_CurrentTier == 1)
		{
			m_LimitCloudType = WeatherCloudType.Volumetric;
			m_LimitQuality = WeatherCloudQuality.Ultra;
		}
		else
		{
			m_LimitCloudType = WeatherCloudType.Volumetric;
			m_LimitQuality = WeatherCloudQuality.Ultra;
		}
	}
}
