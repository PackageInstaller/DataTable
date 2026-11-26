using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

internal class WeatherControllerModuleV2
{
	public virtual bool isEditor => true;

	public virtual void SetTime(float time, EWeatherGroup group)
	{
	}

	public virtual void SetSetting(WeatherControllerMixer behaviour, EWeatherGroup group)
	{
	}

	public void SetWeatherControllerSetting(WeatherControllerMixer behaviour, EWeatherGroup gWeatherGroup)
	{
	}
}
