using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

internal class WeatherControllerRuntime : WeatherControllerModule
{
	private RealWeatherController controller;

	public new virtual bool isEditor => false;

	public override void SetSetting(WeatherControllerBehaviour behaviour, EWeatherGroup group)
	{
		SetWeatherControllerSetting(behaviour, group);
	}

	public override void SetTime(float time, EWeatherGroup group)
	{
		RealWeather.SetTimeByGroup(time, group);
		if (WeatherControllerBehaviour.ChangeTimeCallBack != null && group == EWeatherGroup.Scene)
		{
			WeatherControllerBehaviour.ChangeTimeCallBack(time);
		}
	}
}
