using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class WeatherCutinBehaviour : PlayableBehaviour
{
	public EWeatherGroup group;

	public bool enable2_weatherCalibration = true;

	public bool enable2_ppControl = true;

	public bool enable2_calibrateWeatherGlobalElement = true;

	public bool enable2_shadow_edge_color = true;

	public Color shadow_edge_color;

	public bool enable2_shadow_color = true;

	public Color shadow_color;

	public bool enable2_split_toning_shadows = true;

	public Color split_toning_shadows;

	public bool enable2_split_toning_highlights = true;

	public Color split_toning_highlights;

	public bool enable2_split_toning_balance = true;

	[Range(-1f, 1f)]
	public float split_toning_balance;

	public bool enable2_calibrateWeatherCharacter = true;

	public bool enable2_upper_bound = true;

	[ColorUsage(false, true)]
	public Color upper_bound;

	public bool enable2_lower_bound = true;

	[ColorUsage(false, true)]
	public Color lower_bound;

	public bool enable2_calibrateWeatherSkybox = true;

	public bool enable2_sky_color = true;

	[ColorUsage(false, true)]
	public Color sky_color;

	public bool enable_calibrateWeatherLightMisc;

	public bool enable_calibrateWeatherFlare;

	public bool enable_magicacloth;

	public bool enable_effectMaterialHelper;

	private EffectControl[] buffEffects;

	public bool enable_storyEditorConfig;

	public bool enable_playThroughSection;

	private bool isTempWeatherCharacter;

	private bool init_weather_data;

	private List<EffectMaterialHelper> m_effectMaterialHelpers = new List<EffectMaterialHelper>();

	public WeatherCutinBehaviour()
	{
		if ((bool)WeatherTimelineTool.WGE)
		{
			WeatherTimelineTool.WGE.calibration += GetWeatherGlobalElementData;
			WeatherTimelineTool.WGE.OnCalibration();
			WeatherTimelineTool.WGE.calibration -= GetWeatherGlobalElementData;
		}
		if ((bool)WeatherTimelineTool.WCharacter)
		{
			WeatherTimelineTool.WCharacter.calibration += GetWeatherCharacterData;
			WeatherTimelineTool.WCharacter.OnCalibration();
			WeatherTimelineTool.WCharacter.calibration -= GetWeatherCharacterData;
		}
		if ((bool)WeatherTimelineTool.WSkybox)
		{
			WeatherTimelineTool.WSkybox.calibration += GetWeatherSkyboxData;
			WeatherTimelineTool.WSkybox.OnCalibration();
			WeatherTimelineTool.WSkybox.calibration -= GetWeatherSkyboxData;
		}
	}

	private void InitWeatherData()
	{
		RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
		if (currentWeatherController != null)
		{
			group = currentWeatherController.groupType;
			if (WeatherTimelineTool.WCharacter == null)
			{
				currentWeatherController.AddModule<WeatherCharacter>().m_setting.useCharacterWeatherAdjust = true;
				isTempWeatherCharacter = true;
			}
			init_weather_data = true;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!init_weather_data)
		{
			InitWeatherData();
		}
		if (init_weather_data)
		{
			if ((bool)WeatherTimelineTool.WGE)
			{
				WeatherTimelineTool.WGE.calibration += onCalibrateWeatherGlobalElement;
			}
			if ((bool)WeatherTimelineTool.WCharacter)
			{
				WeatherTimelineTool.WCharacter.calibration += onCalibrateWeatherCharacter;
			}
			if ((bool)WeatherTimelineTool.WSkybox)
			{
				WeatherTimelineTool.WSkybox.calibration += onCalibrateWeatherSkybox;
			}
			if ((bool)WeatherTimelineTool.WSun)
			{
				WeatherTimelineTool.WSun.calibration += onCalibrateWeatherSun;
			}
			if ((bool)WeatherTimelineTool.WMoon)
			{
				WeatherTimelineTool.WMoon.calibration += onCalibrateWeatherMoon;
			}
		}
		if (enable_calibrateWeatherFlare)
		{
			UnityEngine.Rendering.Azur.Flare.FlareGlobalSwitch = true;
		}
		if (enable_magicacloth)
		{
			SetMagicaClothEnable(enable: true);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (enable_playThroughSection)
		{
			return;
		}
		if (init_weather_data)
		{
			if ((bool)WeatherTimelineTool.WGE)
			{
				WeatherTimelineTool.WGE.calibration -= onCalibrateWeatherGlobalElement;
			}
			if ((bool)WeatherTimelineTool.WCharacter)
			{
				WeatherTimelineTool.WCharacter.calibration -= onCalibrateWeatherCharacter;
			}
			if ((bool)WeatherTimelineTool.WSkybox)
			{
				WeatherTimelineTool.WSkybox.calibration -= onCalibrateWeatherSkybox;
			}
			if ((bool)WeatherTimelineTool.WSun)
			{
				WeatherTimelineTool.WSun.calibration -= onCalibrateWeatherSun;
			}
			if ((bool)WeatherTimelineTool.WMoon)
			{
				WeatherTimelineTool.WMoon.calibration -= onCalibrateWeatherMoon;
			}
		}
		UnityEngine.Rendering.Azur.Flare.FlareGlobalSwitch = false;
		SetMagicaClothEnable(enable: false);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
	}

	public override void OnPlayableCreate(Playable playable)
	{
		UnityEngine.Rendering.Azur.Flare.FlareGlobalSwitch = false;
		SetMagicaClothEnable(enable: false);
		if (enable_effectMaterialHelper)
		{
			List<EffectControl> list = new List<EffectControl>();
			m_effectMaterialHelpers.Clear();
			if (AzurWorld.Instance != null)
			{
				Transform worldNode = AzurWorld.Instance.GetWorldNode("[Node-Player]");
				if (worldNode != null)
				{
					EffectControl[] componentsInChildren = worldNode.GetComponentsInChildren<EffectControl>(includeInactive: true);
					foreach (EffectControl effectControl in componentsInChildren)
					{
						if (effectControl.gameObject.layer != Macro.hiddenLayer && effectControl.name.ToLower().Contains("stroke_buff"))
						{
							list.Add(effectControl);
							EffectMaterialHelper[] componentsInChildren2 = effectControl.GetComponentsInChildren<EffectMaterialHelper>(includeInactive: true);
							foreach (EffectMaterialHelper item in componentsInChildren2)
							{
								m_effectMaterialHelpers.Add(item);
							}
						}
					}
				}
			}
			OccludeOutlineRenderFeature instance = OccludeOutlineRenderFeature.instance;
			if (instance != null && instance.blurOutlinePass != null)
			{
				instance.blurOutlinePass.ModifyWidth(0f);
			}
			buffEffects = list.ToArray();
			SetEffectMaterialHelperEnable(enable: false);
		}
		InitWeatherData();
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (enable_playThroughSection)
		{
			if (AzurWorld.StoryMgr?.Section != null)
			{
				AzurWorld.StoryMgr.Section.storyWeatherControllers.globalElementHandler = onCalibrateWeatherGlobalElement;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.characterHandler = onCalibrateWeatherCharacter;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.skyboxHandler = onCalibrateWeatherSkybox;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.sunHandler = onCalibrateWeatherSun;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.moonHandler = onCalibrateWeatherMoon;
				AzurWorld.StoryMgr.Section.storyWeatherControllers.buffEffects = buffEffects;
			}
			buffEffects = null;
			return;
		}
		if (isTempWeatherCharacter)
		{
			RealWeather.getCurrentWeatherController()?.RemoveModule<WeatherCharacter>();
		}
		UnityEngine.Rendering.Azur.Flare.FlareGlobalSwitch = true;
		SetMagicaClothEnable(enable: true);
		SetEffectMaterialHelperEnable(enable: true);
		OccludeOutlineRenderFeature instance = OccludeOutlineRenderFeature.instance;
		if (instance != null && instance.blurOutlinePass != null)
		{
			instance.blurOutlinePass.ModifyWidth(3f);
		}
		buffEffects = null;
		init_weather_data = false;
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
		foreach (EffectMaterialHelper effectMaterialHelper in m_effectMaterialHelpers)
		{
			effectMaterialHelper.gameObject.SetActive(enable);
		}
	}

	private void onCalibrateWeatherGlobalElement(ref Color shadowEdgeColor, ref Color shadowColor, ref Color splitToningShadows, ref Color splitToningHighlights, ref float splitToningBalance)
	{
		if (enable2_calibrateWeatherGlobalElement)
		{
			if (enable2_shadow_edge_color)
			{
				shadowEdgeColor = shadow_edge_color;
			}
			if (enable2_shadow_color)
			{
				shadowColor = shadow_color;
			}
			if (enable2_split_toning_shadows)
			{
				splitToningShadows = split_toning_shadows;
			}
			if (enable2_split_toning_highlights)
			{
				splitToningHighlights = split_toning_highlights;
			}
			if (enable2_split_toning_balance)
			{
				splitToningBalance = split_toning_balance * 100f;
			}
		}
	}

	private void onCalibrateWeatherCharacter(ref Color upperbound, ref Color lowerbound)
	{
		if (enable2_calibrateWeatherCharacter)
		{
			if (enable2_upper_bound)
			{
				upperbound = upper_bound;
			}
			if (enable2_lower_bound)
			{
				lowerbound = lower_bound;
			}
		}
	}

	private void onCalibrateWeatherSkybox(ref AmbientMode ambientMode, ref Color skyColor)
	{
		ambientMode = AmbientMode.Flat;
		if (enable2_calibrateWeatherSkybox && enable2_sky_color)
		{
			skyColor = sky_color;
		}
	}

	private void onCalibrateWeatherSun(ref SunOutput sunOutput)
	{
		if (!enable_calibrateWeatherLightMisc)
		{
			sunOutput.shaftIntensity = 0f;
			sunOutput.lensFlareIntensity = 0f;
		}
	}

	private void onCalibrateWeatherMoon(ref MoonOutput moonOutput)
	{
		if (!enable_calibrateWeatherLightMisc)
		{
			moonOutput.shaftIntensity = 0f;
		}
	}

	private void GetWeatherGlobalElementData(ref Color shadowEdgeColor, ref Color shadowColor, ref Color splitToningShadows, ref Color splitToningHighlights, ref float splitToningBalance)
	{
		shadow_edge_color = shadowEdgeColor;
		shadow_color = shadowColor;
		split_toning_shadows = splitToningShadows;
		split_toning_highlights = splitToningHighlights;
		split_toning_balance = splitToningBalance / 100f;
	}

	private void GetWeatherCharacterData(ref Color upperbound, ref Color lowerbound)
	{
		upper_bound = upperbound;
		lower_bound = lowerbound;
	}

	private void GetWeatherSkyboxData(ref AmbientMode ambientMode, ref Color skyColor)
	{
		sky_color = skyColor;
	}
}
