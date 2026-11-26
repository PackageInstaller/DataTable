using System.Collections;
using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class TimelineMainLight : MonoBehaviour
{
	private WeatherSun2Moon sun2Moon;

	private List<Light> otherLights = new List<Light>();

	private Light thislight;

	public bool useTimelineLight;

	private void OnEnable()
	{
		sun2Moon = RealWeather.GetWeatherModuleByGroup<WeatherSun2Moon>(EWeatherGroup.Scene) as WeatherSun2Moon;
		if (sun2Moon != null)
		{
			sun2Moon.m_setting.useTimelineMode = true;
			if (sun2Moon.m_setting.light != null)
			{
				sun2Moon.m_setting.light.enabled = false;
			}
		}
		Light component = GetComponent<Light>();
		if (component != null && component.enabled && component.type == LightType.Directional)
		{
			thislight = component;
		}
		StartCoroutine(DelayedEnable());
	}

	private IEnumerator DelayedEnable()
	{
		yield return null;
		otherLights.Clear();
		gameObject.FindObjectsOfTypeNoAlloc(ref TimelineUtility.timelineLightsCache);
		foreach (Light item in TimelineUtility.timelineLightsCache)
		{
			if (item.enabled && item.type == LightType.Directional && item.gameObject != gameObject)
			{
				Debug.Log("[TimelineMainLight] " + item.name);
				item.enabled = false;
				otherLights.Add(item);
			}
		}
		TimelineUtility.timelineLightsCache.Clear();
	}

	private void LateUpdate()
	{
		WeatherSun2Moon weatherSun2Moon = RealWeather.GetWeatherModuleByGroup<WeatherSun2Moon>(EWeatherGroup.Scene) as WeatherSun2Moon;
		if (sun2Moon != weatherSun2Moon)
		{
			if (sun2Moon != null)
			{
				sun2Moon.m_setting.useTimelineMode = false;
				if (sun2Moon.m_setting.light != null)
				{
					sun2Moon.m_setting.light.enabled = true;
				}
			}
			sun2Moon = weatherSun2Moon;
		}
		if (sun2Moon != null)
		{
			sun2Moon.m_setting.useTimelineMode = true;
			if (sun2Moon.m_setting.light != null)
			{
				sun2Moon.m_setting.light.enabled = false;
			}
		}
		foreach (Light otherLight in otherLights)
		{
			if ((bool)otherLight)
			{
				otherLight.enabled = false;
			}
		}
		if (thislight != null)
		{
			RenderSettings.sun = thislight;
		}
		if (sun2Moon != null && thislight != null && !useTimelineLight)
		{
			thislight.intensity = sun2Moon.m_setting.lightIntensity;
			thislight.color = sun2Moon.m_setting.light.color;
			thislight.shadowStrength = sun2Moon.m_setting.shadowIntensity;
			thislight.shadows = sun2Moon.m_setting.shadow;
		}
	}

	private void OnDisable()
	{
		if (sun2Moon != null)
		{
			sun2Moon.m_setting.useTimelineMode = false;
			if (sun2Moon.m_setting.light != null)
			{
				sun2Moon.m_setting.light.enabled = true;
			}
		}
		RealWeather.MarkWeatherDirty();
		thislight = null;
		StopAllCoroutines();
		foreach (Light otherLight in otherLights)
		{
			if ((bool)otherLight)
			{
				otherLight.enabled = true;
			}
		}
	}
}
