using UnityEngine;

public class WeatherSubSystem_WaterObject : WeatherSubSystemBase
{
	private float m_LastGlobalWaterIntensity;

	private float m_LastTotalSmoothness;

	private float m_LastWaterRange;

	private float m_LastWaterPower;

	private float m_LastWaterNormalScale;

	private float m_LastRippleTiling;

	private float m_LastWaterColorSensitivity;

	private float m_LastTerrainFeater;

	private Color m_LastTerrainWaterColor;

	private float m_CurrentGlobalWaterIntensity;

	private float m_CurrentTotalSmoothness;

	private float m_CurrentWaterRange;

	private float m_CurrentWaterPower;

	private float m_CurrentWaterNormalScale;

	private float m_CurrentRippleTiling;

	private float m_CurrentWaterColorSensitivity;

	private float m_CurrentTerrainFeater;

	private Color m_CurrentTerrainWaterColor;

	private bool m_CurrentObjectWaterToggle;

	private float m_TargetGlobalWaterIntensity;

	private float m_TargetTotalSmoothness;

	private float m_TargetWaterRange;

	private float m_TargetWaterPower;

	private float m_TargetWaterNormalScale;

	private float m_TargetRippleTiling;

	private float m_TargetWaterColorSensitivity;

	private float m_TargetTerrainFeater;

	private Color m_TargetTerrainWaterColor;

	private float m_RevertGlobalWaterIntensity;

	private float m_RevertTotalSmoothness;

