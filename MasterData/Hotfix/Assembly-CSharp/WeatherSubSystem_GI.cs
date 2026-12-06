using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WeatherSubSystem_GI : WeatherSubSystemBase
{
	private List<Light> m_AdditiveLights = new List<Light>();

	private List<float> m_LightsIntensity = new List<float>();

	private WeatherLightingType m_CurrentLightingType;

	private SphericalHarmonicsL2[] m_PreviousSH;

	private SphericalHarmonicsL2[] m_CurrentSH;

	private float m_GILightTransitionTimer;

	private bool m_GILightTransitionStatus;

	private float m_GILightTransitionStartTime;

	private float m_GIFadeTime = 5f;

	private float m_GIShowTime = 5f;

	private float m_GIPauseTime = 1f;

	private float m_MinGILimit = 0.04f;

	private WeatherLightingType m_CacheLightType;

	private float m_LastLightIntensity;

	private float m_LastEmissionIntensity;

	private float m_LastGIIntensity;

	private float m_LastGIColorContorl;

	private Color m_LastGIColor;

	private float m_CurrentLightIntensity;

	private float m_CurrentEmissionIntensity;

	private float m_CurrentGIIntensity;

	private float m_CurrentGIColorContorl;

	private Color m_CurrentGIColor;

	private float m_TargetLightIntensity;

	private float m_TargetEmissionIntensity;

	private float m_TargetGIIntensity;

	private float m_TargetGIColorContorl;

	private Color m_TargetGIColor;

	protected override void checkSubSystem()
	{
		if (m_WeatherMgr.IsRealTimeWeather())
		{
			if ((bool)m_ActiveWeatherAsset)
			{
				base.enableSubSystem(m_ActiveWeatherAsset.GISwitch);
			}
		}
		else if ((bool)m_CurrentWeatherNode)
		{
			base.enableSubSystem(m_CurrentWeatherNode.GISwitch);
		}
	}

	public override void Init(WeatherMgr weatherMgr, Material mat)
	{
		base.Init(weatherMgr, mat);
		findAllLights();
	}

	private void findAllLights()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("NightLights");
		if (gameObject != null)
		{
			Light[] componentsInChildren = gameObject.GetComponentsInChildren<Light>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].enabled)
				{
					m_AdditiveLights.Add(componentsInChildren[i]);
					m_LightsIntensity.Add(componentsInChildren[i].intensity);
				}
			}
		}
		else
		{
			m_AdditiveLights.Clear();
			m_LightsIntensity.Clear();
		}
	}

	protected override void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
		m_CurrentLightIntensity = m_ActiveWeatherAsset.nightLightIntensity.Evaluate(dayPercent);
		m_CurrentEmissionIntensity = m_ActiveWeatherAsset.nightEmissionIntensity.Evaluate(dayPercent);
		m_CurrentGIIntensity = m_ActiveWeatherAsset.globalGIIntensity.Evaluate(dayPercent);
		m_CurrentGIColorContorl = m_ActiveWeatherAsset.globalGIColorControl.Evaluate(dayPercent);
		m_CurrentGIColor = m_ActiveWeatherAsset.globalGIColor.Evaluate(dayPercent);
	}

	protected override void setWeatherNodeParam(float percent)
	{
		if (percent >= 1f || percent <= 0f)
		{
			m_CurrentLightIntensity = m_CurrentWeatherNode.nightLightIntensity;
			m_CurrentEmissionIntensity = m_CurrentWeatherNode.nightEmissionIntensity;
			m_CurrentGIIntensity = m_CurrentWeatherNode.globalGIIntensity;
			m_CurrentGIColorContorl = (m_CurrentWeatherNode.globalGIColorControl ? 1 : 0);
			m_CurrentGIColor = m_CurrentWeatherNode.globalGIColor;
			return;
		}
		m_CurrentLightIntensity = Mathf.Lerp(m_PreviousWeatherNode.nightLightIntensity, m_CurrentWeatherNode.nightLightIntensity, percent);
		m_CurrentEmissionIntensity = Mathf.Lerp(m_PreviousWeatherNode.nightEmissionIntensity, m_CurrentWeatherNode.nightEmissionIntensity, percent);
		m_CurrentGIIntensity = Mathf.Lerp(m_PreviousWeatherNode.globalGIIntensity, m_CurrentWeatherNode.globalGIIntensity, percent);
		if (percent > 0.5f)
		{
			m_CurrentGIColorContorl = (m_CurrentWeatherNode.globalGIColorControl ? 1 : 0);
		}
		else
		{
			m_CurrentGIColorContorl = (m_PreviousWeatherNode.globalGIColorControl ? 1 : 0);
		}
		m_CurrentGIColor = Color.Lerp(m_PreviousWeatherNode.globalGIColor, m_CurrentWeatherNode.globalGIColor, percent);
	}

	protected override void recordLastData(bool resetData = false)
	{
		base.recordLastData(resetData);
		m_LastGIIntensity = m_CurrentGIIntensity;
		m_LastGIColor = m_CurrentGIColor;
		m_LastLightIntensity = m_CurrentLightIntensity;
		m_LastGIColorContorl = m_CurrentGIColorContorl;
		m_LastEmissionIntensity = m_CurrentEmissionIntensity;
	}

	protected override void executeOutOfControl()
	{
		if (!m_GILightTransitionStatus)
		{
			conditionExecute();
		}
	}

	private void conditionExecute(float giIntensity = 0f, float lightIntenisty = 0f)
	{
		if (m_GILightTransitionStatus)
		{
			giIntensity = Mathf.Clamp(giIntensity, 0f, 1f);
			giIntensity = Mathf.Max(giIntensity, m_MinGILimit);
			lightIntenisty = Mathf.Clamp(lightIntenisty, 0f, 1f);
			Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_GIFactorPropertyId, 1f - giIntensity);
			Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_EmissionFadePropertyId, 1f - lightIntenisty);
			Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_GIColorControlPropertyId, 0f);
			for (int i = 0; i < m_AdditiveLights.Count; i++)
			{
				float num = m_LightsIntensity.get_Item(i) * lightIntenisty;
				m_AdditiveLights.get_Item(i).intensity = num;
				m_AdditiveLights.get_Item(i).enabled = num > 0.1f;
			}
			return;
		}
		giIntensity = Mathf.Clamp(m_CurrentGIIntensity, 0f, 1f);
		giIntensity = Mathf.Max(giIntensity, m_MinGILimit);
		lightIntenisty = Mathf.Clamp(m_CurrentLightIntensity, 0f, 1f);
		Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_GIFactorPropertyId, 1f - giIntensity);
		Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_EmissionFadePropertyId, 1f - m_CurrentEmissionIntensity);
		Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_GIColorControlPropertyId, m_CurrentGIColorContorl);
		Shader.SetGlobalColor(WeatherShaderConfig.DayNight_GIColorPropertyId, m_CurrentGIColor);
		for (int j = 0; j < m_AdditiveLights.Count; j++)
		{
			float num2 = m_LightsIntensity.get_Item(j) * lightIntenisty;
			m_AdditiveLights.get_Item(j).intensity = num2;
			m_AdditiveLights.get_Item(j).enabled = num2 > 0.1f;
		}
	}

	private void setTransitionTarget(float lightIntensity, float emissionIntensity, float giFactor, Color giColor, bool colorControl = false)
	{
		m_TargetGIIntensity = giFactor;
		m_TargetLightIntensity = lightIntensity;
		m_TargetEmissionIntensity = emissionIntensity;
		m_TargetGIColorContorl = (colorControl ? 1 : 0);
		m_TargetGIColor = giColor;
	}

	protected override void setTransitionParam(float percent)
	{
		m_CurrentLightIntensity = Mathf.Lerp(m_LastLightIntensity, m_TargetLightIntensity, percent);
		m_CurrentEmissionIntensity = Mathf.Lerp(m_LastEmissionIntensity, m_TargetEmissionIntensity, percent);
		m_CurrentGIIntensity = Mathf.Lerp(m_LastGIIntensity, m_TargetGIIntensity, percent);
		m_CurrentGIColorContorl = Mathf.Lerp(m_LastGIColorContorl, m_TargetGIColorContorl, percent);
		m_CurrentGIColor = Color.Lerp(m_LastGIColor, m_TargetGIColor, percent);
	}

	public override void TickSubSystem(float dTime)
	{
		checkSubSystem();
		if (m_SubSystemActive)
		{
			if (m_GILightTransitionStatus)
			{
				transitionGILighting(dTime);
			}
			else
			{
				normalTick(dTime);
			}
		}
	}

	public override void Reset()
	{
		Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_GIFactorPropertyId, 0f);
		Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_EmissionFadePropertyId, 0f);
		Shader.SetGlobalFloat(WeatherShaderConfig.DayNight_GIColorControlPropertyId, 0f);
	}

	public void SetGIParam(float startTimer, WeatherLightingType lightingType)
	{
		bool flag = m_WeatherMgr.IsRealTimeWeather();
		m_GILightTransitionStartTime = startTimer;
		m_GIFadeTime = (flag ? m_ActiveWeatherAsset.giFadeTime : m_CurrentWeatherNode.giFadeTime);
		m_GIPauseTime = (flag ? m_ActiveWeatherAsset.giPauseTime : m_CurrentWeatherNode.giPauseTime);
		m_GIShowTime = (flag ? m_ActiveWeatherAsset.giShowTime : m_CurrentWeatherNode.giShowTime);
		m_MinGILimit = (flag ? m_ActiveWeatherAsset.giMinLimit : m_CurrentWeatherNode.giMinLimit);
		m_CacheLightType = lightingType;
		m_GILightTransitionStatus = true;
	}

	public bool GetGITransitionStatus()
	{
		return m_GILightTransitionStatus;
	}

	public void ChangeLightingType(WeatherLightingType lightingType, Texture2D[] lightColorMaps, Texture2D[] lightDirMaps, GIBakeProbeSH probeSH)
	{
		if (!m_WeatherMgr.IsRealTimeWeather() || lightingType != m_CurrentLightingType)
		{
			bool flag = lightingType == WeatherLightingType.None;
			flag = true;
			m_CurrentLightingType = lightingType;
			updateLightingMap(lightColorMaps, lightDirMaps);
			setLightProbeData(probeSH, flag);
		}
	}

	private void updateLightingMap(Texture2D[] lightColorMaps, Texture2D[] lightDirMaps)
	{
		if (lightColorMaps != null)
		{
			int num = lightColorMaps.Length;
			LightmapData[] array = new LightmapData[num];
			for (int i = 0; i < num; i++)
			{
				LightmapData lightmapData = new LightmapData();
				lightmapData.lightmapColor = lightColorMaps[i];
				array[i] = lightmapData;
			}
			LightmapSettings.lightmaps = array;
		}
	}

	private void setLightProbeData(GIBakeProbeSH probeSH, bool initProbe = false)
	{
		if (!initProbe)
		{
			return;
		}
		if (m_PreviousSH != null && m_CurrentSH != null)
		{
			SphericalHarmonicsL2[] currentSH = m_CurrentSH;
			m_CurrentSH = m_PreviousSH;
			LightmapSettings.lightProbes.bakedProbes = m_CurrentSH;
			m_PreviousSH = currentSH;
			return;
		}
		if (m_CurrentSH != null)
		{
			m_PreviousSH = m_CurrentSH;
		}
		if (probeSH != null)
		{
			float[] shData = probeSH.shData;
			int num = shData.Length / 27;
			m_CurrentSH = new SphericalHarmonicsL2[num];
			for (int i = 0; i < shData.Length; i++)
			{
				int num2 = i / 27;
				int num3 = i % 27;
				int rgb = num3 / 9;
				int coefficient = num3 % 9;
				m_CurrentSH[num2].set_Item(rgb, coefficient, shData[i]);
			}
			LightmapSettings.lightProbes.bakedProbes = m_CurrentSH;
		}
	}

	private void transitionGILighting(float dt)
	{
		if (!m_GILightTransitionStatus)
		{
			return;
		}
		float num;
		if (m_WeatherMgr.IsDebugWeatherMode())
		{
			num = m_WeatherMgr.GetDebugTargetTimer() - m_GILightTransitionStartTime;
		}
		else
		{
			m_GILightTransitionTimer += dt;
			num = m_GILightTransitionTimer;
		}
		float num2 = 0f;
		float num3 = 0f;
		if (num <= m_GIFadeTime)
		{
			float a = num / m_GIFadeTime;
			a = Mathf.Min(a, 1f - m_MinGILimit);
			num2 = 1f - a;
			num3 = ((m_CacheLightType == WeatherLightingType.Day) ? num2 : 0f);
			conditionExecute(num2, num3);
		}
		else if (num > m_GIFadeTime && num <= m_GIFadeTime + m_GIPauseTime)
		{
			conditionExecute();
		}
		else if (num > m_GIFadeTime + m_GIPauseTime && num <= m_GIFadeTime + m_GIPauseTime + m_GIShowTime)
		{
			if (m_WeatherMgr.IsRealTimeWeather())
			{
				if (m_CurrentLightingType != m_CacheLightType)
				{
					changeWeatherLightingType(m_CacheLightType, m_ActiveWeatherAsset.giConfigName);
				}
			}
			else
			{
				WeatherHelper.DirectChangeWeatherLightingType(m_CurrentWeatherNode.giConfigName);
			}
			float a2 = 1f - (num - m_GIFadeTime - m_GIPauseTime) / m_GIShowTime;
			a2 = Mathf.Min(a2, 1f - m_MinGILimit);
			num2 = 1f - a2;
			num3 = ((m_CacheLightType == WeatherLightingType.Day) ? 0f : num2);
			Shader.SetGlobalColor(WeatherShaderConfig.DayNight_GIColorPropertyId, Color.white);
			conditionExecute(num2, num3);
		}
		else if (num > m_GIFadeTime + m_GIPauseTime + m_GIShowTime)
		{
			num2 = 1f;
			num3 = ((m_CacheLightType != WeatherLightingType.Day) ? 1 : 0);
			conditionExecute(num2, num3);
			m_GILightTransitionStatus = false;
			m_GILightTransitionTimer = 0f;
		}
	}

	private void changeWeatherLightingType(WeatherLightingType wlt, string configName = "")
	{
		WeatherHelper.ChangeWeatherLightingType(wlt, configName);
	}
}
