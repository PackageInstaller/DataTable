using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class GrassSettings
{
	[Range(0f, 2f)]
	public float BakedLightStrength = 0.15f;

	[Range(0f, 1f)]
	public float BakedLightSaturation = 1f;

	[Range(0f, 2f)]
	public float ShadowBoost;

	[Range(0f, 1f)]
	public float ShadowBoostColorInfluence;

	[Range(0f, 1f)]
	public float LowFreqAlbedoBlend;

	[Range(0f, 2f)]
	public float ContactAOStrength = 1f;
}
