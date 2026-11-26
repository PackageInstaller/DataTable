using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

internal class WeatherControllerEditor : WeatherControllerModule
{
	private RealWeatherController[] controllers;

	public override void SetTime(float time, EWeatherGroup group)
	{
		RealWeather.SetTimeTickByGroup(0f, group);
		RealWeather.SetTimeByGroup(time, group);
	}

	public override void SetSetting(WeatherControllerBehaviour behaviour, EWeatherGroup group)
	{
		SetWeatherControllerSetting(behaviour, group);
	}
}
