using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

internal class WeatherControllerRuntimeV2 : WeatherControllerModuleV2
{
	private RealWeatherController controller;

	public override bool isEditor => false;

	public override void SetSetting(WeatherControllerMixer mixer, EWeatherGroup group)
	{
		SetWeatherControllerSetting(mixer, group);
	}

	public override void SetTime(float time, EWeatherGroup group)
	{
		RealWeather.SetTimeByGroup(time, group);
		if (WeatherControllerMixer.ChangeTimeCallBack != null && group == EWeatherGroup.Scene)
		{
			WeatherControllerMixer.ChangeTimeCallBack(time);
		}
	}
}
