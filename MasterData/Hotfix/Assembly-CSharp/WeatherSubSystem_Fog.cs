using UnityEngine;

public class WeatherSubSystem_Fog : WeatherSubSystemBase
{
	private float m_LastFogIntensity;

	private float m_LastFogHeight;

	private float m_LastFogFalloff;

	private float m_LastFogIntensity2;

	private float m_LastFogHeight2;

	private float m_LastFogFalloff2;

	private float m_LastFogOpacity;

	private float m_LastFogStartDistance;

	private float m_LastFogEndDistance;

	private Color m_LastFogColor;

	private FogMode m_CurrentFogMode = FogMode.Linear;

	private float m_CurrentFogIntensity;

	private float m_CurrentFogHeight;

	private float m_CurrentFogFalloff;

	private float m_CurrentFogIntensity2;

	private float m_CurrentFogHeight2;

	private float m_CurrentFogFalloff2;

	private float m_CurrentFogOpacity;

	private float m_CurrentFogStartDistance;

	private float m_CurrentFogEndDistance;

	private Color m_CurrentFogColor;

	private float m_TargetFogIntensity;

	private float m_TargetFogHeight;

	private float m_TargetFogFalloff;

	private float m_TargetFogIntensity2;

	private float m_TargetFogHeight2;

	private float m_TargetFogFalloff2;

	private float m_TargetFogOpacity;

	private float m_TargetFogStartDistance;

	private float m_TargetFogEndDistance;

	private Color m_TargetFogColor;

	private float m_RevertFogIntensity;

	private float m_RevertFogHeight;

	private float m_RevertFogFalloff;

	private float m_RevertFogIntensity2;

	private float m_RevertFogHeight2;

	private float m_RevertFogFalloff2;

	private float m_RevertFogOpacity;

	private float m_RevertFogStartDistance;

	private float m_RevertFogEndDistance;

