using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WeatherSubSystem_ScreenRain : WeatherSubSystemBase
{
	private float m_LastScreenRainAmount;

	private float m_LastScreenRainScale;

	private float m_LastScreenRainSpeed;

	private float m_LastScreenRainTurbulence;

	private float m_CurrentScreenRainAmount;

	private float m_CurrentScreenRainScale;

	private float m_CurrentScreenRainSpeed;

	private float m_CurrentScreenRainTurbulence;

	private float m_TargetScreenRainAmount;

	private float m_TargetScreenRainScale;

	private float m_TargetScreenRainSpeed;

	private float m_TargetScreenRainTurbulence;

	private float m_RevertScreenRainAmount;

	private float m_RevertScreenRainScale;

	private float m_RevertScreenRainSpeed;

	private float m_RevertScreenRainTurbulence;

	private float m_MaxScreenRainAmount;

	private float m_MaxScreenRainSpeed;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.screenRainSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.screenRainSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (canUpdateControlProperty())
		{
			m_CurrentScreenRainAmount = m_ActiveWeatherAsset.screenRainAmount.Evaluate(dayPercent);
			m_CurrentScreenRainScale = m_ActiveWeatherAsset.screenRainScale.Evaluate(dayPercent);
			m_CurrentScreenRainSpeed = m_ActiveWeatherAsset.screenRainSpeed.Evaluate(dayPercent);
			m_CurrentScreenRainTurbulence = m_ActiveWeatherAsset.screenRainTurbulence.Evaluate(dayPercent);
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (canUpdateControlProperty())
		{
			if (percent >= 1f || percent <= 0f)
			{
				m_CurrentScreenRainAmount = m_CurrentWeatherNode.screenRainAmount;
				m_CurrentScreenRainScale = m_CurrentWeatherNode.screenRainScale;
				m_CurrentScreenRainSpeed = m_CurrentWeatherNode.screenRainSpeed;
				m_CurrentScreenRainTurbulence = m_CurrentWeatherNode.screenRainTurbulence;
			}
			else
			{
				m_CurrentScreenRainAmount = Mathf.Lerp(m_PreviousWeatherNode.screenRainAmount, m_CurrentWeatherNode.screenRainAmount, percent);
				m_CurrentScreenRainScale = Mathf.Lerp(m_PreviousWeatherNode.screenRainScale, m_CurrentWeatherNode.screenRainScale, percent);
				m_CurrentScreenRainSpeed = Mathf.Lerp(m_PreviousWeatherNode.screenRainSpeed, m_CurrentWeatherNode.screenRainSpeed, percent);
				m_CurrentScreenRainTurbulence = Mathf.Lerp(m_PreviousWeatherNode.screenRainTurbulence, m_CurrentWeatherNode.screenRainTurbulence, percent);
			}
		}
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		if (resetData)
		{
			m_LastScreenRainAmount = 0f;
			m_LastScreenRainScale = 0f;
			m_LastScreenRainSpeed = 0f;
			m_LastScreenRainTurbulence = 0f;
		}
		else
		{
			m_LastScreenRainAmount = m_CurrentScreenRainAmount;
			m_LastScreenRainScale = m_CurrentScreenRainScale;
			m_LastScreenRainSpeed = m_CurrentScreenRainSpeed;
			m_LastScreenRainTurbulence = m_CurrentScreenRainTurbulence;
		}
	}

	protected override void executeInControl()
	{
		int num;
		if (m_Material != null)
		{
			if (m_CurrentScreenRainAmount > 0f)
			{
				num = ((m_CurrentScreenRainScale > 0f) ? 1 : 0);
				if (num != 0)
				{
					goto IL_0047;
				}
			}
			else
			{
				num = 0;
			}
			m_MaxScreenRainSpeed = 0f;
			m_MaxScreenRainAmount = 0f;
			goto IL_0047;
		}
		RendererFeature_Rain.SetActiveFeature(active: false);
		return;
		IL_0047:
		m_Material.SetFloat(WeatherShaderConfig.ScreenRain_ScalePropertyId, m_CurrentScreenRainScale);
		m_Material.SetFloat(WeatherShaderConfig.ScreenRain_TurbulencePropertyId, m_CurrentScreenRainTurbulence);
		if (m_CurrentScreenRainSpeed > m_MaxScreenRainSpeed)
		{
			m_MaxScreenRainSpeed = m_CurrentScreenRainSpeed;
			m_Material.SetFloat(WeatherShaderConfig.ScreenRain_SpeedPropertyId, m_CurrentScreenRainSpeed);
		}
		if (m_CurrentScreenRainAmount > m_MaxScreenRainAmount)
		{
			m_MaxScreenRainAmount = m_CurrentScreenRainAmount;
			m_Material.SetFloat(WeatherShaderConfig.ScreenRain_AmountPropertyId, m_CurrentScreenRainAmount);
		}
		RendererFeature_Rain.SetRainMaterial(m_Material);
		RendererFeature_Rain.SetActiveFeature((byte)num != 0);
	}

	public override void SetTotalTransitionFactor(float factor, float interval = 3f, bool resetCurrentData = false)
	{
		base.SetTotalTransitionFactor(factor, interval, resetCurrentData);
		WeatherMinMaxParam weatherClampConfig = m_WeatherMgr.GetWeatherClampConfig();
		if (weatherClampConfig != null)
		{
			float rainAmount = weatherClampConfig.screenRainAmountClampCurve.Evaluate(factor);
			float rainScale = weatherClampConfig.screenRainScaleClampCurve.Evaluate(factor);
			float rainSpeed = weatherClampConfig.screenRainSpeedClampCurve.Evaluate(factor);
			float rainTurbulence = weatherClampConfig.screenRainTurbulenceClampCurve.Evaluate(factor);
			setTransitionTarget(rainAmount, rainScale, rainSpeed, rainTurbulence);
		}
	}

	private void setTransitionTarget(float rainAmount, float rainScale, float rainSpeed, float rainTurbulence)
	{
		m_TargetScreenRainAmount = rainAmount;
		m_TargetScreenRainScale = rainScale;
		m_TargetScreenRainSpeed = rainSpeed;
		m_TargetScreenRainTurbulence = rainTurbulence;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentScreenRainScale = Mathf.Lerp(m_LastScreenRainScale, m_TargetScreenRainScale, percent);
		m_CurrentScreenRainTurbulence = Mathf.Lerp(m_LastScreenRainTurbulence, m_TargetScreenRainTurbulence, percent);
		if (percent >= 1f)
		{
			m_CurrentScreenRainAmount = m_TargetScreenRainAmount;
			m_CurrentScreenRainSpeed = m_TargetScreenRainSpeed;
			m_MaxScreenRainAmount = 0f;
			m_MaxScreenRainSpeed = 0f;
			return;
		}
		float num = Mathf.Lerp(m_LastScreenRainAmount, m_TargetScreenRainAmount, percent);
		if (num > m_CurrentScreenRainAmount)
		{
			m_CurrentScreenRainAmount = num;
		}
		float num2 = Mathf.Lerp(m_LastScreenRainSpeed, m_TargetScreenRainSpeed, percent);
		if (num2 > m_CurrentScreenRainSpeed)
		{
			m_CurrentScreenRainSpeed = num2;
		}
	}

	protected override void setRevertTargetParam()
	{
		base.setRevertTargetParam();
		m_TargetScreenRainAmount = m_RevertScreenRainAmount;
		m_TargetScreenRainScale = m_RevertScreenRainScale;
		m_TargetScreenRainSpeed = m_RevertScreenRainSpeed;
		m_TargetScreenRainTurbulence = m_RevertScreenRainTurbulence;
	}

	protected override void recordRevertData()
	{
		base.recordRevertData();
		m_RevertScreenRainAmount = m_CurrentScreenRainAmount;
		m_RevertScreenRainScale = m_CurrentScreenRainScale;
		m_RevertScreenRainSpeed = m_CurrentScreenRainSpeed;
		m_RevertScreenRainTurbulence = m_CurrentScreenRainTurbulence;
	}

	public override void Reset()
	{
		if (m_Material != null)
		{
			m_Material.SetFloat(WeatherShaderConfig.ScreenRain_AmountPropertyId, 0f);
			m_Material.SetFloat(WeatherShaderConfig.ScreenRain_ScalePropertyId, 0f);
		}
		m_MaxScreenRainAmount = 0f;
		m_MaxScreenRainSpeed = 0f;
		RendererFeature_Rain.SetActiveFeature(active: false);
	}
}
