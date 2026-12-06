using System;
using System.Collections.Generic;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class WeatherFxSettings
{
	public List<WeatherFxItemSettings> fxItems = new List<WeatherFxItemSettings>();

	public List<WeatherFxItemSettings> indoorFxItems = new List<WeatherFxItemSettings>();

	public List<WeatherFxParticleLightOverride> particleLightOverrides = new List<WeatherFxParticleLightOverride>();

	[HideInInspector]
	public GameObject fxPrefab;

	[HideInInspector]
	[Range(0f, 1f)]
	public float rainAmount;

	[HideInInspector]
	[Range(0f, 1f)]
	public float snowAmount;

	[Range(0f, 1f)]
	[HideInInspector]
	public float wetness;

	[Range(0f, 1f)]
	[HideInInspector]
	public float windStrength;

	public void IDAPAECMMPG(int CCFNJIAIHMB)
	{
		if (particleLightOverrides == null)
		{
			particleLightOverrides = new List<WeatherFxParticleLightOverride>();
		}
		while (particleLightOverrides.Count < CCFNJIAIHMB)
		{
			particleLightOverrides.Add(new WeatherFxParticleLightOverride());
		}
		while (particleLightOverrides.Count > CCFNJIAIHMB)
		{
			particleLightOverrides.RemoveAt(particleLightOverrides.Count - 1);
		}
	}

	private void JDKNOJMMMHO()
	{
		fxPrefab = null;
		rainAmount = 0f;
		snowAmount = 0f;
		wetness = 0f;
		windStrength = 0f;
	}

	public void FEDFGGNNPLL()
	{
		if (fxItems == null)
		{
			fxItems = new List<WeatherFxItemSettings>();
		}
		if (fxPrefab == null)
		{
			return;
		}
		for (int i = 0; i < fxItems.Count; i++)
		{
			WeatherFxItemSettings weatherFxItemSettings = fxItems.get_Item(i);
			if (weatherFxItemSettings != null && weatherFxItemSettings.fxPrefab == fxPrefab)
			{
				JDKNOJMMMHO();
				return;
			}
		}
		WeatherFxItemSettings weatherFxItemSettings2 = new WeatherFxItemSettings();
		weatherFxItemSettings2.displayName = fxPrefab.name;
		weatherFxItemSettings2.bindingType = DNKEGLJECOH.Camera;
		weatherFxItemSettings2.controlMode = ODLALBFEFEO.Alpha;
		weatherFxItemSettings2.fxPrefab = fxPrefab;
		weatherFxItemSettings2.intensity = Mathf.Clamp01(Mathf.Max(rainAmount, snowAmount, windStrength));
		if (weatherFxItemSettings2.intensity <= 0f)
		{
			weatherFxItemSettings2.intensity = 1f;
		}
		fxItems.Add(weatherFxItemSettings2);
		JDKNOJMMMHO();
	}
}
