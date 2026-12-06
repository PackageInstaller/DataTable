using UnityEngine;

public class WeatherSubSystem_Horizon : WeatherSubSystemBase
{
	private Color m_LastDayHorizonColor;

	private Color m_LastNightHorizonColor;

	private float m_LastHorizonOffsetY;

	private float m_LastHorizonIntensity;

	private Color m_CurrentDayHorizonColor;

	private Color m_CurrentNightHorizonColor;

	private float m_CurrentHorizonOffsetY;

	private float m_CurrentHorizonIntensity;

	private Color m_TargetDayHorizonColor;

	private Color m_TargetNightHorizonColor;

	private float m_TargetHorizonOffsetY;

	private float m_TargetHorizonIntensity;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.horizonSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.horizonSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			float a = m_ActiveWeatherAsset.horizonOffsetYCurve.Evaluate(startPoint);
			float b = m_NextWeatherAsset.horizonOffsetYCurve.Evaluate(0f);
			m_CurrentHorizonOffsetY = Mathf.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.horizonIntensityCurve.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.horizonIntensityCurve.Evaluate(0f);
			m_CurrentHorizonIntensity = Mathf.Lerp(a2, b2, interpolatePhase);
			Color a3 = m_ActiveWeatherAsset.dayHorizonColor.Evaluate(startPoint);
			Color b3 = m_NextWeatherAsset.dayHorizonColor.Evaluate(0f);
			m_CurrentDayHorizonColor = Color.Lerp(a3, b3, interpolatePhase);
			Color a4 = m_ActiveWeatherAsset.nightHorizonColor.Evaluate(startPoint);
			Color b4 = m_NextWeatherAsset.nightHorizonColor.Evaluate(0f);
			m_CurrentNightHorizonColor = Color.Lerp(a4, b4, interpolatePhase);
		}
		else
		{
			m_CurrentHorizonOffsetY = m_ActiveWeatherAsset.horizonOffsetYCurve.Evaluate(dayPercent);
			m_CurrentHorizonIntensity = m_ActiveWeatherAsset.horizonIntensityCurve.Evaluate(dayPercent);
			m_CurrentDayHorizonColor = m_ActiveWeatherAsset.dayHorizonColor.Evaluate(dayPercent);
			m_CurrentNightHorizonColor = m_ActiveWeatherAsset.nightHorizonColor.Evaluate(dayPercent);
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentDayHorizonColor = m_CurrentWeatherNode.dayHorizonColor;
			m_CurrentNightHorizonColor = m_CurrentWeatherNode.nightHorizonColor;
			m_CurrentHorizonOffsetY = m_CurrentWeatherNode.horizonOffsetY;
			m_CurrentHorizonIntensity = m_CurrentWeatherNode.horizonIntensity;
		}
		else
		{
			m_CurrentDayHorizonColor = Color.Lerp(m_PreviousWeatherNode.dayHorizonColor, m_CurrentWeatherNode.dayHorizonColor, percent);
			m_CurrentNightHorizonColor = Color.Lerp(m_PreviousWeatherNode.nightHorizonColor, m_CurrentWeatherNode.nightHorizonColor, percent);
			m_CurrentHorizonOffsetY = Mathf.Lerp(m_PreviousWeatherNode.horizonOffsetY, m_CurrentWeatherNode.horizonOffsetY, percent);
			m_CurrentHorizonIntensity = Mathf.Lerp(m_PreviousWeatherNode.horizonIntensity, m_CurrentWeatherNode.horizonIntensity, percent);
		}
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastDayHorizonColor = m_CurrentDayHorizonColor;
		m_LastNightHorizonColor = m_CurrentNightHorizonColor;
		m_LastHorizonOffsetY = m_CurrentHorizonOffsetY;
		m_LastHorizonIntensity = m_CurrentHorizonIntensity;
	}

	protected override void executeOutOfControl()
	{
		if (m_Material != null)
		{
			m_Material.SetColor(WeatherShaderConfig.Skybox_HorizonColorDayPropertyId, m_CurrentDayHorizonColor);
			m_Material.SetColor(WeatherShaderConfig.Skybox_HorizonColorNightPropertyId, m_CurrentNightHorizonColor);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_OffsetHorizonPropertyId, m_CurrentHorizonOffsetY);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_HorizonIntensityPropertyId, m_CurrentHorizonIntensity);
		}
	}

	private void setTransitionTarget(Color dayColor, Color nightColor, float offsetY, float horizonIntensity)
	{
		m_TargetDayHorizonColor = dayColor;
		m_TargetNightHorizonColor = nightColor;
		m_TargetHorizonOffsetY = offsetY;
		m_TargetHorizonIntensity = horizonIntensity;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentDayHorizonColor = Color.Lerp(m_LastDayHorizonColor, m_TargetDayHorizonColor, percent);
		m_CurrentNightHorizonColor = Color.Lerp(m_LastNightHorizonColor, m_TargetNightHorizonColor, percent);
		m_CurrentHorizonOffsetY = Mathf.Lerp(m_LastHorizonOffsetY, m_TargetHorizonOffsetY, percent);
		m_CurrentHorizonIntensity = Mathf.Lerp(m_LastHorizonIntensity, m_TargetHorizonIntensity, percent);
	}
}