	private Color m_RevertFogColor;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.fogSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.fogSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			Color a = m_ActiveWeatherAsset.fogColor.Evaluate(startPoint);
			Color b = m_NextWeatherAsset.fogColor.Evaluate(0f);
			m_CurrentFogColor = Color.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.fogHeight.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.fogHeight.Evaluate(0f);
			m_CurrentFogHeight = Mathf.Lerp(a2, b2, interpolatePhase);
			float a3 = m_ActiveWeatherAsset.fogHeightFalloff.Evaluate(startPoint);
			float b3 = m_NextWeatherAsset.fogHeightFalloff.Evaluate(0f);
			m_CurrentFogFalloff = Mathf.Lerp(a3, b3, interpolatePhase);
			float a4 = m_ActiveWeatherAsset.fogHeight2.Evaluate(startPoint);
			float b4 = m_NextWeatherAsset.fogHeight2.Evaluate(0f);
			m_CurrentFogHeight2 = Mathf.Lerp(a4, b4, interpolatePhase);
			float a5 = m_ActiveWeatherAsset.fogHeightFalloff2.Evaluate(startPoint);
			float b5 = m_NextWeatherAsset.fogHeightFalloff2.Evaluate(0f);
			m_CurrentFogFalloff2 = Mathf.Lerp(a5, b5, interpolatePhase);
			float a6 = m_ActiveWeatherAsset.fogMaxOpacity.Evaluate(startPoint);
			float b6 = m_NextWeatherAsset.fogMaxOpacity.Evaluate(0f);
			m_CurrentFogOpacity = Mathf.Lerp(a6, b6, interpolatePhase);
			float a7 = m_ActiveWeatherAsset.fogStartDistance.Evaluate(startPoint);
			float b7 = m_NextWeatherAsset.fogStartDistance.Evaluate(0f);
			m_CurrentFogStartDistance = Mathf.Lerp(a7, b7, interpolatePhase);
			float a8 = m_ActiveWeatherAsset.fogEndDistance.Evaluate(startPoint);
			float b8 = m_NextWeatherAsset.fogEndDistance.Evaluate(0f);
			m_CurrentFogEndDistance = Mathf.Lerp(a8, b8, interpolatePhase);
			if (canUpdateControlProperty())
			{
				float a9 = m_ActiveWeatherAsset.fogIntensityCurve.Evaluate(startPoint);
				float b9 = m_NextWeatherAsset.fogIntensityCurve.Evaluate(0f);
				m_CurrentFogIntensity = Mathf.Lerp(a9, b9, interpolatePhase);
				float a10 = m_ActiveWeatherAsset.fogIntensity2.Evaluate(startPoint);
				float b10 = m_NextWeatherAsset.fogIntensity2.Evaluate(0f);
				m_CurrentFogIntensity2 = Mathf.Lerp(a10, b10, interpolatePhase);
			}
		}
		else
		{
			m_CurrentFogColor = m_ActiveWeatherAsset.fogColor.Evaluate(dayPercent);
			m_CurrentFogHeight = m_ActiveWeatherAsset.fogHeight.Evaluate(dayPercent);
			m_CurrentFogFalloff = m_ActiveWeatherAsset.fogHeightFalloff.Evaluate(dayPercent);
			m_CurrentFogHeight2 = m_ActiveWeatherAsset.fogHeight2.Evaluate(dayPercent);
			m_CurrentFogFalloff2 = m_ActiveWeatherAsset.fogHeightFalloff2.Evaluate(dayPercent);
			m_CurrentFogOpacity = m_ActiveWeatherAsset.fogMaxOpacity.Evaluate(dayPercent);
			m_CurrentFogStartDistance = m_ActiveWeatherAsset.fogStartDistance.Evaluate(dayPercent);
			m_CurrentFogEndDistance = m_ActiveWeatherAsset.fogEndDistance.Evaluate(dayPercent);
			if (canUpdateControlProperty())
			{
				m_CurrentFogIntensity = m_ActiveWeatherAsset.fogIntensityCurve.Evaluate(dayPercent);
				m_CurrentFogIntensity2 = m_ActiveWeatherAsset.fogIntensity2.Evaluate(dayPercent);
			}
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentFogHeight = m_CurrentWeatherNode.fogHeight;
			m_CurrentFogFalloff = m_CurrentWeatherNode.fogHeightFalloff;
			m_CurrentFogHeight2 = m_CurrentWeatherNode.fogHeight2;
			m_CurrentFogFalloff2 = m_CurrentWeatherNode.fogHeightFalloff2;
			m_CurrentFogOpacity = m_CurrentWeatherNode.fogMaxOpacity;
			m_CurrentFogStartDistance = m_CurrentWeatherNode.fogStartDistance;
			m_CurrentFogEndDistance = m_CurrentWeatherNode.fogEndDistance;
			m_CurrentFogColor = m_CurrentWeatherNode.fogColor;
			m_CurrentFogMode = m_CurrentWeatherNode.fogMode;
			if (canUpdateControlProperty())
			{
				m_CurrentFogIntensity = m_CurrentWeatherNode.fogIntensity;
				m_CurrentFogIntensity2 = m_CurrentWeatherNode.fogIntensity2;
			}
		}
		else
		{
			m_CurrentFogHeight = Mathf.Lerp(m_PreviousWeatherNode.fogHeight, m_CurrentWeatherNode.fogHeight, percent);
			m_CurrentFogFalloff = Mathf.Lerp(m_PreviousWeatherNode.fogHeightFalloff, m_CurrentWeatherNode.fogHeightFalloff, percent);
			m_CurrentFogHeight2 = Mathf.Lerp(m_PreviousWeatherNode.fogHeight2, m_CurrentWeatherNode.fogHeight2, percent);
			m_CurrentFogFalloff2 = Mathf.Lerp(m_PreviousWeatherNode.fogHeightFalloff2, m_CurrentWeatherNode.fogHeightFalloff2, percent);
			m_CurrentFogOpacity = Mathf.Lerp(m_PreviousWeatherNode.fogMaxOpacity, m_CurrentWeatherNode.fogMaxOpacity, percent);
			m_CurrentFogStartDistance = Mathf.Lerp(m_PreviousWeatherNode.fogStartDistance, m_CurrentWeatherNode.fogStartDistance, percent);
			m_CurrentFogEndDistance = Mathf.Lerp(m_PreviousWeatherNode.fogEndDistance, m_CurrentWeatherNode.fogEndDistance, percent);
			m_CurrentFogColor = Color.Lerp(m_PreviousWeatherNode.fogColor, m_CurrentWeatherNode.fogColor, percent);
			m_CurrentFogMode = m_CurrentWeatherNode.fogMode;
			if (canUpdateControlProperty())
			{
				m_CurrentFogIntensity = Mathf.Lerp(m_PreviousWeatherNode.fogIntensity, m_CurrentWeatherNode.fogIntensity, percent);
				m_CurrentFogIntensity2 = Mathf.Lerp(m_PreviousWeatherNode.fogIntensity2, m_CurrentWeatherNode.fogIntensity2, percent);
			}
		}
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		if (resetData)
		{
			m_LastFogIntensity = 0f;
			m_LastFogIntensity2 = 0f;
		}
		else
		{
			m_LastFogIntensity = m_CurrentFogIntensity;
			m_LastFogIntensity2 = m_CurrentFogIntensity2;
		}
		m_LastFogHeight = m_CurrentFogHeight;
		m_LastFogHeight2 = m_CurrentFogHeight2;
		m_LastFogFalloff = m_CurrentFogFalloff;
		m_LastFogFalloff2 = m_CurrentFogFalloff2;
		m_LastFogOpacity = m_CurrentFogOpacity;
		m_LastFogStartDistance = m_CurrentFogStartDistance;
		m_LastFogEndDistance = m_CurrentFogEndDistance;
		m_LastFogColor = m_CurrentFogColor;
	}

	protected override void executeInControl()
	{
		if (m_CurrentFogIntensity > 0f)
		{
			RenderSettings.fog = true;
			RenderSettings.fogMode = m_CurrentFogMode;
			RenderSettings.fogDensity = m_CurrentFogIntensity;
			RenderSettings.fogColor = m_CurrentFogColor;
			RenderSettings.fogStartDistance = m_CurrentFogStartDistance;
			RenderSettings.fogEndDistance = m_CurrentFogEndDistance;
		}
		else
		{
			RenderSettings.fog = false;
		}
	}

	public override void SetTotalTransitionFactor(float percent, float interval = 3f, bool resetCurrentData = false)
	{
		base.SetTotalTransitionFactor(percent, interval, resetCurrentData);
		WeatherMinMaxParam weatherClampConfig = m_WeatherMgr.GetWeatherClampConfig();
		if (weatherClampConfig != null)
		{
			float fogIntensity = weatherClampConfig.fogIntensityClampCurve.Evaluate(percent);
			float fogIntensity2 = weatherClampConfig.fogIntensity2ClampCurve.Evaluate(percent);
			setTransitionTarget(fogIntensity, fogIntensity2);
		}
	}

	private void setTransitionTarget(float fogIntensity, float fogIntensity2)
	{
		m_TargetFogIntensity = fogIntensity;
		m_TargetFogIntensity2 = fogIntensity2;
		m_TargetFogHeight = m_CurrentFogHeight;
		m_TargetFogHeight2 = m_CurrentFogHeight2;
		m_TargetFogFalloff = m_CurrentFogFalloff;
		m_TargetFogFalloff2 = m_CurrentFogFalloff2;
		m_TargetFogOpacity = m_CurrentFogOpacity;
		m_TargetFogStartDistance = m_CurrentFogStartDistance;
		m_TargetFogEndDistance = m_CurrentFogEndDistance;
		m_TargetFogColor = m_CurrentFogColor;
	}

	private void setTransitionTarget(float fogIntensity, float fogIntensity2, float fogHeight, float fogHeight2, float fogFalloff, float fogFalloff2, float fogOpacity, float fogStartDist, float fogEndDist, Color fogColor)
	{
		m_TargetFogIntensity = fogIntensity;
		m_TargetFogIntensity2 = fogIntensity2;
		m_TargetFogHeight = fogHeight;
		m_TargetFogHeight2 = fogHeight2;
		m_TargetFogFalloff = fogFalloff;
		m_TargetFogFalloff2 = fogFalloff2;
		m_TargetFogOpacity = fogOpacity;
		m_TargetFogStartDistance = fogStartDist;
		m_TargetFogEndDistance = fogEndDist;
		m_TargetFogColor = fogColor;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentFogIntensity = Mathf.Lerp(m_LastFogIntensity, m_TargetFogIntensity, percent);
		m_CurrentFogHeight = Mathf.Lerp(m_LastFogHeight, m_TargetFogHeight, percent);
		m_CurrentFogFalloff = Mathf.Lerp(m_LastFogFalloff, m_TargetFogFalloff, percent);
		m_CurrentFogIntensity2 = Mathf.Lerp(m_LastFogIntensity2, m_TargetFogIntensity2, percent);
		m_CurrentFogHeight2 = Mathf.Lerp(m_LastFogHeight2, m_TargetFogHeight2, percent);
		m_CurrentFogFalloff2 = Mathf.Lerp(m_LastFogFalloff2, m_TargetFogFalloff2, percent);
		m_CurrentFogOpacity = Mathf.Lerp(m_LastFogOpacity, m_TargetFogOpacity, percent);
		m_CurrentFogStartDistance = Mathf.Lerp(m_LastFogStartDistance, m_TargetFogStartDistance, percent);
		m_CurrentFogEndDistance = Mathf.Lerp(m_LastFogEndDistance, m_TargetFogEndDistance, percent);
		m_CurrentFogColor = Color.Lerp(m_LastFogColor, m_TargetFogColor, percent);
	}

	protected override void setRevertTargetParam()
	{
		base.setRevertTargetParam();
		m_TargetFogIntensity = m_RevertFogIntensity;
		m_TargetFogIntensity2 = m_RevertFogIntensity2;
		m_TargetFogHeight = m_RevertFogHeight;
		m_TargetFogHeight2 = m_RevertFogHeight2;
		m_TargetFogFalloff = m_RevertFogFalloff;
		m_TargetFogFalloff2 = m_RevertFogFalloff2;
		m_TargetFogOpacity = m_RevertFogOpacity;
		m_TargetFogStartDistance = m_RevertFogStartDistance;
		m_TargetFogEndDistance = m_RevertFogEndDistance;
		m_TargetFogColor = m_RevertFogColor;
	}

	protected override void recordRevertData()
	{
		base.recordRevertData();
		m_RevertFogIntensity = m_CurrentFogIntensity;
		m_RevertFogIntensity2 = m_CurrentFogIntensity2;
		m_RevertFogHeight = m_CurrentFogHeight;
		m_RevertFogHeight2 = m_CurrentFogHeight2;
		m_RevertFogFalloff = m_CurrentFogFalloff;
		m_RevertFogFalloff2 = m_CurrentFogFalloff2;
		m_RevertFogOpacity = m_CurrentFogOpacity;
		m_RevertFogStartDistance = m_CurrentFogStartDistance;
		m_RevertFogEndDistance = m_CurrentFogEndDistance;
		m_RevertFogColor = m_CurrentFogColor;
	}

	public override void Reset()
	{
	}
}
