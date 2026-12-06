using UnityEngine;

public class WeatherSubSystem_BoxRain : WeatherSubSystemBase
{
	private float m_LastBoxRainCount;

	private float m_LastBoxRainSpeed;

	private float m_LastBoxRainLength;

	private float m_CurrentBoxRainCount;

	private float m_CurrentBoxRainSpeed;

	private float m_CurrentBoxRainLength;

	private float m_TargetBoxRainCount;

	private float m_TargetBoxRainSpeed;

	private float m_TargetBoxRainLength;

	private float m_RevertBoxRainCount;

	private float m_RevertBoxRainSpeed;

	private float m_RevertBoxRainLength;

	private WeatherComponent_BoxRain m_BoxRainComponent;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.boxRainSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.boxRainSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (canUpdateControlProperty())
		{
			if (interpolatePhase > 0f)
			{
				float a = m_ActiveWeatherAsset.boxRainDensity.Evaluate(startPoint);
				float b = m_NextWeatherAsset.boxRainDensity.Evaluate(0f);
				m_CurrentBoxRainCount = Mathf.Lerp(a, b, interpolatePhase);
				float a2 = m_ActiveWeatherAsset.boxRainSpeed.Evaluate(startPoint);
				float b2 = m_NextWeatherAsset.boxRainSpeed.Evaluate(0f);
				m_CurrentBoxRainSpeed = Mathf.Lerp(a2, b2, interpolatePhase);
				float a3 = m_ActiveWeatherAsset.boxRainLength.Evaluate(startPoint);
				float b3 = m_NextWeatherAsset.boxRainLength.Evaluate(0f);
				m_CurrentBoxRainLength = Mathf.Lerp(a3, b3, interpolatePhase);
			}
			else
			{
				m_CurrentBoxRainCount = m_ActiveWeatherAsset.boxRainDensity.Evaluate(dayPercent);
				m_CurrentBoxRainSpeed = m_ActiveWeatherAsset.boxRainSpeed.Evaluate(dayPercent);
				m_CurrentBoxRainLength = m_ActiveWeatherAsset.boxRainLength.Evaluate(dayPercent);
			}
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (canUpdateControlProperty())
		{
			if (percent >= 1f || percent <= 0f)
			{
				m_CurrentBoxRainCount = m_CurrentWeatherNode.boxRainDensity;
				m_CurrentBoxRainSpeed = m_CurrentWeatherNode.boxRainSpeed;
				m_CurrentBoxRainLength = m_CurrentWeatherNode.boxRainLength;
			}
			else
			{
				m_CurrentBoxRainCount = Mathf.Lerp(m_PreviousWeatherNode.boxRainDensity, m_CurrentWeatherNode.boxRainDensity, percent);
				m_CurrentBoxRainSpeed = Mathf.Lerp(m_PreviousWeatherNode.boxRainSpeed, m_CurrentWeatherNode.boxRainSpeed, percent);
				m_CurrentBoxRainLength = Mathf.Lerp(m_PreviousWeatherNode.boxRainLength, m_CurrentWeatherNode.boxRainLength, percent);
			}
		}
	}

	public void AttachComponent(WeatherComponent_BoxRain rainComponent)
	{
		m_BoxRainComponent = rainComponent;
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		if (resetData)
		{
			m_LastBoxRainCount = 0f;
			m_LastBoxRainSpeed = 0f;
			m_LastBoxRainLength = 0f;
		}
		else
		{
			m_LastBoxRainCount = m_CurrentBoxRainCount;
			m_LastBoxRainSpeed = m_CurrentBoxRainSpeed;
			m_LastBoxRainLength = m_CurrentBoxRainLength;
		}
	}

	protected override void executeInControl()
	{
		if (m_BoxRainComponent != null)
		{
			m_BoxRainComponent.SetRain((int)(250f * m_CurrentBoxRainCount), m_CurrentBoxRainSpeed, m_CurrentBoxRainLength);
		}
	}

	public override void SetTotalTransitionFactor(float percent, float interval = 3f, bool resetCurrentData = false)
	{
		base.SetTotalTransitionFactor(percent, interval, resetCurrentData);
		WeatherMinMaxParam weatherClampConfig = m_WeatherMgr.GetWeatherClampConfig();
		if (weatherClampConfig != null)
		{
			float rainAmount = weatherClampConfig.boxRainCountClampCurve.Evaluate(percent);
			float rainSpeed = weatherClampConfig.boxRainSpeedClampCurve.Evaluate(percent);
			float rainLength = weatherClampConfig.boxRainLengthClampCurve.Evaluate(percent);
			setTransitionTarget(rainAmount, rainSpeed, rainLength);
		}
	}

	private void setTransitionTarget(float rainAmount, float rainSpeed, float rainLength)
	{
		m_TargetBoxRainCount = rainAmount;
		m_TargetBoxRainSpeed = rainSpeed;
		m_TargetBoxRainLength = rainLength;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentBoxRainCount = Mathf.Lerp(m_LastBoxRainCount, m_TargetBoxRainCount, percent);
		m_CurrentBoxRainSpeed = Mathf.Lerp(m_LastBoxRainSpeed, m_TargetBoxRainSpeed, percent);
		m_CurrentBoxRainLength = Mathf.Lerp(m_LastBoxRainLength, m_TargetBoxRainLength, percent);
	}

	protected override void setRevertTargetParam()
	{
		base.setRevertTargetParam();
		m_TargetBoxRainCount = m_RevertBoxRainCount;
		m_TargetBoxRainSpeed = m_RevertBoxRainSpeed;
		m_TargetBoxRainLength = m_RevertBoxRainLength;
	}

	protected override void recordRevertData()
	{
		base.recordRevertData();
		m_RevertBoxRainCount = m_CurrentBoxRainCount;
		m_RevertBoxRainSpeed = m_CurrentBoxRainSpeed;
		m_RevertBoxRainLength = m_CurrentBoxRainLength;
	}

	public override void Reset()
	{
		if (m_BoxRainComponent != null)
		{
			m_BoxRainComponent.Reset();
		}
	}
}
