using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class WeatherMaterialOverride
{
	public Color albedoColor = Color.white;

	[Min(0f)]
	public float albedoIntensity = 1f;

	public Color emissionColor = Color.black;

	[Min(0f)]
	public float emissionIntensity = 1f;
}
