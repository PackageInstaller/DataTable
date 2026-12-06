using UnityEngine;

public class WeatherSubSystem_SunShaft : WeatherSubSystemBase
{
	private float m_CurrentShaftIntensity;

	private Color m_CurrentLightColor;

	private Color m_CurrentLightThreshold;

	private float m_CurrentShaftIteration;

	private float m_CurrentShaftRadius;

	private bool m_CurrentUseRealLight = true;

	private SunShaftsResolution m_CurrentSunShaftResolution;

	private ShaftsScreenBlendMode m_CurrentSunShaftBlendMode;

	private Transform m_SunTransform;

	private Transform m_MoonTransform;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.noiseSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.noiseSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		m_CurrentShaftIntensity = m_ActiveWeatherAsset.sunShaftIntensity.Evaluate(dayPercent);
		m_CurrentLightColor = m_ActiveWeatherAsset.sunShaftColor.Evaluate(dayPercent);
		m_CurrentLightThreshold = m_ActiveWeatherAsset.sunShaftThreshold.Evaluate(dayPercent);
		m_CurrentShaftIteration = m_ActiveWeatherAsset.sunShaftIteration.Evaluate(dayPercent);
		m_CurrentShaftRadius = m_ActiveWeatherAsset.sunShaftBlurRadius.Evaluate(dayPercent);
		m_CurrentUseRealLight = m_ActiveWeatherAsset.useRealLight;
		m_CurrentSunShaftResolution = m_ActiveWeatherAsset.sunShaftsResolution;
		m_CurrentSunShaftBlendMode = m_ActiveWeatherAsset.sunShaftBlendMode;
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentShaftIntensity = m_CurrentWeatherNode.sunShaftIntensity;
			m_CurrentLightColor = m_CurrentWeatherNode.sunShaftColor;
			m_CurrentLightThreshold = m_CurrentWeatherNode.sunShaftThreshold;
			m_CurrentShaftIteration = m_CurrentWeatherNode.sunShaftIteration;
			m_CurrentShaftRadius = m_CurrentWeatherNode.sunShaftBlurRadius;
		}
		else
		{
			m_CurrentShaftIntensity = Mathf.Lerp(m_PreviousWeatherNode.sunShaftIntensity, m_CurrentWeatherNode.sunShaftIntensity, percent);
			m_CurrentLightColor = Color.Lerp(m_PreviousWeatherNode.sunShaftColor, m_CurrentWeatherNode.sunShaftColor, percent);
			m_CurrentLightThreshold = Color.Lerp(m_PreviousWeatherNode.sunShaftThreshold, m_CurrentWeatherNode.sunShaftThreshold, percent);
			m_CurrentShaftIteration = Mathf.Lerp(m_PreviousWeatherNode.sunShaftIteration, m_CurrentWeatherNode.sunShaftIteration, percent);
			m_CurrentShaftRadius = Mathf.Lerp(m_PreviousWeatherNode.sunShaftBlurRadius, m_CurrentWeatherNode.sunShaftBlurRadius, percent);
		}
		m_CurrentUseRealLight = m_CurrentWeatherNode.useRealLight;
		m_CurrentSunShaftResolution = m_CurrentWeatherNode.sunShaftsResolution;
		m_CurrentSunShaftBlendMode = m_CurrentWeatherNode.sunShaftBlendMode;
	}

	private Vector3 getActiveLightPos()
	{
		Vector3 result = Vector3.zero;
		if (m_WeatherMgr.InDayPhase())
		{
			if (m_SunTransform == null)
			{
				Light sunLight = m_WeatherMgr.GetSunLight();
				if (sunLight != null)
				{
					m_SunTransform = sunLight.transform.Find("SunTransform");
				}
			}
			if (m_SunTransform != null)
			{
				result = m_SunTransform.position;
			}
		}
		else
		{
			if (m_MoonTransform == null)
			{
				Light moonLight = m_WeatherMgr.GetMoonLight();
				if (moonLight != null && moonLight.transform.childCount > 0)
				{
					m_MoonTransform = moonLight.transform.GetChild(0);
				}
			}
			if (m_MoonTransform != null)
			{
				result = m_MoonTransform.position;
			}
		}
		return result;
	}

	protected override void executeOutOfControl()
	{
		Color lightColor = m_CurrentLightColor;
		if (m_CurrentUseRealLight)
		{
			Light activeLight = m_WeatherMgr.GetActiveLight();
			if (activeLight != null)
			{
				lightColor = activeLight.color;
			}
		}
		RendererFeature_SunShaft.RenderPass_SunShaft.SetSunShaft(getActiveLightPos(), m_CurrentShaftIntensity, lightColor, m_CurrentLightThreshold, Mathf.RoundToInt(m_CurrentShaftIteration), m_CurrentShaftRadius, m_CurrentSunShaftResolution, m_CurrentSunShaftBlendMode);
	}
}
