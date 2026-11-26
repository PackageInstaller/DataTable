using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class StoryWeatherControllers
{
	public int weatherIndex;

	public WeatherFog.CallbackFunction fogHandler;

	public WeatherSun.CallbackFunction sunHandler;

	public WeatherMoon.CallbackFunction moonHandler;

	public WeatherSun2Moon.CallbackFunction sun2MoonHandler;

	public SunSetting.CallbackFunction sunSettingHandler;

	public MoonSetting.CallbackFunction moonSettingHandler;

	public WeatherTimes.CallbackFunction timeSettingHandler;

	public EffectControl[] buffEffects;

	public WeatherGlobalElement.CallbackFunction globalElementHandler;

	public WeatherCharacter.CallbackFunction characterHandler;

	public WeatherSkybox.CallbackFunction skyboxHandler;

	public void ResetWeatherControl()
	{
		if (weatherIndex != 0)
		{
			RealWeather.SetWeather(weatherIndex);
		}
		if (fogHandler != null)
		{
			WeatherFog weatherFog = RealWeather.GetWeatherModuleByGroup<WeatherFog>(EWeatherGroup.Scene) as WeatherFog;
			if (weatherFog != null)
			{
				weatherFog.calibration -= fogHandler;
			}
		}
		if (sunHandler != null)
		{
			WeatherSun weatherSun = RealWeather.GetWeatherModuleByGroup<WeatherSun>(EWeatherGroup.Scene) as WeatherSun;
			if (weatherSun != null)
			{
				weatherSun.calibration -= sunHandler;
				if (sunSettingHandler != null)
				{
					SunSetting setting = weatherSun.m_setting;
					if (setting != null)
					{
						setting.calibration -= sunSettingHandler;
					}
				}
			}
		}
		if (moonHandler != null)
		{
			WeatherMoon weatherMoon = RealWeather.GetWeatherModuleByGroup<WeatherMoon>(EWeatherGroup.Scene) as WeatherMoon;
			if (weatherMoon != null)
			{
				weatherMoon.calibration -= moonHandler;
				if (moonSettingHandler != null)
				{
					MoonSetting setting2 = weatherMoon.m_setting;
					if (setting2 != null)
					{
						setting2.calibration -= moonSettingHandler;
					}
				}
			}
		}
		if (sun2MoonHandler != null)
		{
			WeatherSun2Moon weatherSun2Moon = RealWeather.GetWeatherModuleByGroup<WeatherSun2Moon>(EWeatherGroup.Scene) as WeatherSun2Moon;
			if (weatherSun2Moon != null)
			{
				weatherSun2Moon.calibration -= sun2MoonHandler;
			}
		}
		if (timeSettingHandler != null)
		{
			RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
			if (currentWeatherController != null)
			{
				currentWeatherController.time.RemoveAllTimeHandlers();
			}
		}
		bool flag = false;
		if (globalElementHandler != null)
		{
			WeatherGlobalElement weatherGlobalElement = RealWeather.GetWeatherModuleByGroup<WeatherGlobalElement>(EWeatherGroup.Timeline) as WeatherGlobalElement;
			if (weatherGlobalElement != null)
			{
				weatherGlobalElement.calibration -= globalElementHandler;
				flag = true;
			}
		}
		if (characterHandler != null)
		{
			WeatherCharacter weatherCharacter = RealWeather.GetWeatherModuleByGroup<WeatherCharacter>(EWeatherGroup.Timeline) as WeatherCharacter;
			if (weatherCharacter != null)
			{
				weatherCharacter.calibration -= characterHandler;
				flag = true;
			}
		}
		if (skyboxHandler != null)
		{
			WeatherSkybox weatherSkybox = RealWeather.GetWeatherModuleByGroup<WeatherSkybox>(EWeatherGroup.Timeline) as WeatherSkybox;
			if (weatherSkybox != null)
			{
				weatherSkybox.calibration -= skyboxHandler;
				flag = true;
			}
		}
		if (flag)
		{
			UnityEngine.Rendering.Azur.Flare.FlareGlobalSwitch = true;
			SetMagicaClothEnable(enable: true);
		}
		else
		{
			UnityEngine.Rendering.Azur.Flare.FlareGlobalSwitch = false;
		}
		SetEffectMaterialHelperEnable(enable: true);
	}

	private void SetMagicaClothEnable(bool enable)
	{
		if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.enabled = enable && ModelManager.EnableMagicCloth;
		}
	}

	private void SetEffectMaterialHelperEnable(bool enable)
	{
		if (buffEffects == null)
		{
			return;
		}
		EffectControl[] array = buffEffects;
		foreach (EffectControl effectControl in array)
		{
			if ((bool)effectControl)
			{
				if (enable)
				{
					((IEffect)effectControl)?.ResetLayer();
				}
				else
				{
					((IEffect)effectControl)?.SetLayer(Macro.hiddenLayer);
				}
			}
		}
		string text = (enable ? "enabled" : "disabled");
		Debug.Log("Buff Effects has been " + text);
	}
}
