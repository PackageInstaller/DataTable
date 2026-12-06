using Framework.Helper;
using Framework.Resource;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeatherHelper
{
	public static void ChangeWeather(string nodeAssetName, float changeInterval = 3f)
	{
		if (MonoSingleton<WeatherMgr>.Valid() && MonoSingleton<WeatherMgr>.Get().CheckCacheWeatherNode(nodeAssetName, changeInterval))
		{
			return;
		}
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>("Weather/" + nodeAssetName);
		if (!(gameObject != null))
		{
			return;
		}
		WeatherNodeRef component = gameObject.GetComponent<WeatherNodeRef>();
		if (component != null)
		{
			WeatherNode weatherNode = component.GetWeatherNode();
			if (weatherNode != null && MonoSingleton<WeatherMgr>.Valid())
			{
				MonoSingleton<WeatherMgr>.Get().AddCacheWeatherNode(nodeAssetName, weatherNode);
				MonoSingleton<WeatherMgr>.Get().ChangeWeatherNode(weatherNode, changeInterval);
			}
		}
	}

	public static void StopWeatherEffect()
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().StopWeatherEffect();
		}
	}

	public static void ResetWeatherEffect()
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().ResetWeatherEffect();
		}
	}

	public static void SetOneDaySeconds(float oneDaySeconds)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().SetOneDaySeconds(oneDaySeconds);
		}
	}

	public static void SetWeatherUpdateInterval(float refreshInterval)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().SetRefreshInterval(refreshInterval);
		}
	}

	public static void SetWeatherDayPercent(float percent)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().SetCustomTimePercent(percent);
		}
	}

	public static void ElapseWeatherDayPercent(float startPercent, float endPercent, float transitionTime)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().FastElapseWeather(startPercent, endPercent, transitionTime);
		}
	}

	public static void ConfirmWeatherDayPercent(float percent)
	{
		WeatherMgr.ConfirmCustomTimePercent(percent);
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().ExternalUpdate();
		}
	}

	public static void ChangeWeatherRain(float intensity, float interval)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().SetRainTotalControl(intensity, interval);
		}
	}

	public static void ResetWeatherRain(float interval)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().RevertRainControl(interval);
		}
	}

	public static void ChangeWeatherFog(float intensity, float interval)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().SetFogTotalControl(intensity, interval);
		}
	}

	public static void ResetWeatherFog(float interval)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().RevertFogTotalControl(interval);
		}
	}

	public static void ChangeScreenRain(float intensity, float interval)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().ControlSingleWeatherEffect(WeatherMgr.WeatherSubSystemType.ScreenRain, intensity, interval);
		}
	}

	public static void ConfirmWeatherSettings(float oneDaySeconds, float refreshInterval, float percent)
	{
		WeatherMgr.ConfirmCustomTimePercent(percent);
		WeatherMgr.SetCustomOneDaySeconds(oneDaySeconds);
	}

	public static void ChangeWeatherLightingType(WeatherLightingType wlt, string lightAssetName = "")
	{
		if (!MonoSingleton<WeatherMgr>.Valid())
		{
			return;
		}
		string path;
		if (string.IsNullOrEmpty(lightAssetName))
		{
			string text = string.Empty;
			switch (wlt)
			{
			case WeatherLightingType.Day:
				text = "DayLighting_";
				break;
			case WeatherLightingType.Night:
				text = "NightLighting_";
				break;
			}
			path = "Weather/LightAsset/" + text + SceneManager.GetActiveScene().name;
		}
		else
		{
			path = "Weather/LightAsset/" + lightAssetName;
		}
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
		if (gameObject != null)
		{
			GILightingConfig component = gameObject.GetComponent<GILightingConfig>();
			if (component != null)
			{
				MonoSingleton<WeatherMgr>.Get().ChangeGILighting(wlt, component);
			}
		}
	}

	public static void DirectChangeWeatherLightingType(string lightAssetName)
	{
		if (string.IsNullOrEmpty(lightAssetName) || !MonoSingleton<WeatherMgr>.Valid())
		{
			return;
		}
		string path = "Weather/LightAsset/" + lightAssetName;
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
		if (gameObject != null)
		{
			GILightingConfig component = gameObject.GetComponent<GILightingConfig>();
			if (component != null)
			{
				MonoSingleton<WeatherMgr>.Get().DirectChangeGI(component);
			}
		}
	}
}
