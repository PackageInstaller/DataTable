using UnityEngine;

public class WeatherSubSystem_Star : WeatherSubSystemBase
{
	private float m_LastStarFade;

	private float m_LastStarSpeed;

	private float m_CurrentStarFade;

	private float m_CurrentStarSpeed;

	private float m_TargetStarFade;

	private float m_TargetStarSpeed;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.starSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.starSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			float a = m_ActiveWeatherAsset.starFadeCurve.Evaluate(startPoint);
			float b = m_NextWeatherAsset.starFadeCurve.Evaluate(0f);
			m_CurrentStarFade = Mathf.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.starSpeedCurve.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.starSpeedCurve.Evaluate(0f);
			m_CurrentStarSpeed = Mathf.Lerp(a2, b2, interpolatePhase);
		}
		else
		{
			m_CurrentStarFade = m_ActiveWeatherAsset.starFadeCurve.Evaluate(dayPercent);
			m_CurrentStarSpeed = m_ActiveWeatherAsset.starSpeedCurve.Evaluate(dayPercent);
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentStarFade = m_CurrentWeatherNode.starFade;
			m_CurrentStarSpeed = m_CurrentWeatherNode.starSpeed;
		}
		else
		{
			m_CurrentStarFade = Mathf.Lerp(m_PreviousWeatherNode.starFade, m_CurrentWeatherNode.starFade, percent);
			m_CurrentStarSpeed = Mathf.Lerp(m_PreviousWeatherNode.starSpeed, m_CurrentWeatherNode.starSpeed, percent);
		}
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastStarFade = m_CurrentStarFade;
		m_LastStarSpeed = m_CurrentStarSpeed;
	}

	protected override void executeOutOfControl()
	{
		if (m_Material != null)
		{
			m_Material.SetFloat(WeatherShaderConfig.Skybox_StarsCutoffPropertyId, m_CurrentStarFade);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_StarsSpeedPropertyId, m_CurrentStarSpeed);
		}
	}

	private void setTransitionTarget(float starFade, float starSpeed)
	{
		m_TargetStarFade = starFade;
		m_TargetStarSpeed = starSpeed;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentStarFade = Mathf.Lerp(m_LastStarFade, m_TargetStarFade, percent);
		m_CurrentStarSpeed = Mathf.Lerp(m_LastStarSpeed, m_TargetStarSpeed, percent);
	}
}
