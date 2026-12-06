using UnityEngine;

public class WeatherSubSystem_Noise : WeatherSubSystemBase
{
	private float m_LastBaseNoise;

	private float m_LastSecondNoise;

	private float m_LastDistortScale;

	private float m_CurrentBaseNoise;

	private float m_CurrentSecondNoise;

	private float m_CurrentDistortScale;

	private float m_TargetBaseNoise;

	private float m_TargetSecondNoise;

	private float m_TargetDistortScale;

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
		if (interpolatePhase > 0f)
		{
			float a = m_ActiveWeatherAsset.baseNoiseScaleCurve.Evaluate(startPoint);
			float b = m_NextWeatherAsset.baseNoiseScaleCurve.Evaluate(0f);
			m_CurrentBaseNoise = Mathf.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.secondaryNoiseScaleCurve.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.secondaryNoiseScaleCurve.Evaluate(0f);
			m_CurrentSecondNoise = Mathf.Lerp(a2, b2, interpolatePhase);
			float a3 = m_ActiveWeatherAsset.distortScaleCurve.Evaluate(startPoint);
			float b3 = m_NextWeatherAsset.distortScaleCurve.Evaluate(0f);
			m_CurrentDistortScale = Mathf.Lerp(a3, b3, interpolatePhase);
		}
		else
		{
			m_CurrentBaseNoise = m_ActiveWeatherAsset.baseNoiseScaleCurve.Evaluate(dayPercent);
			m_CurrentSecondNoise = m_ActiveWeatherAsset.secondaryNoiseScaleCurve.Evaluate(dayPercent);
			m_CurrentDistortScale = m_ActiveWeatherAsset.distortScaleCurve.Evaluate(dayPercent);
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentBaseNoise = m_CurrentWeatherNode.baseNoiseScale;
			m_CurrentSecondNoise = m_CurrentWeatherNode.secondaryNoiseScale;
			m_LastDistortScale = m_CurrentWeatherNode.distortScale;
		}
		else
		{
			m_CurrentBaseNoise = Mathf.Lerp(m_PreviousWeatherNode.baseNoiseScale, m_CurrentWeatherNode.baseNoiseScale, percent);
			m_CurrentSecondNoise = Mathf.Lerp(m_PreviousWeatherNode.secondaryNoiseScale, m_CurrentWeatherNode.secondaryNoiseScale, percent);
			m_LastDistortScale = Mathf.Lerp(m_PreviousWeatherNode.distortScale, m_CurrentWeatherNode.distortScale, percent);
		}
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastBaseNoise = m_CurrentBaseNoise;
		m_LastSecondNoise = m_CurrentSecondNoise;
		m_LastDistortScale = m_CurrentDistortScale;
	}

	protected override void executeOutOfControl()
	{
		if (m_Material != null)
		{
			m_Material.SetFloat(WeatherShaderConfig.Skybox_BaseNoiseScalePropertyId, m_CurrentBaseNoise);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_SecNoiseScalePropertyId, m_CurrentSecondNoise);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_DistortScalePropertyId, m_CurrentDistortScale);
		}
	}

	private void setTransitionTarget(float baseNoise, float secondNoise, float distortScale)
	{
		m_TargetBaseNoise = baseNoise;
		m_TargetSecondNoise = secondNoise;
		m_TargetDistortScale = distortScale;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentBaseNoise = Mathf.Lerp(m_LastBaseNoise, m_TargetBaseNoise, percent);
		m_CurrentSecondNoise = Mathf.Lerp(m_LastSecondNoise, m_TargetSecondNoise, percent);
		m_CurrentDistortScale = Mathf.Lerp(m_LastDistortScale, m_TargetDistortScale, percent);
	}
}
