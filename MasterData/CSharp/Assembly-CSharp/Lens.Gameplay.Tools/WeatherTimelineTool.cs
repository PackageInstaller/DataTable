using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class WeatherTimelineTool
{
	public static EWeatherGroup group;

	private static WeatherGlobalElement wge;

	private static WeatherCharacter wc;

	private static WeatherSkybox wsb;

	private static WeatherSun ws;

	private static WeatherMoon wm;

	private static WeatherSun2Moon ws2m;

	private static WeatherFog wf;

	private static WeatherStar wst;

	public static WeatherGlobalElement WGE
	{
		get
		{
			if (wge == null)
			{
				wge = RealWeather.GetWeatherModuleByGroup<WeatherGlobalElement>(group) as WeatherGlobalElement;
			}
			return wge;
		}
	}

	public static WeatherCharacter WCharacter
	{
		get
		{
			if (wc == null)
			{
				wc = RealWeather.GetWeatherModuleByGroup<WeatherCharacter>(group) as WeatherCharacter;
			}
			return wc;
		}
	}

	public static WeatherSkybox WSkybox
	{
		get
		{
			if (wsb == null)
			{
				wsb = RealWeather.GetWeatherModuleByGroup<WeatherSkybox>(group) as WeatherSkybox;
			}
			return wsb;
		}
	}

	public static WeatherSun WSun
	{
		get
		{
			if (ws == null)
			{
				ws = RealWeather.GetWeatherModuleByGroup<WeatherSun>(group) as WeatherSun;
			}
			return ws;
		}
	}

	public static SunSetting WSunSetting
	{
		get
		{
			if ((bool)WSun)
			{
				return WSun.m_setting;
			}
			return null;
		}
	}

	public static WeatherMoon WMoon
	{
		get
		{
			if (wm == null)
			{
				wm = RealWeather.GetWeatherModuleByGroup<WeatherMoon>(group) as WeatherMoon;
			}
			return wm;
		}
	}

	public static MoonSetting WMoonSetting
	{
		get
		{
			if ((bool)WMoon)
			{
				return WMoon.m_setting;
			}
			return null;
		}
	}

	public static WeatherSun2Moon WSun2Moon
	{
		get
		{
			if (ws2m == null)
			{
				ws2m = RealWeather.GetWeatherModuleByGroup<WeatherSun2Moon>(group) as WeatherSun2Moon;
			}
			return ws2m;
		}
	}

	public static WeatherFog WFog
	{
		get
		{
			if (wf == null)
			{
				wf = RealWeather.GetWeatherModuleByGroup<WeatherFog>(group) as WeatherFog;
			}
			return wf;
		}
	}

	public static WeatherStar WStar
	{
		get
		{
			if (wst == null)
			{
				wst = RealWeather.GetWeatherModuleByGroup<WeatherStar>(group) as WeatherStar;
			}
			return wst;
		}
	}
}
