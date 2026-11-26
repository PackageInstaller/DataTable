using System;
using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class WeatherControllerBehaviourV2 : PlayableBehaviour
{
	public readonly EWeatherGroup group;

	public bool isEditorInit;

	public List<string> m_weatherList = new List<string>();

	public int weatherThemeIndex;

	public string weatherThemeName = "";

	public bool enable_weatherCalibration;

	public SunOutput sunOutput = new SunOutput();

	public bool enable_calibrateWeatherSun;

	public bool enable_sun_diskScale;

	public bool enable_sun_diskIntensity;

	public bool enable_sun_diskColor;

	public bool enable_sun_diskOpacity;

	public bool enable_sun_haloIntensity;

	public bool enable_sun_haloScale;

	public bool enable_sun_haloColor;

	public bool enable_lightShaft_thresholdColor;

	public bool enable_lightShaft_color;

	public bool enable_lightShaft_radius;

	public bool enable_lightShaft_intensity;

	public bool enable_lightShaft_lightRadius;

	public bool enable_lens_intensity;

	public bool enable_sun_setting_angle;

	public float sun_setting_angle;

	public bool enable_sun_setting_verticalOffset;

	public float sun_setting_verticalOffset;

	public MoonOutput moonOutput = new MoonOutput();

	public bool enable_calibrateWeatherMoon;

	public bool enable_moon_radius;

	public bool enable_moon_setting_angle;

	public float moon_setting_angle;

	public bool enable_moon_setting_verticalOffset;

	public float moon_setting_verticalOffset;

	public Sun2MoonOutput sun2MoonOutput = new Sun2MoonOutput();

	public bool enable_calibrateWeatherSun2Moon;

	public bool enable_sun2moon_lightColor;

	public bool enable_sun2moon_lightIntensity;

	public bool enable_sun2moon_shadowIntensity;

	public StarOutput starOutput = new StarOutput();

	public bool enable_calibrateWeatherStar;

	public bool enable_star_showTime;

	public bool enable_star_showRotation;

	public bool enable_star_unshowTime;

	public bool enable_star_unshowRotation;

	public bool enable_star_useFixRot;

	public bool star_useFixRot;

	public bool enable_star_height;

	public bool enable_star_scale;

	public bool enable_star_starColor;

	public bool enable_star_starDensity;

	public bool enable_star_starBlinking;

	public bool enable_star_starBrightness;

	public FogOutput fogOutput = new FogOutput();

	public bool enable_calibrateWeatherFog;

	public bool enable_fog_distance;

	public bool enable_fog_distance2;

	public bool enable_fog_baseHeight;

	public bool enable_fog_expHeight;

	public bool enable_fog_heightColorBaseOffset;

	public bool enable_fog_heightColorExpOffset;

	public bool enable_fog_startDistance;

	public bool enable_fog_colorFar;

	public bool enable_fog_colorNear;

	public bool enable_fog_heightColorFar;

	public bool enable_fog_heightColorNear;

	public bool enable_fog_sunColor;

	public string ThemeName()
	{
		if (weatherThemeIndex >= m_weatherList.Count)
		{
			return "";
		}
		return m_weatherList.get_Item(weatherThemeIndex);
	}

	public void GetThemeData()
	{
		m_weatherList.Clear();
		m_weatherList.AddRange(RealWeather.GetWeatherList());
		weatherThemeIndex = RealWeather.GetCurWeather();
	}

	public void SetThemeByName(string themeName)
	{
		int num = m_weatherList.FindIndex((string x) => x == themeName);
		if (num >= 0)
		{
			weatherThemeName = m_weatherList.get_Item(num);
			weatherThemeIndex = num;
		}
		else
		{
			num = 0;
			weatherThemeName = m_weatherList.get_Item(0);
		}
	}

	public void GetWeatherData()
	{
		if ((bool)WeatherTimelineTool.WSun)
		{
			WeatherTimelineTool.WSun.calibration += GetWeatherSunData;
			WeatherTimelineTool.WSun.OnCalibration();
			WeatherTimelineTool.WSun.calibration -= GetWeatherSunData;
		}
		if ((bool)WeatherTimelineTool.WMoon)
		{
			WeatherTimelineTool.WMoon.calibration += GetWeatherMoonData;
			WeatherTimelineTool.WMoon.OnCalibration();
			WeatherTimelineTool.WMoon.calibration -= GetWeatherMoonData;
		}
		if ((bool)WeatherTimelineTool.WSun2Moon)
		{
			WeatherTimelineTool.WSun2Moon.calibration += GetWeatherSun2MoonData;
			WeatherTimelineTool.WSun2Moon.OnCalibration();
			WeatherTimelineTool.WSun2Moon.calibration -= GetWeatherSun2MoonData;
		}
		if ((bool)WeatherTimelineTool.WFog)
		{
			WeatherTimelineTool.WFog.calibration += GetWeatherFogData;
			WeatherTimelineTool.WFog.OnCalibration();
			WeatherTimelineTool.WFog.calibration -= GetWeatherFogData;
		}
		if ((bool)WeatherTimelineTool.WStar)
		{
			WeatherTimelineTool.WStar.calibration += GetWeatherStarData;
			WeatherTimelineTool.WStar.OnCalibration();
			WeatherTimelineTool.WStar.calibration -= GetWeatherStarData;
		}
	}

	private void GetWeatherSunData(ref SunOutput sunOutput)
	{
		this.sunOutput.CopyFrom(sunOutput);
	}

	private void GetWeatherMoonData(ref MoonOutput moonOutput)
	{
		this.moonOutput.CopyFrom(moonOutput);
	}

	private void GetWeatherSun2MoonData(ref Sun2MoonOutput sun2MoonOutput)
	{
		this.sun2MoonOutput.CopyFrom(sun2MoonOutput);
	}

	private void GetWeatherFogData(ref FogOutput fogOutput)
	{
		this.fogOutput.CopyFrom(fogOutput);
	}

	private void GetWeatherStarData(ref StarOutput starOutput)
	{
		this.starOutput.CopyFrom(starOutput);
	}
}
