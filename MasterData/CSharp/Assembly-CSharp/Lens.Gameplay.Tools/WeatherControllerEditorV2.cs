using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

internal class WeatherControllerEditorV2 : WeatherControllerModuleV2
{
	private RealWeatherController[] controllers;

	public override void SetTime(float time, EWeatherGroup group)
	{
		RealWeather.SetTimeTickByGroup(0f, group);
		RealWeather.SetTimeByGroup(time, group);
	}

	public override void SetSetting(WeatherControllerMixer behaviour, EWeatherGroup group)
	{
		SetWeatherControllerSetting(behaviour, group);
	}
}
