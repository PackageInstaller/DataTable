using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class DirectionalLightOverride
{
	public float rotationX = 50f;

	public float rotationY = -30f;

	public float rotationZ;

	public Color color = Color.white;

	public float intensity = 1f;

	[Range(0f, 1f)]
	public float shadowStrength = 1f;
}
