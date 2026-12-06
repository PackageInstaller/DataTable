using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class ShadowsMidtonesHighlightsSettings
{
	public bool shadowsOverride = true;

	public Vector4 shadows = new Vector4(1f, 1f, 1f, 0f);

	public bool midtonesOverride = true;

	public Vector4 midtones = new Vector4(1f, 1f, 1f, 0f);

	public bool highlightsOverride = true;

	public Vector4 highlights = new Vector4(1f, 1f, 1f, 0f);
}
