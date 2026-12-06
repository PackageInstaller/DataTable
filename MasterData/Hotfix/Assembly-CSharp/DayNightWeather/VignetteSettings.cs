using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class VignetteSettings
{
	public Color color = Color.black;

	[Range(0f, 1f)]
	public float intensity;

	[Range(0.01f, 1f)]
	public float smoothness = 0.2f;
}
