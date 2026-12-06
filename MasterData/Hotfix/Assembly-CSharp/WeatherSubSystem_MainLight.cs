using UnityEngine;

public class WeatherSubSystem_MainLight : WeatherSubSystemBase
{
	private Vector3 m_CurrentLightAngle;

	private float m_CurrentSunIntensity;

	private float m_CurrentMoonIntensity;

	private Color m_CurrentSunColor;

	private float m_CurrentRainySunIntensity;

	private Color m_CurrentRainySunColor;

	private Color m_CurrentMoonColor;

	private float m_CurrentRainyLerp;

	private Vector3 m_LastLightAngle;

	private float m_LastSunIntensity;

	private float m_LastMoonIntensity;

	private Color m_LastSunColor;

	private float m_LastRainySunIntensity;

	private Color m_LastRainySunColor;

	private Color m_LastMoonColor;

	private float m_LastRainyLerp;

	private Vector3 m_TargetLightAngle;

	private float m_TargetSunIntensity;

	private float m_TargetMoonIntensity;

	private Color m_TargetSunColor;

	private float m_TargetRainySunIntensity;

	private Color m_TargetRainySunColor;

	private Color m_TargetMoonColor;

	private float m_TargetRainyLerp;

	private Color m_FinalSunLightColor;

	private float m_RevertRainyLerp;

