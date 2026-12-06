using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class TimeWeatherSetting
{
	public string phaseId;

	[HideInInspector]
	public GCALHAPBPOD phase;

	public DGKDAPLGOAK weather;

	[TextArea(2, 4)]
	public string comment;

	public LightingSettings lighting = new LightingSettings();

	public SkySettings sky = new SkySettings();

	public WeatherFxSettings weatherFx = new WeatherFxSettings();

	public WeatherMaterialSettings material = new WeatherMaterialSettings();

	public GrassSettings grass = new GrassSettings();

	public FogVisualSettings fogVisual = new FogVisualSettings();

	public PostEffectSettings postEffect = new PostEffectSettings();
}
