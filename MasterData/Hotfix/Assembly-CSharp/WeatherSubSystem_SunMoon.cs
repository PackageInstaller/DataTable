using System.Collections.Generic;
using UnityEngine;

public class WeatherSubSystem_SunMoon : WeatherSubSystemBase
{
	private Color m_LastSunColor;

	private float m_LastSunHdr;

	private float m_LastSunRadius;

	private float m_LastSunHalo;

	private Color m_LastMoonColor;

	private float m_LastMoonBrightness;

	private float m_LastMoonSize;

	private float m_LastMoonShape;

	private Color m_CurrentSunColor;

	private float m_CurrentSunHdr;

	private float m_CurrentSunRadius;

	private float m_CurrentSunHalo;

	private Color m_CurrentMoonColor;

	private float m_CurrentMoonBrightness;

	private float m_CurrentMoonSize;

	private float m_CurrentMoonShape;

	private int m_CurrentMoonPhase;

	private Texture m_CurrentMoonTex;

	private Color m_TargetSunColor;

	private float m_TargetSunHdr;

	private float m_TargetSunRadius;

	private float m_TargetSunHalo;

	private Color m_TargetMoonColor;

	private float m_TargetMoonBrightness;

	private float m_TargetMoonSize;

	private float m_TargetMoonShape;

	private WeatherComponent_Moon m_MoonComponent;

