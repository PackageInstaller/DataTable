using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class ReflectionProbeSettings
{
	public int mode;

	public Cubemap customCubemap;

	public int importance = 1;

	public float intensity = 1f;
}
