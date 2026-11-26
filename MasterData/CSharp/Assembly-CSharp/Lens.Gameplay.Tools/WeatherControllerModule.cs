using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

internal class WeatherControllerModule
{
	public virtual bool isEditor => true;

	public virtual void SetTime(float time, EWeatherGroup group)
	{
	}

	public virtual void SetSetting(WeatherControllerBehaviour behaviour, EWeatherGroup group)
	{
	}

	public void SetWeatherControllerSetting(WeatherControllerBehaviour behaviour, EWeatherGroup gWeatherGroup)
	{
		WeatherSun weatherSun = RealWeather.GetWeatherModuleByGroup<WeatherSun>(gWeatherGroup) as WeatherSun;
		if (weatherSun != null)
		{
			weatherSun.m_setting.m_angle = behaviour.sun_angle;
			weatherSun.m_setting.m_verticalOffset = behaviour.sun_verticalOffset;
		}
		WeatherMoon weatherMoon = RealWeather.GetWeatherModuleByGroup<WeatherMoon>(gWeatherGroup) as WeatherMoon;
		if (!(weatherMoon != null))
		{
			return;
		}
		weatherMoon.m_setting.m_angle = behaviour.moon_angle;
		if (!behaviour.enable_advanced_param)
		{
			return;
		}
		foreach (MoonTheme theme in weatherMoon.m_themes)
		{
			theme.m_input.moonRadius = behaviour.moon_radius;
		}
	}
}