	private bool m_SunPhase = true;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.mainLightSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.mainLightSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		m_CurrentSunIntensity = m_ActiveWeatherAsset.sunLightIntensity.Evaluate(dayPercent);
		m_CurrentMoonIntensity = m_ActiveWeatherAsset.moonLightIntensity.Evaluate(dayPercent);
		m_CurrentSunColor = m_ActiveWeatherAsset.sunLightColor.Evaluate(dayPercent);
		m_CurrentRainySunIntensity = m_ActiveWeatherAsset.rainySunLightIntensity.Evaluate(dayPercent);
		m_CurrentRainySunColor = m_ActiveWeatherAsset.rainySunLightColor.Evaluate(dayPercent);
		m_CurrentMoonColor = m_ActiveWeatherAsset.moonLightColor.Evaluate(dayPercent);
		if (canUpdateControlProperty())
		{
			m_CurrentRainyLerp = m_ActiveWeatherAsset.rainyPercent.Evaluate(dayPercent);
		}
		if (m_NextWeatherAsset != null)
		{
			setLightRotation(m_ActiveWeatherAsset.directionalLightAngle, m_NextWeatherAsset.directionalLightAngle, dayPercent);
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentSunIntensity = m_CurrentWeatherNode.sunLightIntensity;
			m_CurrentMoonIntensity = m_CurrentWeatherNode.moonLightIntensity;
			m_CurrentSunColor = m_CurrentWeatherNode.sunLightColor;
			m_CurrentRainySunIntensity = m_CurrentWeatherNode.rainySunLightIntensity;
			m_CurrentRainySunColor = m_CurrentWeatherNode.rainySunLightColor;
			m_CurrentMoonColor = m_CurrentWeatherNode.moonLightColor;
			if (canUpdateControlProperty())
			{
				m_CurrentRainyLerp = m_CurrentWeatherNode.rainyPercent;
			}
			return;
		}
		m_CurrentSunIntensity = Mathf.Lerp(m_PreviousWeatherNode.sunLightIntensity, m_CurrentWeatherNode.sunLightIntensity, percent);
		m_CurrentMoonIntensity = Mathf.Lerp(m_PreviousWeatherNode.moonLightIntensity, m_CurrentWeatherNode.moonLightIntensity, percent);
		m_CurrentSunColor = Color.Lerp(m_PreviousWeatherNode.sunLightColor, m_CurrentWeatherNode.sunLightColor, percent);
		m_CurrentRainySunIntensity = Mathf.Lerp(m_PreviousWeatherNode.rainySunLightIntensity, m_CurrentWeatherNode.rainySunLightIntensity, percent);
		m_CurrentRainySunColor = Color.Lerp(m_PreviousWeatherNode.rainySunLightColor, m_CurrentWeatherNode.rainySunLightColor, percent);
		m_CurrentMoonColor = Color.Lerp(m_PreviousWeatherNode.moonLightColor, m_CurrentWeatherNode.moonLightColor, percent);
		if (canUpdateControlProperty())
		{
			m_CurrentRainyLerp = Mathf.Lerp(m_PreviousWeatherNode.rainyPercent, m_CurrentWeatherNode.rainyPercent, percent);
		}
		if (Vector3.Angle(m_PreviousWeatherNode.directionalLightAngle, m_CurrentWeatherNode.directionalLightAngle) > 1f)
		{
			setLightRotation(m_PreviousWeatherNode.directionalLightAngle, m_CurrentWeatherNode.directionalLightAngle, percent);
		}
	}

	private void setLightRotation(Vector3 curAngle, Vector3 nextAngle, float percent)
	{
		curAngle.x %= 360f;
		nextAngle.x %= 360f;
		if (nextAngle.x <= curAngle.x)
		{
			nextAngle.x += 360f;
		}
		float num = (nextAngle.x - curAngle.x) * percent;
		curAngle.x += num;
		Light sunLight = m_WeatherMgr.GetSunLight();
		if (sunLight != null)
		{
			sunLight.transform.rotation = Quaternion.Euler(curAngle);
		}
	}

	private bool shouldUpateLightDirection(float curAngle, float preAngle, float deltaPercent)
	{
		float num = 60f;
		if (curAngle <= num || curAngle >= 360f - num)
		{
			return true;
		}
		return curAngle - preAngle > 0.1f;
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastLightAngle = m_CurrentLightAngle;
		m_LastSunIntensity = m_CurrentSunIntensity;
		m_LastMoonIntensity = m_CurrentMoonIntensity;
		m_LastSunColor = m_CurrentSunColor;
		m_LastRainySunIntensity = m_CurrentRainySunIntensity;
		m_LastRainySunColor = m_CurrentRainySunColor;
		m_LastMoonColor = m_CurrentMoonColor;
		m_LastRainyLerp = m_CurrentRainyLerp;
	}

	protected override void executeOutOfControl()
	{
		setFinalSunLightColor();
		Light sunLight = m_WeatherMgr.GetSunLight();
		Light moonLight = m_WeatherMgr.GetMoonLight();
		bool flag = sunLight != null;
		bool flag2 = moonLight != null;
		if (flag)
		{
			sunLight.intensity = m_CurrentSunIntensity;
			sunLight.color = m_FinalSunLightColor;
		}
		if (flag2)
		{
			moonLight.intensity = m_CurrentMoonIntensity;
			moonLight.color = m_CurrentMoonColor;
		}
		if (flag)
		{
			float intensity = sunLight.intensity;
			if (flag2)
			{
				float intensity2 = moonLight.intensity;
				m_SunPhase = intensity >= intensity2 && intensity > 0f;
				sunLight.enabled = m_SunPhase;
				moonLight.enabled = !m_SunPhase;
			}
			else
			{
				m_SunPhase = true;
				sunLight.enabled = true;
			}
			m_WeatherMgr.SetDayPhase(m_SunPhase);
		}
		if (m_SunPhase)
		{
			Shader.EnableKeyword("_DAYPHASE");
		}
		else
		{
			Shader.DisableKeyword("_DAYPHASE");
		}
	}

	public override void SetTotalTransitionFactor(float factor, float transitionInterval = 3f, bool resetData = false)
	{
		base.SetTotalTransitionFactor(factor, transitionInterval, resetData);
		setTransitionTarget(factor);
	}

	private void setTransitionTarget(float targetRainLerp)
	{
		m_TargetRainyLerp = targetRainLerp;
		m_TargetLightAngle = m_CurrentLightAngle;
		m_TargetSunIntensity = m_CurrentSunIntensity;
		m_TargetMoonIntensity = m_CurrentMoonIntensity;
		m_TargetSunColor = m_CurrentSunColor;
		m_TargetRainySunIntensity = m_CurrentRainySunIntensity;
		m_TargetRainySunColor = m_CurrentRainySunColor;
		m_TargetMoonColor = m_CurrentMoonColor;
	}

	private void setFinalSunLightColor()
	{
		if (m_ExecutingTransition && canUpdateControlProperty())
		{
			m_FinalSunLightColor = Color.Lerp(m_CurrentSunColor, m_CurrentRainySunColor, m_TargetRainyLerp);
		}
		else
		{
			m_FinalSunLightColor = Color.Lerp(m_CurrentSunColor, m_CurrentRainySunColor, m_CurrentRainyLerp);
		}
	}

	protected override void setRevertTargetParam()
	{
		base.setRevertTargetParam();
		m_TargetRainyLerp = m_RevertRainyLerp;
	}

	protected override void recordRevertData()
	{
		base.recordRevertData();
		m_RevertRainyLerp = m_CurrentRainyLerp;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentLightAngle = Vector3.Lerp(m_LastLightAngle, m_TargetLightAngle, percent);
		m_CurrentSunIntensity = Mathf.Lerp(m_LastSunIntensity, m_TargetSunIntensity, percent);
		m_CurrentMoonIntensity = Mathf.Lerp(m_LastMoonIntensity, m_TargetMoonIntensity, percent);
		m_CurrentSunColor = Color.Lerp(m_LastSunColor, m_TargetSunColor, percent);
		m_CurrentRainySunIntensity = Mathf.Lerp(m_LastRainySunIntensity, m_TargetRainySunIntensity, percent);
		m_CurrentRainySunColor = Color.Lerp(m_LastRainySunColor, m_TargetRainySunColor, percent);
		m_CurrentMoonColor = Color.Lerp(m_LastMoonColor, m_TargetMoonColor, percent);
		m_CurrentRainyLerp = Mathf.Lerp(m_LastRainyLerp, m_TargetRainyLerp, percent);
	}
}
