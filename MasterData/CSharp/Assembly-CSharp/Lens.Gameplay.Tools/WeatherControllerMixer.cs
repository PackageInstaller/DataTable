using System;
using System.Collections.Generic;
using AzurEngine.Events;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class WeatherControllerMixer : PlayableBehaviour
{
	private struct ThemeData
	{
		public string themeName;

		public float themeWeight;
	}

	public readonly EWeatherGroup group;

	public RestoreType restoreValue;

	public bool enable_storyEditorConfig;

	public bool enable_playThroughSection;

	public static Action<float> ChangeTimeCallBack;

	private WeatherControllerModuleV2 controller;

	private RealWeatherController weatherController;

	public WeatherControllerTrack testTrack;

	private int sceneWeatherThemeIndex;

	private string sceneWeatherThemeName = "";

	private List<ThemeData> mixThemes = new List<ThemeData>();

	private Dictionary<string, float> paramWeightDic = new Dictionary<string, float>();

	private HashSet<string> paramEnableKeys = new HashSet<string>();

	public bool isWeatherTimeControl;

	[Range(0f, 2400f)]
	public float m_time = 1200f;

	private float origin_time;

	public bool isEffectFogOff;

	private bool lastEffectFogSwitch;

	private bool enable_weatherCalibration;

	private SunOutput sunOutput = new SunOutput();

	private bool enable_calibrateWeatherSun;

	private bool enable_sun_diskScale;

	private bool enable_sun_diskIntensity;

	private bool enable_sun_diskColor;

	private bool enable_sun_diskOpacity;

	private bool enable_sun_haloIntensity;

	private bool enable_sun_haloScale;

	private bool enable_sun_haloColor;

	private bool enable_lightShaft_thresholdColor;

	private bool enable_lightShaft_color;

	private bool enable_lightShaft_radius;

	private bool enable_lightShaft_intensity;

	private bool enable_lightShaft_lightRadius;

	private bool enable_lens_intensity;

	private bool enable_sun_setting_angle;

	private float sun_setting_angle;

	private bool enable_sun_setting_verticalOffset;

	private float sun_setting_verticalOffset;

	private MoonOutput moonOutput = new MoonOutput();

	private bool enable_calibrateWeatherMoon;

	private bool enable_moon_radius;

	private bool enable_moon_setting_angle;

	private float moon_setting_angle;

	private bool enable_moon_setting_verticalOffset;

	private float moon_setting_verticalOffset;

	private Sun2MoonOutput sun2MoonOutput = new Sun2MoonOutput();

	private bool enable_calibrateWeatherSun2Moon;

	private bool enable_sun2moon_lightColor;

	private bool enable_sun2moon_lightIntensity;

	private bool enable_sun2moon_shadowIntensity;

	private StarOutput starOutput = new StarOutput();

	private bool enable_calibrateWeatherStar;

	private bool enable_star_showTime;

	private bool enable_star_showRotation;

	private bool enable_star_unshowTime;

	private bool enable_star_unshowRotation;

	private bool enable_star_useFixRot;

	private bool star_useFixRot;

	private bool enable_star_height;

	private bool enable_star_scale;

	private bool enable_star_starColor;

	private bool enable_star_starDensity;

	private bool enable_star_starBlinking;

	private bool enable_star_starBrightness;

	private FogOutput fogOutput = new FogOutput();

	private bool enable_calibrateWeatherFog;

	private bool enable_fog_distance;

	private bool enable_fog_distance2;

	private bool enable_fog_baseHeight;

	private bool enable_fog_expHeight;

	private bool enable_fog_heightColorBaseOffset;

	private bool enable_fog_heightColorExpOffset;

	private bool enable_fog_startDistance;

	private bool enable_fog_colorFar;

	private bool enable_fog_colorNear;

	private bool enable_fog_heightColorFar;

	private bool enable_fog_heightColorNear;

	private bool enable_fog_sunColor;

	private bool init_weather_data;

	private float totalWeight;

	private float remainingWeight;

	private List<GameObject> hideFog = new List<GameObject>();

	private void RecordWeatherThemeAndTime()
	{
		weatherController = RealWeather.getCurrentWeatherController();
		if (!init_weather_data && weatherController != null)
		{
			sceneWeatherThemeIndex = RealWeather.GetCurWeather();
			sceneWeatherThemeName = RealWeather.GetCurWeatherName();
			origin_time = RealWeather.GetTimeOfDay();
			init_weather_data = true;
		}
		if (weatherController != null)
		{
			weatherController.autoUpdate = false;
		}
	}

	private void RegisterWeatherTimeControl()
	{
		RealWeather.getCurrentWeatherController().time.calibration -= onCalibrateTime;
		RealWeather.getCurrentWeatherController().time.calibration += onCalibrateTime;
		RealWeather.MarkWeatherDirty();
		if (AzurWorld.StoryMgr?.Section != null)
		{
			AzurWorld.StoryMgr.Section.storyWeatherControllers.timeSettingHandler = onCalibrateTime;
		}
	}

	private void UnregisterWeatherTimeControl()
	{
		RealWeather.getCurrentWeatherController().time.calibration -= onCalibrateTime;
	}

	private void RestoreWeatherThemeAndTime()
	{
		RealWeather.SetWeather(sceneWeatherThemeIndex);
		RealWeather.SetTime(origin_time);
		ControllerSetTime(origin_time);
	}

	private void ControllerSetTime(float time)
	{
		if (controller == null)
		{
			controller = new WeatherControllerRuntimeV2();
		}
		if (controller != null)
		{
			float num = time % 2400f;
			if (num < 0f)
			{
				num += 2400f;
			}
			controller.SetTime(num, group);
		}
	}

	private void RestoreWeatherData()
	{
		if (!(RealWeather.getCurrentWeatherController() == null))
		{
			if (AzurWorld.StoryMgr?.Section != null && enable_playThroughSection)
			{
				AzurWorld.StoryMgr.Section.storyWeatherControllers.weatherIndex = sceneWeatherThemeIndex;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.fogHandler = onCalibrateWeatherFog;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.sunHandler = onCalibrateWeatherSun;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.moonHandler = onCalibrateWeatherMoon;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.sun2MoonHandler = onCalibrateWeatherSun2Moon;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.sunSettingHandler = onCalibrateWeatherSunSetting;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.moonSettingHandler = onCalibrateWeatherMoonSetting;
				RealWeather.getCurrentWeatherController().time.calibration -= onCalibrateTime;
				RealWeather.getCurrentWeatherController().time.calibration += onCalibrateTime;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.timeSettingHandler = onCalibrateTime;
				RegisterWeatherTimeControl();
			}
			else if (init_weather_data)
			{
				WeatherModuleCalUnregist();
				UnregisterWeatherTimeControl();
				RestoreWeatherThemeAndTime();
			}
		}
	}

	public override void OnPlayableCreate(Playable playable)
	{
		RecordWeatherThemeAndTime();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		RecordWeatherThemeAndTime();
		if (weatherController != null && init_weather_data)
		{
			WeatherModuleCalRegist();
			RegisterWeatherTimeControl();
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (restoreValue == RestoreType.WhenDestory)
		{
			RestoreWeatherData();
			ReleaseWeatherControl();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (restoreValue != RestoreType.WhenDestory)
		{
			if (restoreValue == RestoreType.WhenPause)
			{
				RestoreWeatherData();
			}
			ReleaseWeatherControl();
		}
	}

	private void ReleaseWeatherControl()
	{
		if (weatherController != null)
		{
			weatherController.autoUpdate = true;
			weatherController.curWeatherName = sceneWeatherThemeName;
			weatherController.lerpPercent = 1f;
			weatherController = null;
		}
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		if (!weatherController)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount <= 0)
		{
			return;
		}
		sunOutput.Mul(0f);
		moonOutput.Mul(0f);
		sun2MoonOutput.Mul(0f);
		starOutput.Mul(0f);
		fogOutput.Mul(0f);
		ResetEnableState();
		mixThemes.Clear();
		totalWeight = 0f;
		int num = 0;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			WeatherControllerBehaviourV2 clipBehaviour = ((ScriptPlayable<WeatherControllerBehaviourV2>)playable.GetInput(i)).GetBehaviour();
			if (clipBehaviour != null && !Mathf.Approximately(inputWeight, 0f))
			{
				totalWeight += inputWeight;
				ParamStateMix(clipBehaviour, inputWeight);
				num = mixThemes.FindIndex((ThemeData x) => x.themeName == clipBehaviour.weatherThemeName);
				if (num >= 0)
				{
					ThemeData themeData = mixThemes.get_Item(num);
					themeData.themeWeight += inputWeight;
				}
				else
				{
					mixThemes.Add(new ThemeData
					{
						themeName = clipBehaviour.ThemeName(),
						themeWeight = inputWeight
					});
				}
			}
		}
		remainingWeight = 1f - totalWeight;
		if (paramEnableKeys.Count != paramWeightDic.Count)
		{
			foreach (string key in paramWeightDic.Keys)
			{
				paramEnableKeys.Add(key);
			}
		}
		foreach (string paramEnableKey in paramEnableKeys)
		{
			paramWeightDic.get_Item(paramEnableKey) += remainingWeight;
		}
		num = mixThemes.FindIndex((ThemeData x) => x.themeName == sceneWeatherThemeName);
		if (num >= 0)
		{
			ThemeData themeData2 = mixThemes.get_Item(num);
			themeData2.themeWeight += remainingWeight;
		}
		else if (!Mathf.Approximately(remainingWeight, 0f))
		{
			mixThemes.Add(new ThemeData
			{
				themeName = sceneWeatherThemeName,
				themeWeight = remainingWeight
			});
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!weatherController)
		{
			return;
		}
		if (mixThemes.Count < 1)
		{
			weatherController.curWeatherName = sceneWeatherThemeName;
			weatherController.lerpPercent = 1f;
			return;
		}
		if (mixThemes.Count == 2)
		{
			weatherController.curWeatherName = mixThemes.get_Item(0).themeName;
			weatherController.lastWeatherName = mixThemes.get_Item(1).themeName;
			weatherController.lerpPercent = mixThemes.get_Item(0).themeWeight;
		}
		else
		{
			weatherController.curWeatherName = mixThemes.get_Item(0).themeName;
			weatherController.lerpPercent = mixThemes.get_Item(0).themeWeight;
		}
		if (totalWeight > 0.01f)
		{
			if (isEffectFogOff != lastEffectFogSwitch)
			{
				if (Singleton<WorldSceneManager>.isInstanced)
				{
					EngineEventManager.Trigger(new EngineEvents.EnableLevel
					{
						levelName = "雾效",
						enable = !isEffectFogOff
					});
				}
				else
				{
					SetEditorEffectFogState(!isEffectFogOff);
				}
				lastEffectFogSwitch = isEffectFogOff;
			}
		}
		else if (lastEffectFogSwitch)
		{
			if (Singleton<WorldSceneManager>.isInstanced)
			{
				EngineEventManager.Trigger(new EngineEvents.EnableLevel
				{
					levelName = "雾效",
					enable = true
				});
			}
			else
			{
				SetEditorEffectFogState(enable: true);
			}
			lastEffectFogSwitch = false;
		}
	}

	private void WeatherModuleCalRegist()
	{
		if (init_weather_data)
		{
			if ((bool)WeatherTimelineTool.WFog)
			{
				WeatherTimelineTool.WFog.calibration -= onCalibrateWeatherFog;
				WeatherTimelineTool.WFog.calibration += onCalibrateWeatherFog;
			}
			if ((bool)WeatherTimelineTool.WSun)
			{
				WeatherTimelineTool.WSun.calibration -= onCalibrateWeatherSun;
				WeatherTimelineTool.WSun.calibration += onCalibrateWeatherSun;
			}
			if ((bool)WeatherTimelineTool.WMoon)
			{
				WeatherTimelineTool.WMoon.calibration -= onCalibrateWeatherMoon;
				WeatherTimelineTool.WMoon.calibration += onCalibrateWeatherMoon;
			}
			if ((bool)WeatherTimelineTool.WSun2Moon)
			{
				WeatherTimelineTool.WSun2Moon.calibration -= onCalibrateWeatherSun2Moon;
				WeatherTimelineTool.WSun2Moon.calibration += onCalibrateWeatherSun2Moon;
			}
			if (WeatherTimelineTool.WSunSetting != null)
			{
				WeatherTimelineTool.WSunSetting.calibration -= onCalibrateWeatherSunSetting;
				WeatherTimelineTool.WSunSetting.calibration += onCalibrateWeatherSunSetting;
			}
			if (WeatherTimelineTool.WMoonSetting != null)
			{
				WeatherTimelineTool.WMoonSetting.calibration -= onCalibrateWeatherMoonSetting;
				WeatherTimelineTool.WMoonSetting.calibration += onCalibrateWeatherMoonSetting;
			}
			if ((bool)WeatherTimelineTool.WStar)
			{
				WeatherTimelineTool.WStar.calibration -= onCalibrateWeatherStar;
				WeatherTimelineTool.WStar.calibration += onCalibrateWeatherStar;
			}
		}
	}

	private void WeatherModuleCalUnregist()
	{
		if (init_weather_data)
		{
			if ((bool)WeatherTimelineTool.WFog)
			{
				WeatherTimelineTool.WFog.calibration -= onCalibrateWeatherFog;
			}
			if ((bool)WeatherTimelineTool.WSun)
			{
				WeatherTimelineTool.WSun.calibration -= onCalibrateWeatherSun;
			}
			if ((bool)WeatherTimelineTool.WMoon)
			{
				WeatherTimelineTool.WMoon.calibration -= onCalibrateWeatherMoon;
			}
			if ((bool)WeatherTimelineTool.WSun2Moon)
			{
				WeatherTimelineTool.WSun2Moon.calibration -= onCalibrateWeatherSun2Moon;
			}
			if (WeatherTimelineTool.WSunSetting != null)
			{
				WeatherTimelineTool.WSunSetting.calibration -= onCalibrateWeatherSunSetting;
			}
			if (WeatherTimelineTool.WMoonSetting != null)
			{
				WeatherTimelineTool.WMoonSetting.calibration -= onCalibrateWeatherMoonSetting;
			}
			if ((bool)WeatherTimelineTool.WStar)
			{
				WeatherTimelineTool.WStar.calibration -= onCalibrateWeatherStar;
			}
		}
	}

	private void ResetEnableState()
	{
		enable_calibrateWeatherSun = false;
		enable_sun_diskScale = false;
		paramWeightDic.set_Item("enable_sun_diskScale", 0f);
		enable_sun_diskIntensity = false;
		paramWeightDic.set_Item("enable_sun_diskIntensity", 0f);
		enable_sun_diskColor = false;
		paramWeightDic.set_Item("enable_sun_diskColor", 0f);
		enable_sun_diskOpacity = false;
		paramWeightDic.set_Item("enable_sun_diskOpacity", 0f);
		enable_sun_haloIntensity = false;
		paramWeightDic.set_Item("enable_sun_haloIntensity", 0f);
		enable_sun_haloScale = false;
		paramWeightDic.set_Item("enable_sun_haloScale", 0f);
		enable_sun_haloColor = false;
		paramWeightDic.set_Item("enable_sun_haloColor", 0f);
		enable_lightShaft_thresholdColor = false;
		paramWeightDic.set_Item("enable_lightShaft_thresholdColor", 0f);
		enable_lightShaft_color = false;
		paramWeightDic.set_Item("enable_lightShaft_color", 0f);
		enable_lightShaft_radius = false;
		paramWeightDic.set_Item("enable_lightShaft_radius", 0f);
		enable_lightShaft_intensity = false;
		paramWeightDic.set_Item("enable_lightShaft_intensity", 0f);
		enable_lightShaft_lightRadius = false;
		paramWeightDic.set_Item("enable_lightShaft_lightRadius", 0f);
		enable_lens_intensity = false;
		paramWeightDic.set_Item("enable_lens_intensity", 0f);
		enable_sun_setting_angle = false;
		paramWeightDic.set_Item("enable_sun_setting_angle", 0f);
		enable_sun_setting_verticalOffset = false;
		paramWeightDic.set_Item("enable_sun_setting_verticalOffset", 0f);
		sun_setting_angle = 0f;
		sun_setting_verticalOffset = 0f;
		enable_calibrateWeatherMoon = false;
		enable_moon_radius = false;
		paramWeightDic.set_Item("enable_moon_radius", 0f);
		enable_moon_setting_angle = false;
		paramWeightDic.set_Item("enable_moon_setting_angle", 0f);
		enable_moon_setting_verticalOffset = false;
		paramWeightDic.set_Item("enable_moon_setting_verticalOffset", 0f);
		moon_setting_angle = 0f;
		moon_setting_verticalOffset = 0f;
		enable_calibrateWeatherSun2Moon = false;
		enable_sun2moon_lightColor = false;
		paramWeightDic.set_Item("enable_sun2moon_lightColor", 0f);
		enable_sun2moon_lightIntensity = false;
		paramWeightDic.set_Item("enable_sun2moon_lightIntensity", 0f);
		enable_sun2moon_shadowIntensity = false;
		paramWeightDic.set_Item("enable_sun2moon_shadowIntensity", 0f);
		enable_calibrateWeatherStar = false;
		enable_star_showTime = false;
		paramWeightDic.set_Item("enable_star_showTime", 0f);
		enable_star_showRotation = false;
		paramWeightDic.set_Item("enable_star_showRotation", 0f);
		enable_star_unshowTime = false;
		paramWeightDic.set_Item("enable_star_unshowTime", 0f);
		enable_star_unshowRotation = false;
		paramWeightDic.set_Item("enable_star_unshowRotation", 0f);
		enable_star_useFixRot = false;
		star_useFixRot = false;
		enable_star_height = false;
		paramWeightDic.set_Item("enable_star_height", 0f);
		enable_star_scale = false;
		paramWeightDic.set_Item("enable_star_scale", 0f);
		enable_star_starColor = false;
		paramWeightDic.set_Item("enable_star_starColor", 0f);
		enable_star_starDensity = false;
		paramWeightDic.set_Item("enable_star_starDensity", 0f);
		enable_star_starBlinking = false;
		paramWeightDic.set_Item("enable_star_starBlinking", 0f);
		enable_star_starBrightness = false;
		paramWeightDic.set_Item("enable_star_starBrightness", 0f);
		enable_calibrateWeatherFog = false;
		enable_fog_distance = false;
		paramWeightDic.set_Item("enable_fog_distance", 0f);
		enable_fog_distance2 = false;
		paramWeightDic.set_Item("enable_fog_distance2", 0f);
		enable_fog_baseHeight = false;
		paramWeightDic.set_Item("enable_fog_baseHeight", 0f);
		enable_fog_expHeight = false;
		paramWeightDic.set_Item("enable_fog_expHeight", 0f);
		enable_fog_heightColorBaseOffset = false;
		paramWeightDic.set_Item("enable_fog_heightColorBaseOffset", 0f);
		enable_fog_heightColorExpOffset = false;
		paramWeightDic.set_Item("enable_fog_heightColorExpOffset", 0f);
		enable_fog_startDistance = false;
		paramWeightDic.set_Item("enable_fog_startDistance", 0f);
		enable_fog_colorFar = false;
		paramWeightDic.set_Item("enable_fog_colorFar", 0f);
		enable_fog_colorNear = false;
		paramWeightDic.set_Item("enable_fog_colorNear", 0f);
		enable_fog_heightColorFar = false;
		paramWeightDic.set_Item("enable_fog_heightColorFar", 0f);
		enable_fog_heightColorNear = false;
		paramWeightDic.set_Item("enable_fog_heightColorNear", 0f);
		enable_fog_sunColor = false;
		paramWeightDic.set_Item("enable_fog_sunColor", 0f);
	}

	private void ParamEnableWeight(ref bool mixState, bool variableEnable, string name, float weight)
	{
		mixState |= variableEnable;
		if (!variableEnable)
		{
			paramWeightDic.get_Item(name) += weight;
		}
	}

	private void ParamMix(ref float output, float input, float weight, bool enable)
	{
		if (enable)
		{
			output += input * weight;
		}
	}

	private void ParamMix(ref Color output, Color input, float weight, bool enable)
	{
		if (enable)
		{
			output += input * weight;
		}
	}

	private void ParamMix(ref Vector3 output, Vector3 input, float weight, bool enable)
	{
		if (enable)
		{
			output += input * weight;
		}
	}

	private void ParamStateMix(WeatherControllerBehaviourV2 behaviour, float weight)
	{
		enable_weatherCalibration |= behaviour.enable_weatherCalibration;
		enable_calibrateWeatherSun |= behaviour.enable_calibrateWeatherSun;
		ParamEnableWeight(ref enable_sun_diskScale, behaviour.enable_sun_diskScale, "enable_sun_diskScale", weight);
		ParamEnableWeight(ref enable_sun_diskIntensity, behaviour.enable_sun_diskIntensity, "enable_sun_diskIntensity", weight);
		ParamEnableWeight(ref enable_sun_diskColor, behaviour.enable_sun_diskColor, "enable_sun_diskColor", weight);
		ParamEnableWeight(ref enable_sun_diskOpacity, behaviour.enable_sun_diskOpacity, "enable_sun_diskOpacity", weight);
		ParamEnableWeight(ref enable_sun_haloIntensity, behaviour.enable_sun_haloIntensity, "enable_sun_haloIntensity", weight);
		ParamEnableWeight(ref enable_sun_haloScale, behaviour.enable_sun_haloScale, "enable_sun_haloScale", weight);
		ParamEnableWeight(ref enable_sun_haloColor, behaviour.enable_sun_haloColor, "enable_sun_haloColor", weight);
		ParamEnableWeight(ref enable_lightShaft_thresholdColor, behaviour.enable_lightShaft_thresholdColor, "enable_lightShaft_thresholdColor", weight);
		ParamEnableWeight(ref enable_lightShaft_color, behaviour.enable_lightShaft_color, "enable_lightShaft_color", weight);
		ParamEnableWeight(ref enable_lightShaft_radius, behaviour.enable_lightShaft_radius, "enable_lightShaft_radius", weight);
		ParamEnableWeight(ref enable_lightShaft_intensity, behaviour.enable_lightShaft_intensity, "enable_lightShaft_intensity", weight);
		ParamEnableWeight(ref enable_lightShaft_lightRadius, behaviour.enable_lightShaft_lightRadius, "enable_lightShaft_lightRadius", weight);
		ParamEnableWeight(ref enable_lens_intensity, behaviour.enable_lens_intensity, "enable_lens_intensity", weight);
		ParamEnableWeight(ref enable_sun_setting_angle, behaviour.enable_sun_setting_angle, "enable_sun_setting_angle", weight);
		ParamEnableWeight(ref enable_sun_setting_verticalOffset, behaviour.enable_sun_setting_verticalOffset, "enable_sun_setting_verticalOffset", weight);
		if (behaviour.enable_calibrateWeatherSun)
		{
			ParamMix(ref sunOutput.sunDiskScale, behaviour.sunOutput.sunDiskScale, weight, behaviour.enable_sun_diskScale);
			ParamMix(ref sunOutput.sunDiskIntensity, behaviour.sunOutput.sunDiskIntensity, weight, behaviour.enable_sun_diskIntensity);
			ParamMix(ref sunOutput.sunDiskColor, behaviour.sunOutput.sunDiskColor, weight, behaviour.enable_sun_diskColor);
			ParamMix(ref sunOutput.sunDiskOpacity, behaviour.sunOutput.sunDiskOpacity, weight, behaviour.enable_sun_diskOpacity);
			ParamMix(ref sunOutput.sunHaloIntensity, behaviour.sunOutput.sunHaloIntensity, weight, behaviour.enable_sun_haloIntensity);
			ParamMix(ref sunOutput.sunHaloScale, behaviour.sunOutput.sunHaloScale, weight, behaviour.enable_sun_haloScale);
			ParamMix(ref sunOutput.sunHaloColor, behaviour.sunOutput.sunHaloColor, weight, behaviour.enable_sun_haloColor);
			ParamMix(ref sunOutput.thresholdColor, behaviour.sunOutput.thresholdColor, weight, behaviour.enable_lightShaft_thresholdColor);
			ParamMix(ref sunOutput.shaftColor, behaviour.sunOutput.shaftColor, weight, behaviour.enable_lightShaft_color);
			ParamMix(ref sunOutput.shaftRadius, behaviour.sunOutput.shaftRadius, weight, behaviour.enable_lightShaft_radius);
			ParamMix(ref sunOutput.shaftIntensity, behaviour.sunOutput.shaftIntensity, weight, behaviour.enable_lightShaft_intensity);
			ParamMix(ref sunOutput.lightRadius, behaviour.sunOutput.lightRadius, weight, behaviour.enable_lightShaft_lightRadius);
			ParamMix(ref sunOutput.lensFlareIntensity, behaviour.sunOutput.lensFlareIntensity, weight, behaviour.enable_lens_intensity);
			ParamMix(ref sun_setting_angle, behaviour.sun_setting_angle, weight, behaviour.enable_sun_setting_angle);
			ParamMix(ref sun_setting_verticalOffset, behaviour.sun_setting_verticalOffset, weight, behaviour.enable_sun_setting_verticalOffset);
		}
		enable_calibrateWeatherMoon |= behaviour.enable_calibrateWeatherMoon;
		ParamEnableWeight(ref enable_moon_radius, behaviour.enable_moon_radius, "enable_moon_radius", weight);
		ParamEnableWeight(ref enable_moon_setting_angle, behaviour.enable_moon_setting_angle, "enable_moon_setting_angle", weight);
		ParamEnableWeight(ref enable_moon_setting_verticalOffset, behaviour.enable_moon_setting_verticalOffset, "enable_moon_setting_verticalOffset", weight);
		if (behaviour.enable_calibrateWeatherMoon)
		{
			ParamMix(ref moonOutput.moonRadius, behaviour.moonOutput.moonRadius, weight, behaviour.enable_moon_radius);
			ParamMix(ref moon_setting_angle, behaviour.moon_setting_angle, weight, behaviour.enable_moon_setting_angle);
			ParamMix(ref moon_setting_verticalOffset, behaviour.moon_setting_verticalOffset, weight, behaviour.enable_moon_setting_verticalOffset);
		}
		enable_calibrateWeatherSun2Moon |= behaviour.enable_calibrateWeatherSun2Moon;
		ParamEnableWeight(ref enable_sun2moon_lightColor, behaviour.enable_sun2moon_lightColor, "enable_sun2moon_lightColor", weight);
		ParamEnableWeight(ref enable_sun2moon_lightIntensity, behaviour.enable_sun2moon_lightIntensity, "enable_sun2moon_lightIntensity", weight);
		ParamEnableWeight(ref enable_sun2moon_shadowIntensity, behaviour.enable_sun2moon_shadowIntensity, "enable_sun2moon_shadowIntensity", weight);
		if (behaviour.enable_calibrateWeatherSun2Moon)
		{
			ParamMix(ref sun2MoonOutput.lightColor, behaviour.sun2MoonOutput.lightColor, weight, behaviour.enable_sun2moon_lightColor);
			ParamMix(ref sun2MoonOutput.lightIntensity, behaviour.sun2MoonOutput.lightIntensity, weight, behaviour.enable_sun2moon_lightIntensity);
			ParamMix(ref sun2MoonOutput.shadowIntensity, behaviour.sun2MoonOutput.shadowIntensity, weight, behaviour.enable_sun2moon_shadowIntensity);
		}
		enable_calibrateWeatherStar |= behaviour.enable_calibrateWeatherStar;
		ParamEnableWeight(ref enable_star_showTime, behaviour.enable_star_showTime, "enable_star_showTime", weight);
		ParamEnableWeight(ref enable_star_showRotation, behaviour.enable_star_showRotation, "enable_star_showRotation", weight);
		ParamEnableWeight(ref enable_star_unshowTime, behaviour.enable_star_unshowTime, "enable_star_unshowTime", weight);
		ParamEnableWeight(ref enable_star_unshowRotation, behaviour.enable_star_unshowRotation, "enable_star_unshowRotation", weight);
		enable_star_useFixRot |= behaviour.enable_star_useFixRot;
		star_useFixRot |= behaviour.star_useFixRot;
		ParamEnableWeight(ref enable_star_height, behaviour.enable_star_height, "enable_star_height", weight);
		ParamEnableWeight(ref enable_star_scale, behaviour.enable_star_scale, "enable_star_scale", weight);
		ParamEnableWeight(ref enable_star_starColor, behaviour.enable_star_starColor, "enable_star_starColor", weight);
		ParamEnableWeight(ref enable_star_starDensity, behaviour.enable_star_starDensity, "enable_star_starDensity", weight);
		ParamEnableWeight(ref enable_star_starBlinking, behaviour.enable_star_starBlinking, "enable_star_starBlinking", weight);
		ParamEnableWeight(ref enable_star_starBrightness, behaviour.enable_star_starBrightness, "enable_star_starBrightness", weight);
		if (behaviour.enable_calibrateWeatherStar)
		{
			ParamMix(ref starOutput.starCalibrationData.showTime, behaviour.starOutput.starCalibrationData.showTime, weight, behaviour.enable_star_showTime);
			ParamMix(ref starOutput.starCalibrationData.showRotation, behaviour.starOutput.starCalibrationData.showRotation, weight, behaviour.enable_star_showRotation);
			ParamMix(ref starOutput.starCalibrationData.unshowTime, behaviour.starOutput.starCalibrationData.unshowTime, weight, behaviour.enable_star_unshowTime);
			ParamMix(ref starOutput.starCalibrationData.unshowRotation, behaviour.starOutput.starCalibrationData.unshowRotation, weight, behaviour.enable_star_unshowRotation);
			ParamMix(ref starOutput.starCalibrationData.height, behaviour.starOutput.starCalibrationData.height, weight, behaviour.enable_star_height);
			ParamMix(ref starOutput.starCalibrationData.scale, behaviour.starOutput.starCalibrationData.scale, weight, behaviour.enable_star_scale);
			ParamMix(ref starOutput.starColor, behaviour.starOutput.starColor, weight, behaviour.enable_star_starColor);
			ParamMix(ref starOutput.starDensity, behaviour.starOutput.starDensity, weight, behaviour.enable_star_starDensity);
			ParamMix(ref starOutput.starBlinking, behaviour.starOutput.starBlinking, weight, behaviour.enable_star_starBlinking);
			ParamMix(ref starOutput.starBrightness, behaviour.starOutput.starBrightness, weight, behaviour.enable_star_starBrightness);
		}
		enable_calibrateWeatherFog |= behaviour.enable_calibrateWeatherFog;
		ParamEnableWeight(ref enable_fog_distance, behaviour.enable_fog_distance, "enable_fog_distance", weight);
		ParamEnableWeight(ref enable_fog_distance2, behaviour.enable_fog_distance2, "enable_fog_distance2", weight);
		ParamEnableWeight(ref enable_fog_baseHeight, behaviour.enable_fog_baseHeight, "enable_fog_baseHeight", weight);
		ParamEnableWeight(ref enable_fog_expHeight, behaviour.enable_fog_expHeight, "enable_fog_expHeight", weight);
		ParamEnableWeight(ref enable_fog_heightColorBaseOffset, behaviour.enable_fog_heightColorBaseOffset, "enable_fog_heightColorBaseOffset", weight);
		ParamEnableWeight(ref enable_fog_heightColorExpOffset, behaviour.enable_fog_heightColorExpOffset, "enable_fog_heightColorExpOffset", weight);
		ParamEnableWeight(ref enable_fog_startDistance, behaviour.enable_fog_startDistance, "enable_fog_startDistance", weight);
		ParamEnableWeight(ref enable_fog_colorFar, behaviour.enable_fog_colorFar, "enable_fog_colorFar", weight);
		ParamEnableWeight(ref enable_fog_colorNear, behaviour.enable_fog_colorNear, "enable_fog_colorNear", weight);
		ParamEnableWeight(ref enable_fog_heightColorFar, behaviour.enable_fog_heightColorFar, "enable_fog_heightColorFar", weight);
		ParamEnableWeight(ref enable_fog_heightColorNear, behaviour.enable_fog_heightColorNear, "enable_fog_heightColorNear", weight);
		ParamEnableWeight(ref enable_fog_sunColor, behaviour.enable_fog_sunColor, "enable_fog_sunColor", weight);
		if (behaviour.enable_calibrateWeatherFog)
		{
			ParamMix(ref fogOutput.distance, behaviour.fogOutput.distance, weight, behaviour.enable_fog_distance);
			ParamMix(ref fogOutput.distance2, behaviour.fogOutput.distance2, weight, behaviour.enable_fog_distance2);
			ParamMix(ref fogOutput.baseHeight, behaviour.fogOutput.baseHeight, weight, behaviour.enable_fog_baseHeight);
			ParamMix(ref fogOutput.expHeight, behaviour.fogOutput.expHeight, weight, behaviour.enable_fog_expHeight);
			ParamMix(ref fogOutput.heightColorBaseOffset, behaviour.fogOutput.heightColorBaseOffset, weight, behaviour.enable_fog_heightColorBaseOffset);
			ParamMix(ref fogOutput.heightColorExpOffset, behaviour.fogOutput.heightColorExpOffset, weight, behaviour.enable_fog_heightColorExpOffset);
			ParamMix(ref fogOutput.startDistance, behaviour.fogOutput.startDistance, weight, behaviour.enable_fog_startDistance);
			ParamMix(ref fogOutput.fogColorFar, behaviour.fogOutput.fogColorFar, weight, behaviour.enable_fog_colorFar);
			ParamMix(ref fogOutput.fogColorNear, behaviour.fogOutput.fogColorNear, weight, behaviour.enable_fog_colorNear);
			ParamMix(ref fogOutput.fogHeightColorFar, behaviour.fogOutput.fogHeightColorFar, weight, behaviour.enable_fog_heightColorFar);
			ParamMix(ref fogOutput.fogHeightColorNear, behaviour.fogOutput.fogHeightColorNear, weight, behaviour.enable_fog_heightColorNear);
			ParamMix(ref fogOutput.sunColor, behaviour.fogOutput.sunColor, weight, behaviour.enable_fog_sunColor);
		}
	}

	private void onCalibrateTime(ref float timeOfDay)
	{
		if (isWeatherTimeControl)
		{
			timeOfDay = m_time;
		}
	}

	private void onCalibrateWeatherSun(ref SunOutput sunOutput)
	{
		if (enable_weatherCalibration && enable_calibrateWeatherSun)
		{
			if (enable_sun_diskScale)
			{
				sunOutput.sunDiskScale = this.sunOutput.sunDiskScale + paramWeightDic.get_Item("enable_sun_diskScale") * sunOutput.sunDiskScale;
			}
			if (enable_sun_diskIntensity)
			{
				sunOutput.sunDiskIntensity = this.sunOutput.sunDiskIntensity + paramWeightDic.get_Item("enable_sun_diskIntensity") * sunOutput.sunDiskIntensity;
			}
			if (enable_sun_diskColor)
			{
				sunOutput.sunDiskColor = this.sunOutput.sunDiskColor + paramWeightDic.get_Item("enable_sun_diskColor") * sunOutput.sunDiskColor;
			}
			if (enable_sun_diskOpacity)
			{
				sunOutput.sunDiskOpacity = this.sunOutput.sunDiskOpacity + paramWeightDic.get_Item("enable_sun_diskOpacity") * sunOutput.sunDiskOpacity;
			}
			if (enable_sun_haloIntensity)
			{
				sunOutput.sunHaloIntensity = this.sunOutput.sunHaloIntensity + paramWeightDic.get_Item("enable_sun_haloIntensity") * sunOutput.sunHaloIntensity;
			}
			if (enable_sun_haloScale)
			{
				sunOutput.sunHaloScale = this.sunOutput.sunHaloScale + paramWeightDic.get_Item("enable_sun_haloScale") * sunOutput.sunHaloScale;
			}
			if (enable_sun_haloColor)
			{
				sunOutput.sunHaloColor = this.sunOutput.sunHaloColor + paramWeightDic.get_Item("enable_sun_haloColor") * sunOutput.sunHaloColor;
			}
			if (enable_lightShaft_thresholdColor)
			{
				sunOutput.thresholdColor = this.sunOutput.thresholdColor + paramWeightDic.get_Item("enable_lightShaft_thresholdColor") * sunOutput.thresholdColor;
			}
			if (enable_lightShaft_color)
			{
				sunOutput.shaftColor = this.sunOutput.shaftColor + paramWeightDic.get_Item("enable_lightShaft_color") * sunOutput.shaftColor;
			}
			if (enable_lightShaft_radius)
			{
				sunOutput.shaftRadius = this.sunOutput.shaftRadius + paramWeightDic.get_Item("enable_lightShaft_radius") * sunOutput.shaftRadius;
			}
			if (enable_lightShaft_intensity)
			{
				sunOutput.shaftIntensity = this.sunOutput.shaftIntensity + paramWeightDic.get_Item("enable_lightShaft_intensity") * sunOutput.shaftIntensity;
			}
			if (enable_lightShaft_lightRadius)
			{
				sunOutput.lightRadius = this.sunOutput.lightRadius + paramWeightDic.get_Item("enable_lightShaft_lightRadius") * sunOutput.lightRadius;
			}
			if (enable_lens_intensity)
			{
				sunOutput.lensFlareIntensity = this.sunOutput.lensFlareIntensity + paramWeightDic.get_Item("enable_lens_intensity") * sunOutput.lensFlareIntensity;
			}
			if (RealWeather.GetDayOrNight(out var IsDayOrNight) && !IsDayOrNight)
			{
				sunOutput.sunDiskOpacity = 0f;
			}
		}
	}

	private void onCalibrateWeatherSunSetting(ref float angle, ref float verticalOffset, ref float timeAngle)
	{
		if (enable_weatherCalibration && enable_calibrateWeatherSun)
		{
			if (enable_sun_setting_angle)
			{
				angle = sun_setting_angle + paramWeightDic.get_Item("enable_sun_setting_angle") * angle;
			}
			if (enable_sun_setting_verticalOffset)
			{
				verticalOffset = sun_setting_verticalOffset + paramWeightDic.get_Item("enable_sun_setting_verticalOffset") * verticalOffset;
			}
			if (enable_sun_setting_angle | enable_sun_setting_verticalOffset)
			{
				timeAngle = 0f;
			}
		}
	}

	private void onCalibrateWeatherMoon(ref MoonOutput moonOutput)
	{
		if (enable_weatherCalibration && enable_calibrateWeatherMoon)
		{
			if (enable_moon_radius)
			{
				moonOutput.moonRadius = this.moonOutput.moonRadius + paramWeightDic.get_Item("enable_moon_radius") * moonOutput.moonRadius;
			}
			if (RealWeather.GetDayOrNight(out var IsDayOrNight) && IsDayOrNight)
			{
				moonOutput.moonRadius = 0f;
			}
		}
	}

	private void onCalibrateWeatherMoonSetting(ref float angle, ref float verticalOffset, ref float timeAngle)
	{
		if (enable_weatherCalibration && enable_calibrateWeatherMoon)
		{
			if (enable_moon_setting_angle)
			{
				angle = moon_setting_angle + paramWeightDic.get_Item("enable_moon_setting_angle") * angle;
			}
			if (enable_moon_setting_verticalOffset)
			{
				verticalOffset = moon_setting_verticalOffset + paramWeightDic.get_Item("enable_moon_setting_verticalOffset") * verticalOffset;
			}
			if (enable_moon_setting_angle | enable_moon_setting_verticalOffset)
			{
				timeAngle = 0f;
			}
		}
	}

	private void onCalibrateWeatherSun2Moon(ref Sun2MoonOutput sun2MoonOutput)
	{
		if (enable_weatherCalibration && enable_calibrateWeatherSun2Moon)
		{
			if (enable_sun2moon_lightColor)
			{
				sun2MoonOutput.lightColor = this.sun2MoonOutput.lightColor + paramWeightDic.get_Item("enable_sun2moon_lightColor") * sun2MoonOutput.lightColor;
			}
			if (enable_sun2moon_lightIntensity)
			{
				sun2MoonOutput.lightIntensity = this.sun2MoonOutput.lightIntensity + paramWeightDic.get_Item("enable_sun2moon_lightIntensity") * sun2MoonOutput.lightIntensity;
			}
			if (enable_sun2moon_shadowIntensity)
			{
				sun2MoonOutput.shadowIntensity = this.sun2MoonOutput.shadowIntensity + paramWeightDic.get_Item("enable_sun2moon_shadowIntensity") * sun2MoonOutput.shadowIntensity;
			}
		}
	}

	private void onCalibrateWeatherFog(ref FogOutput fogOutput)
	{
		if (enable_weatherCalibration && enable_calibrateWeatherFog)
		{
			if (enable_fog_distance)
			{
				fogOutput.distance = this.fogOutput.distance + paramWeightDic.get_Item("enable_fog_distance") * fogOutput.distance;
			}
			if (enable_fog_distance2)
			{
				fogOutput.distance2 = this.fogOutput.distance2 + paramWeightDic.get_Item("enable_fog_distance2") * fogOutput.distance2;
			}
			if (enable_fog_baseHeight)
			{
				fogOutput.baseHeight = this.fogOutput.baseHeight + paramWeightDic.get_Item("enable_fog_baseHeight") * fogOutput.baseHeight;
			}
			if (enable_fog_expHeight)
			{
				fogOutput.expHeight = this.fogOutput.expHeight + paramWeightDic.get_Item("enable_fog_expHeight") * fogOutput.expHeight;
			}
			if (enable_fog_heightColorBaseOffset)
			{
				fogOutput.heightColorBaseOffset = this.fogOutput.heightColorBaseOffset + paramWeightDic.get_Item("enable_fog_heightColorBaseOffset") * fogOutput.heightColorBaseOffset;
			}
			if (enable_fog_heightColorExpOffset)
			{
				fogOutput.heightColorExpOffset = this.fogOutput.heightColorExpOffset + paramWeightDic.get_Item("enable_fog_heightColorExpOffset") * fogOutput.heightColorExpOffset;
			}
			if (enable_fog_startDistance)
			{
				fogOutput.startDistance = this.fogOutput.startDistance + paramWeightDic.get_Item("enable_fog_startDistance") * fogOutput.startDistance;
			}
			if (enable_fog_colorFar)
			{
				fogOutput.fogColorFar = this.fogOutput.fogColorFar + paramWeightDic.get_Item("enable_fog_colorFar") * fogOutput.fogColorFar;
			}
			if (enable_fog_colorNear)
			{
				fogOutput.fogColorNear = this.fogOutput.fogColorNear + paramWeightDic.get_Item("enable_fog_colorNear") * fogOutput.fogColorNear;
			}
			if (enable_fog_heightColorFar)
			{
				fogOutput.fogHeightColorFar = this.fogOutput.fogHeightColorFar + paramWeightDic.get_Item("enable_fog_heightColorFar") * fogOutput.fogHeightColorFar;
			}
			if (enable_fog_heightColorNear)
			{
				fogOutput.fogHeightColorNear = this.fogOutput.fogHeightColorNear + paramWeightDic.get_Item("enable_fog_heightColorNear") * fogOutput.fogHeightColorNear;
			}
			if (enable_fog_sunColor)
			{
				fogOutput.sunColor = this.fogOutput.sunColor + paramWeightDic.get_Item("enable_fog_sunColor") * fogOutput.sunColor;
			}
		}
	}

	private void onCalibrateWeatherStar(ref StarOutput starOutput)
	{
		if (enable_weatherCalibration && enable_calibrateWeatherStar)
		{
			if (enable_star_showTime)
			{
				starOutput.starCalibrationData.showTime = this.starOutput.starCalibrationData.showTime + remainingWeight * starOutput.starCalibrationData.showTime;
			}
			if (enable_star_showRotation)
			{
				starOutput.starCalibrationData.showRotation = this.starOutput.starCalibrationData.showRotation + remainingWeight * starOutput.starCalibrationData.showRotation;
			}
			if (enable_star_unshowTime)
			{
				starOutput.starCalibrationData.unshowTime = this.starOutput.starCalibrationData.unshowTime + remainingWeight * starOutput.starCalibrationData.unshowTime;
			}
			if (enable_star_unshowRotation)
			{
				starOutput.starCalibrationData.unshowRotation = this.starOutput.starCalibrationData.unshowRotation + remainingWeight * starOutput.starCalibrationData.unshowRotation;
			}
			if (enable_star_useFixRot)
			{
				starOutput.starCalibrationData.useFixRotation |= this.starOutput.starCalibrationData.useFixRotation;
			}
			if (enable_star_height)
			{
				starOutput.starCalibrationData.height = this.starOutput.starCalibrationData.height + remainingWeight * starOutput.starCalibrationData.height;
			}
			if (enable_star_scale)
			{
				starOutput.starCalibrationData.scale = this.starOutput.starCalibrationData.scale + remainingWeight * starOutput.starCalibrationData.scale;
			}
			if (enable_star_starColor)
			{
				starOutput.starColor = this.starOutput.starColor + paramWeightDic.get_Item("enable_star_starColor") * starOutput.starColor;
			}
			if (enable_star_starDensity)
			{
				starOutput.starDensity = this.starOutput.starDensity + paramWeightDic.get_Item("enable_star_starDensity") * starOutput.starDensity;
			}
			if (enable_star_starBlinking)
			{
				starOutput.starBlinking = this.starOutput.starBlinking + paramWeightDic.get_Item("enable_star_starBlinking") * starOutput.starBlinking;
			}
			if (enable_star_starBrightness)
			{
				starOutput.starBrightness = this.starOutput.starBrightness + paramWeightDic.get_Item("enable_star_starBrightness") * starOutput.starBrightness;
			}
		}
	}

	public void SetEditorEffectFogState(bool enable)
	{
	}
}
