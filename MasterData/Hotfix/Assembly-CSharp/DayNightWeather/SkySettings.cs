using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class SkySettings
{
	public Vector2 fogAngleFade = new Vector2(0f, 1f);

	public Color fogColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	public Color tint = new Color(0.5f, 0.5f, 0.5f, 1f);

	[Range(0f, 8f)]
	public float exposure = 1f;

	[Range(-1f, 1f)]
	public float saturation;

	[Range(-1f, 1f)]
	public float contrast;

	public Color skyColor = Color.white;

	public Color equatorColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	public Color groundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
}
