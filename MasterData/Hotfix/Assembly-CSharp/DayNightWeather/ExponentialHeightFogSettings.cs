using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class ExponentialHeightFogSettings
{
	public Color linearFogColor = new Color(0.698f, 0.96f, 1f, 1f);

	public float linearFogStart = 150f;

	public float linearFogEnd = 600f;

	public float fogDensity;

	public float fogHeight = 10f;

	public Color fogInScatteringColor = new Color(0.447f, 0.638f, 1f, 1f);

	public float fogStartDistance;
}