	public void AttachComponent(WeatherComponent_Moon moonComponent)
	{
		m_MoonComponent = moonComponent;
	}

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.sunMoonSwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.sunMoonSwitch);
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (interpolatePhase > 0f)
		{
			Color a = m_ActiveWeatherAsset.sunColor.Evaluate(startPoint);
			Color b = m_NextWeatherAsset.sunColor.Evaluate(0f);
			m_CurrentSunColor = Color.Lerp(a, b, interpolatePhase);
			float a2 = m_ActiveWeatherAsset.sunIntensityCurve.Evaluate(startPoint);
			float b2 = m_NextWeatherAsset.sunIntensityCurve.Evaluate(0f);
			m_CurrentSunHdr = Mathf.Lerp(a2, b2, interpolatePhase);
			Color a3 = m_ActiveWeatherAsset.moonColor.Evaluate(startPoint);
			Color b3 = m_NextWeatherAsset.moonColor.Evaluate(0f);
			m_CurrentMoonColor = Color.Lerp(a3, b3, interpolatePhase);
			float a4 = m_ActiveWeatherAsset.moonIntensityCurve.Evaluate(startPoint);
			float b4 = m_NextWeatherAsset.moonIntensityCurve.Evaluate(0f);
			m_CurrentMoonBrightness = Mathf.Lerp(a4, b4, interpolatePhase);
			float a5 = m_ActiveWeatherAsset.sunRadiusCurve.Evaluate(startPoint);
			float b5 = m_NextWeatherAsset.sunRadiusCurve.Evaluate(0f);
			m_CurrentSunRadius = Mathf.Lerp(a5, b5, interpolatePhase);
			float a6 = m_ActiveWeatherAsset.sunHaloCurve.Evaluate(startPoint);
			float b6 = m_NextWeatherAsset.sunHaloCurve.Evaluate(0f);
			m_CurrentSunHalo = Mathf.Lerp(a6, b6, interpolatePhase);
			float a7 = m_ActiveWeatherAsset.moonSizeCurve.Evaluate(startPoint);
			float b7 = m_NextWeatherAsset.moonSizeCurve.Evaluate(0f);
			m_CurrentMoonSize = Mathf.Lerp(a7, b7, interpolatePhase);
			float a8 = m_ActiveWeatherAsset.moonShapeCurve.Evaluate(startPoint);
			float b8 = m_NextWeatherAsset.moonShapeCurve.Evaluate(0f);
			m_CurrentMoonShape = Mathf.Lerp(a8, b8, interpolatePhase);
		}
		else
		{
			m_CurrentSunColor = m_ActiveWeatherAsset.sunColor.Evaluate(dayPercent);
			m_CurrentSunHdr = m_ActiveWeatherAsset.sunIntensityCurve.Evaluate(dayPercent);
			m_CurrentSunRadius = m_ActiveWeatherAsset.sunRadiusCurve.Evaluate(dayPercent);
			m_CurrentSunHalo = m_ActiveWeatherAsset.sunHaloCurve.Evaluate(dayPercent);
			m_CurrentMoonSize = m_ActiveWeatherAsset.moonSizeCurve.Evaluate(dayPercent);
			m_CurrentMoonShape = m_ActiveWeatherAsset.moonShapeCurve.Evaluate(dayPercent);
			m_CurrentMoonColor = m_ActiveWeatherAsset.moonColor.Evaluate(dayPercent);
			m_CurrentMoonBrightness = m_ActiveWeatherAsset.moonIntensityCurve.Evaluate(dayPercent);
		}
		List<Texture> moonTextureList = m_ActiveWeatherAsset.moonTextureList;
		if (moonTextureList.Count > 0)
		{
			m_CurrentMoonPhase = Mathf.RoundToInt(m_ActiveWeatherAsset.moonPhase.Evaluate(dayPercent));
			if (m_CurrentMoonPhase < 0 || m_CurrentMoonPhase >= moonTextureList.Count)
			{
				m_CurrentMoonPhase %= moonTextureList.Count;
			}
			m_CurrentMoonTex = moonTextureList.get_Item(m_CurrentMoonPhase);
		}
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentSunColor = m_CurrentWeatherNode.sunColor;
			m_CurrentSunHdr = m_CurrentWeatherNode.sunIntensity;
			m_CurrentSunRadius = m_CurrentWeatherNode.sunRadius;
			m_CurrentSunHalo = m_CurrentWeatherNode.sunHalo;
			m_CurrentMoonColor = m_CurrentWeatherNode.moonColor;
			m_CurrentMoonBrightness = m_CurrentWeatherNode.moonIntensity;
			m_CurrentMoonSize = m_CurrentWeatherNode.moonSize;
			m_CurrentMoonShape = m_CurrentWeatherNode.moonShape;
		}
		else
		{
			m_CurrentSunColor = Color.Lerp(m_PreviousWeatherNode.sunColor, m_CurrentWeatherNode.sunColor, percent);
			m_CurrentSunHdr = Mathf.Lerp(m_PreviousWeatherNode.sunIntensity, m_CurrentWeatherNode.sunIntensity, percent);
			m_CurrentSunRadius = Mathf.Lerp(m_PreviousWeatherNode.sunRadius, m_CurrentWeatherNode.sunRadius, percent);
			m_CurrentSunHalo = Mathf.Lerp(m_PreviousWeatherNode.sunHalo, m_CurrentWeatherNode.sunHalo, percent);
			m_CurrentMoonColor = Color.Lerp(m_PreviousWeatherNode.moonColor, m_CurrentWeatherNode.moonColor, percent);
			m_CurrentMoonBrightness = Mathf.Lerp(m_PreviousWeatherNode.moonIntensity, m_CurrentWeatherNode.moonIntensity, percent);
			m_CurrentMoonSize = Mathf.Lerp(m_PreviousWeatherNode.moonSize, m_CurrentWeatherNode.moonSize, percent);
			m_CurrentMoonShape = Mathf.Lerp(m_PreviousWeatherNode.moonShape, m_CurrentWeatherNode.moonShape, percent);
		}
		m_CurrentMoonTex = m_CurrentWeatherNode.moonTexture;
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastSunColor = m_CurrentSunColor;
		m_LastSunHdr = m_CurrentSunHdr;
		m_LastSunRadius = m_CurrentSunRadius;
		m_LastSunHalo = m_CurrentSunHalo;
		m_LastMoonColor = m_CurrentMoonColor;
		m_LastMoonBrightness = m_CurrentMoonBrightness;
		m_LastMoonSize = m_CurrentMoonSize;
		m_LastMoonShape = m_CurrentMoonShape;
	}

	protected override void executeOutOfControl()
	{
		if (m_Material != null)
		{
			Color hDRColor = WeatherUtils.GetHDRColor(m_CurrentSunColor, m_CurrentSunHdr);
			m_Material.SetColor(WeatherShaderConfig.Skybox_SunColorPropertyId, hDRColor);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_SunRadiusPropertyId, m_CurrentSunRadius);
			m_Material.SetFloat(WeatherShaderConfig.Skybox_HaloPropertyId, m_CurrentSunHalo);
		}
		Material weatherMaterial = m_WeatherMgr.GetWeatherMaterial(WeatherMaterialType.Moon);
		if (weatherMaterial != null)
		{
			if (m_CurrentMoonTex != null)
			{
				weatherMaterial.SetTexture(WeatherShaderConfig.Skybox_MoonTexturePropertyId, m_CurrentMoonTex);
			}
			weatherMaterial.SetColor(WeatherShaderConfig.Skybox_MoonColorPropertyId, m_CurrentMoonColor);
			weatherMaterial.SetFloat(WeatherShaderConfig.Skybox_MoonBrightnessPropertyId, m_CurrentMoonBrightness);
		}
		if (m_MoonComponent != null)
		{
			m_MoonComponent.SetMoonSize(m_CurrentMoonSize);
		}
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentSunColor = Color.Lerp(m_LastSunColor, m_TargetSunColor, percent);
		m_CurrentSunHdr = Mathf.Lerp(m_LastSunHdr, m_TargetSunHdr, percent);
		m_CurrentSunRadius = Mathf.Lerp(m_LastSunRadius, m_TargetSunRadius, percent);
		m_CurrentSunHalo = Mathf.Lerp(m_LastSunHalo, m_TargetSunHalo, percent);
		m_CurrentMoonColor = Color.Lerp(m_LastMoonColor, m_TargetMoonColor, percent);
		m_CurrentMoonBrightness = Mathf.Lerp(m_LastMoonBrightness, m_TargetMoonBrightness, percent);
		m_CurrentMoonSize = Mathf.Lerp(m_LastMoonSize, m_TargetMoonSize, percent);
		m_CurrentMoonShape = Mathf.Lerp(m_LastMoonShape, m_TargetMoonShape, percent);
	}
}
