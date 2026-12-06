using System;

namespace DayNightWeather;

[Serializable]
public class PostEffectSettings
{
	public VignetteSettings vignette = new VignetteSettings();

	public ColorLookupSettings colorLookup = new ColorLookupSettings();

	public ShadowsMidtonesHighlightsSettings shadowsMidtonesHighlights = new ShadowsMidtonesHighlightsSettings();

	public ExponentialHeightFogSettings exponentialHeightFog = new ExponentialHeightFogSettings();

	public CloudShadowSettings cloudShadow = new CloudShadowSettings();

	public ColorAdjustmentsSettings colorAdjustments = new ColorAdjustmentsSettings();

	public GameSceneSettings gameScene = new GameSceneSettings();

	public WeatherManagerSettings weatherManager = new WeatherManagerSettings();
}
