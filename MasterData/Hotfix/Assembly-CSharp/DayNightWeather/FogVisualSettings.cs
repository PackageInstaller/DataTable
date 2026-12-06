using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class FogVisualSettings
{
	public Color fogColor = Color.black;

	[Range(0f, 2f)]
	public float fogStrength = 2f;
}