	private float m_RevertRippleTiling;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.objectWaterSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.objectWaterSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			float a = m_ActiveWeatherAsset.waterRangeCurve.Evaluate(startPoint);
			float b = m_NextWeatherAsset.waterRangeCurve.Evaluate(0f);
			m_CurrentWaterRange = Mathf.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.waterPowerCurve.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.waterPowerCurve.Evaluate(0f);
			m_CurrentWaterPower = Mathf.Lerp(a2, b2, interpolatePhase);
			float a3 = m_ActiveWeatherAsset.waterNormalScaleCurve.Evaluate(startPoint);
			float b3 = m_NextWeatherAsset.waterNormalScaleCurve.Evaluate(0f);
			m_CurrentWaterNormalScale = Mathf.Lerp(a3, b3, interpolatePhase);
			float a4 = m_ActiveWeatherAsset.totalSmoothnessFactor.Evaluate(startPoint);
			float b4 = m_NextWeatherAsset.totalSmoothnessFactor.Evaluate(0f);
			m_CurrentTotalSmoothness = Mathf.Lerp(a4, b4, interpolatePhase);
			if (canUpdateControlProperty())
			{
				float a5 = m_ActiveWeatherAsset.globalRainIntensity.Evaluate(startPoint);
				float b5 = m_NextWeatherAsset.globalRainIntensity.Evaluate(0f);
				m_CurrentGlobalWaterIntensity = Mathf.Lerp(a5, b5, interpolatePhase);
				float a6 = m_ActiveWeatherAsset.rippleTilingCurve.Evaluate(startPoint);
				float b6 = m_NextWeatherAsset.rippleTilingCurve.Evaluate(0f);
				m_CurrentRippleTiling = Mathf.Lerp(a6, b6, interpolatePhase);
			}
			float a7 = m_ActiveWeatherAsset.waterColorSensitivityCurve.Evaluate(startPoint);
			float b7 = m_NextWeatherAsset.waterColorSensitivityCurve.Evaluate(0f);
			m_CurrentWaterColorSensitivity = Mathf.Lerp(a7, b7, interpolatePhase);
			float a8 = m_ActiveWeatherAsset.waterFeaterCurve.Evaluate(startPoint);
			float b8 = m_NextWeatherAsset.waterFeaterCurve.Evaluate(0f);
			m_CurrentTerrainFeater = Mathf.Lerp(a8, b8, interpolatePhase);
			Color a9 = m_ActiveWeatherAsset.waterColorGradient.Evaluate(startPoint);
			Color b9 = m_NextWeatherAsset.waterColorGradient.Evaluate(0f);
			m_CurrentTerrainWaterColor = Color.Lerp(a9, b9, interpolatePhase);
		}
		else
		{
			m_CurrentTotalSmoothness = m_ActiveWeatherAsset.totalSmoothnessFactor.Evaluate(dayPercent);
			m_CurrentWaterRange = m_ActiveWeatherAsset.waterRangeCurve.Evaluate(dayPercent);
			m_CurrentWaterPower = m_ActiveWeatherAsset.waterPowerCurve.Evaluate(dayPercent);
			m_CurrentWaterNormalScale = m_ActiveWeatherAsset.waterNormalScaleCurve.Evaluate(dayPercent);
			m_CurrentWaterColorSensitivity = m_ActiveWeatherAsset.waterColorSensitivityCurve.Evaluate(dayPercent);
			m_CurrentTerrainFeater = m_ActiveWeatherAsset.waterFeaterCurve.Evaluate(dayPercent);
			m_CurrentTerrainWaterColor = m_ActiveWeatherAsset.waterColorGradient.Evaluate(dayPercent);
			if (canUpdateControlProperty())
			{
				m_CurrentGlobalWaterIntensity = m_ActiveWeatherAsset.globalRainIntensity.Evaluate(dayPercent);
				m_CurrentRippleTiling = m_ActiveWeatherAsset.rippleTilingCurve.Evaluate(dayPercent);
			}
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentTotalSmoothness = m_CurrentWeatherNode.totalSmoothnessFactor;
			m_CurrentWaterRange = m_CurrentWeatherNode.waterRange;
			m_CurrentWaterPower = m_CurrentWeatherNode.waterPower;
			m_CurrentWaterNormalScale = m_CurrentWeatherNode.waterNormalScale;
			m_CurrentWaterColorSensitivity = m_CurrentWeatherNode.waterColorSensitivity;
			m_CurrentTerrainFeater = m_CurrentWeatherNode.waterFeater;
			m_CurrentTerrainWaterColor = m_CurrentWeatherNode.waterColor;
			m_CurrentObjectWaterToggle = m_CurrentWeatherNode.objectRainToggle;
			if (canUpdateControlProperty())
			{
				m_CurrentGlobalWaterIntensity = m_CurrentWeatherNode.globalRainIntensity;
				m_CurrentRippleTiling = m_CurrentWeatherNode.rippleTiling;
			}
		}
		else
		{
			m_CurrentTotalSmoothness = Mathf.Lerp(m_PreviousWeatherNode.totalSmoothnessFactor, m_CurrentWeatherNode.totalSmoothnessFactor, percent);
			m_CurrentWaterRange = Mathf.Lerp(m_PreviousWeatherNode.waterRange, m_CurrentWeatherNode.waterRange, percent);
			m_CurrentWaterPower = Mathf.Lerp(m_PreviousWeatherNode.waterPower, m_CurrentWeatherNode.waterPower, percent);
			m_CurrentWaterNormalScale = Mathf.Lerp(m_PreviousWeatherNode.waterNormalScale, m_CurrentWeatherNode.waterNormalScale, percent);
			m_CurrentWaterColorSensitivity = Mathf.Lerp(m_PreviousWeatherNode.waterColorSensitivity, m_CurrentWeatherNode.waterColorSensitivity, percent);
			m_CurrentTerrainFeater = Mathf.Lerp(m_PreviousWeatherNode.waterFeater, m_CurrentWeatherNode.waterFeater, percent);
			m_CurrentTerrainWaterColor = Color.Lerp(m_PreviousWeatherNode.waterColor, m_CurrentWeatherNode.waterColor, percent);
			m_CurrentObjectWaterToggle = ((percent > 0.95f) ? m_CurrentWeatherNode.objectRainToggle : m_PreviousWeatherNode.objectRainToggle);
			if (canUpdateControlProperty())
			{
				m_CurrentGlobalWaterIntensity = Mathf.Lerp(m_PreviousWeatherNode.globalRainIntensity, m_CurrentWeatherNode.globalRainIntensity, percent);
				m_CurrentRippleTiling = Mathf.Lerp(m_PreviousWeatherNode.rippleTiling, m_CurrentWeatherNode.rippleTiling, percent);
			}
		}
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		if (resetData)
		{
			m_LastGlobalWaterIntensity = 0f;
			m_LastRippleTiling = 0f;
			m_LastTotalSmoothness = 0f;
		}
		else
		{
			m_LastGlobalWaterIntensity = m_CurrentGlobalWaterIntensity;
			m_LastTotalSmoothness = m_CurrentTotalSmoothness;
			m_LastRippleTiling = m_CurrentRippleTiling;
		}
		m_LastWaterRange = m_CurrentWaterRange;
		m_LastWaterPower = m_CurrentWaterPower;
		m_LastWaterNormalScale = m_CurrentWaterNormalScale;
		m_LastWaterColorSensitivity = m_CurrentWaterColorSensitivity;
		m_LastTerrainFeater = m_CurrentTerrainFeater;
		m_LastTerrainWaterColor = m_CurrentTerrainWaterColor;
	}

	protected override void executeOutOfControl()
	{
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_RoughnessWaterPropertyId, m_CurrentWaterRange);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_RoughnessWaterPowerPropertyId, m_CurrentWaterPower);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_NormalScalePropertyId, m_CurrentWaterNormalScale);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_WaterColorSensitivityPropertyId, m_CurrentWaterColorSensitivity);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_TerrainFeaterPropertyId, m_CurrentTerrainFeater);
		Shader.SetGlobalColor(WeatherShaderConfig.Rain_TerrainWaterColorPropertyId, m_CurrentTerrainWaterColor);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_ControlFactorPropertyId, 1f);
	}

	protected override void executeInControl()
	{
		base.executeInControl();
		float value = Mathf.Clamp01(1f - m_CurrentGlobalWaterIntensity);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_WaterHeightPropertyId, value);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_TotalSmoothnessPropertyId, m_CurrentTotalSmoothness);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_RippleTilingPropertyId, m_CurrentRippleTiling);
		if (m_CurrentGlobalWaterIntensity > 0f)
		{
			Shader.EnableKeyword("_RAIN_ON");
			if (m_CurrentObjectWaterToggle)
			{
				Shader.EnableKeyword("_OBJECT_RAIN_ON");
			}
			else
			{
				Shader.DisableKeyword("_OBJECT_RAIN_ON");
			}
		}
		else
		{
			Shader.DisableKeyword("_RAIN_ON");
			Shader.DisableKeyword("_OBJECT_RAIN_ON");
		}
	}

	public override void SetTotalTransitionFactor(float factor, float transitionInterval = 3f, bool resetCurrentData = false)
	{
		base.SetTotalTransitionFactor(factor, transitionInterval, resetCurrentData);
		WeatherMinMaxParam weatherClampConfig = m_WeatherMgr.GetWeatherClampConfig();
		if (weatherClampConfig != null)
		{
			float globalIntensity = weatherClampConfig.waterObjectIntensityClampCurve.Evaluate(factor);
			float rippleTiling = weatherClampConfig.waterRippleTilingClampCurve.Evaluate(factor);
			float totalSmoothness = weatherClampConfig.totalSmoothnessClampCurve.Evaluate(factor);
			setTransitionTarget(globalIntensity, totalSmoothness, rippleTiling);
		}
	}

	private void setTransitionTarget(float globalIntensity, float totalSmoothness, float rippleTiling)
	{
		m_TargetGlobalWaterIntensity = globalIntensity;
		m_TargetTotalSmoothness = totalSmoothness;
		m_TargetRippleTiling = rippleTiling;
		m_TargetWaterRange = m_CurrentWaterRange;
		m_TargetWaterPower = m_CurrentWaterPower;
		m_TargetWaterNormalScale = m_CurrentWaterNormalScale;
		m_TargetWaterColorSensitivity = m_CurrentWaterColorSensitivity;
		m_TargetTerrainFeater = m_CurrentTerrainFeater;
		m_TargetTerrainWaterColor = m_CurrentTerrainWaterColor;
	}

	public void SetTransitionTarget(float globalIntensity, float waterRange, float waterPower, float normalScale, float colorSensitivity, float terrainFeater, Color terrainWaterColor)
	{
		m_TargetGlobalWaterIntensity = globalIntensity;
		m_TargetWaterRange = waterRange;
		m_TargetWaterPower = waterPower;
		m_TargetWaterNormalScale = normalScale;
		m_TargetWaterColorSensitivity = colorSensitivity;
		m_TargetTerrainFeater = terrainFeater;
		m_TargetTerrainWaterColor = terrainWaterColor;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentTotalSmoothness = Mathf.Lerp(m_LastTotalSmoothness, m_TargetTotalSmoothness, percent);
		m_CurrentGlobalWaterIntensity = Mathf.Lerp(m_LastGlobalWaterIntensity, m_TargetGlobalWaterIntensity, percent);
		m_CurrentWaterRange = Mathf.Lerp(m_LastWaterRange, m_TargetWaterRange, percent);
		m_CurrentWaterPower = Mathf.Lerp(m_LastWaterPower, m_TargetWaterPower, percent);
		m_CurrentWaterNormalScale = Mathf.Lerp(m_LastWaterNormalScale, m_TargetWaterNormalScale, percent);
		m_CurrentRippleTiling = ((percent >= 1f) ? m_TargetRippleTiling : m_LastRippleTiling);
		m_CurrentWaterColorSensitivity = Mathf.Lerp(m_LastWaterColorSensitivity, m_TargetWaterColorSensitivity, percent);
		m_CurrentTerrainFeater = Mathf.Lerp(m_LastTerrainFeater, m_TargetTerrainFeater, percent);
		m_CurrentTerrainWaterColor = Color.Lerp(m_LastTerrainWaterColor, m_TargetTerrainWaterColor, percent);
	}

	protected override void setRevertTargetParam()
	{
		base.setRevertTargetParam();
		m_TargetGlobalWaterIntensity = m_RevertGlobalWaterIntensity;
		m_TargetTotalSmoothness = m_RevertTotalSmoothness;
		m_TargetRippleTiling = m_RevertRippleTiling;
	}

	protected override void recordRevertData()
	{
		base.recordRevertData();
		m_RevertGlobalWaterIntensity = m_CurrentGlobalWaterIntensity;
		m_RevertTotalSmoothness = m_CurrentTotalSmoothness;
		m_RevertRippleTiling = m_CurrentRippleTiling;
	}

	public override void Reset()
	{
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_ControlFactorPropertyId, 0f);
		Shader.SetGlobalFloat(WeatherShaderConfig.Rain_WaterHeightPropertyId, 0f);
	}
}
