using UnityEngine;

public class WeatherSubSystem_Lightning : WeatherSubSystemBase
{
	private float m_LastLightningMinInterval;

	private float m_LastLightningMaxInterval;

	private float m_LastLightningMinIntensity;

	private float m_LastLightningMaxIntensity;

	private bool m_CurrentLightningOpen;

	private float m_CurrentLightningMinInterval;

	private float m_CurrentLightningMaxInterval;

	private float m_CurrentLightningMinIntensity;

	private float m_CurrentLightningMaxIntensity;

	private bool m_TargetLightningOpen;

	private float m_TargetLightningMinInterval;

	private float m_TargetLightningMaxInterval;

	private float m_TargetLightningMinIntensity;

	private float m_TargetLightningMaxIntensity;

	private float _lightningTimer;

	private float _lightningInterval;

	private float _lightningIntensity;

	private WeatherComponent_Lightning m_LightningComponent;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.lightningOpen);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.lightningOpen);
		}
	}

	public override void UpdateRealtimeWeather(float dayPercent, float startPoint, float interpolatePhase)
	{
		setRealtimeParam(dayPercent, startPoint, interpolatePhase);
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			float a = m_ActiveWeatherAsset.lightningInterval.Evaluate(startPoint);
			float b = m_NextWeatherAsset.lightningInterval.Evaluate(0f);
			_lightningInterval = Mathf.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.lightningIntensity.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.lightningIntensity.Evaluate(0f);
			_lightningIntensity = Mathf.Lerp(a2, b2, interpolatePhase);
			float a3 = m_ActiveWeatherAsset.lightningSwitch.Evaluate(startPoint);
			float b3 = m_NextWeatherAsset.lightningSwitch.Evaluate(0f);
			m_CurrentLightningOpen = Mathf.Lerp(a3, b3, interpolatePhase) >= 1f;
		}
		else
		{
			_lightningInterval = m_ActiveWeatherAsset.lightningInterval.Evaluate(dayPercent);
			_lightningIntensity = m_ActiveWeatherAsset.lightningIntensity.Evaluate(dayPercent);
			m_CurrentLightningOpen = m_ActiveWeatherAsset.lightningSwitch.Evaluate(dayPercent) >= 1f;
		}
	}

	public override void UpdateWeatherNodeData(float percent)
	{
		setWeatherNodeParam(percent);
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentLightningOpen = m_CurrentWeatherNode.lightningSwitch;
			m_CurrentLightningMinInterval = m_CurrentWeatherNode.minLightningInterval;
			m_CurrentLightningMaxInterval = m_CurrentWeatherNode.maxLightningInterval;
			m_CurrentLightningMinIntensity = m_CurrentWeatherNode.minLightningIntensity;
			m_CurrentLightningMaxIntensity = m_CurrentWeatherNode.maxLightningIntensity;
		}
		else
		{
			m_CurrentLightningOpen = (((double)percent > 0.5) ? m_CurrentWeatherNode.lightningSwitch : m_PreviousWeatherNode.lightningSwitch);
			m_CurrentLightningMinInterval = Mathf.Lerp(m_PreviousWeatherNode.minLightningInterval, m_CurrentWeatherNode.minLightningInterval, percent);
			m_CurrentLightningMaxInterval = Mathf.Lerp(m_PreviousWeatherNode.maxLightningInterval, m_CurrentWeatherNode.maxLightningInterval, percent);
			m_CurrentLightningMinIntensity = Mathf.Lerp(m_PreviousWeatherNode.minLightningIntensity, m_CurrentWeatherNode.minLightningIntensity, percent);
			m_CurrentLightningMaxIntensity = Mathf.Lerp(m_PreviousWeatherNode.maxLightningIntensity, m_CurrentWeatherNode.maxLightningIntensity, percent);
		}
	}

	public void AttachComponent(WeatherComponent_Lightning attachComponent)
	{
		m_LightningComponent = attachComponent;
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastLightningMaxInterval = m_CurrentLightningMinInterval;
		m_LastLightningMaxInterval = m_CurrentLightningMaxInterval;
		m_LastLightningMinIntensity = m_CurrentLightningMinIntensity;
		m_LastLightningMaxIntensity = m_CurrentLightningMaxIntensity;
	}

	protected override void executeOutOfControl()
	{
		if (m_LightningComponent != null)
		{
			m_LightningComponent.GenerateLightning(_lightningIntensity);
		}
	}

	private void setTransitionTarget(bool lightningOpen, float minInterval, float maxInterval, float minIntensity, float maxIntensity)
	{
		m_TargetLightningOpen = lightningOpen;
		m_TargetLightningMinInterval = minInterval;
		m_TargetLightningMaxInterval = maxInterval;
		m_TargetLightningMinIntensity = minIntensity;
		m_TargetLightningMaxIntensity = maxIntensity;
	}

	public override void Transition(float percent)
	{
		m_CurrentLightningOpen = ((percent > 0.5f) ? m_TargetLightningOpen : m_CurrentLightningOpen);
		m_CurrentLightningMinInterval = Mathf.Lerp(m_LastLightningMinInterval, m_TargetLightningMinInterval, percent);
		m_CurrentLightningMaxInterval = Mathf.Lerp(m_LastLightningMaxInterval, m_TargetLightningMaxInterval, percent);
		m_CurrentLightningMinIntensity = Mathf.Lerp(m_LastLightningMinIntensity, m_TargetLightningMinIntensity, percent);
		m_CurrentLightningMaxIntensity = Mathf.Lerp(m_LastLightningMaxIntensity, m_TargetLightningMaxIntensity, percent);
	}

	private void resetLightningParam()
	{
		if (!m_WeatherMgr.IsRealTimeWeather())
		{
			_lightningInterval = Random.Range(m_CurrentLightningMinInterval, m_CurrentLightningMaxInterval);
			_lightningIntensity = Random.Range(m_CurrentLightningMinIntensity, m_CurrentLightningMaxIntensity);
		}
	}

	public override void TickSubSystem(float dTime)
	{
		if (m_CurrentLightningOpen && Application.isPlaying)
		{
			_lightningTimer += dTime;
			if (_lightningTimer >= _lightningInterval)
			{
				executeOutOfControl();
				_lightningTimer = 0f;
				resetLightningParam();
			}
		}
	}
}
