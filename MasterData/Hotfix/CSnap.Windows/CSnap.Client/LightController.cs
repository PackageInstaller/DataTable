using System;
using CSnap.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;
using cfg.common;

namespace CSnap.Client;

public class LightController : MonoBehaviour
{
	[SerializeField]
	private Light mainLight;

	[FormerlySerializedAs("backLight")]
	[SerializeField]
	private Light[] backLights;

	[SerializeField]
	private Light[] spotLights;

	[SerializeField]
	private Volume lightVolume;

	[SerializeField]
	private eLightMode curLightMode;

	private bool _useAutoBackLight;

	private void OnEnable()
	{
		Signals.Get<SceneLightChange>().AddListener(ChangeLightById);
		Signals.Get<SceneLightReset>().AddListener(RefreshLight);
		Signals.Get<SceneLightBackLightShow>().AddListener(SetBackLightShow);
		SetTimelineLights();
	}

	private void OnDisable()
	{
		Signals.Get<SceneLightChange>().RemoveListener(ChangeLightById);
		Signals.Get<SceneLightReset>().RemoveListener(RefreshLight);
		Signals.Get<SceneLightBackLightShow>().RemoveListener(SetBackLightShow);
		MonoSingleton<TimelineManager>.Instance.ClearLightSettings();
	}

	public void SetTimelineLights()
	{
		MonoSingleton<TimelineManager>.Instance.SetLightSettings(mainLight, backLights);
	}

	private void ChangeLightById(eLightMode mode)
	{
		if (mode != curLightMode || mode == eLightMode.Default)
		{
			curLightMode = mode;
			RefreshLight();
		}
	}

	private void RefreshLight()
	{
		SceneLightGroupConfig sceneLightGroupConfig = PbConfigManager.GetTables().TbSceneLightGroupConfig.Get((int)curLightMode);
		if (sceneLightGroupConfig == null)
		{
			return;
		}
		Signals.Get<UpdateFogHeightEndSignal>().Dispatch(sceneLightGroupConfig.FogHeightEnd);
		if (lightVolume != null)
		{
			if (lightVolume.profile.TryGet<Tonemapping>(out var component))
			{
				component.mode.value = (TonemappingMode)sceneLightGroupConfig.TMapMode;
			}
			if (lightVolume.profile.TryGet<ColorAdjustments>(out var component2))
			{
				component2.postExposure.value = sceneLightGroupConfig.ColAdjPostExposure;
				component2.contrast.overrideState = sceneLightGroupConfig.ColAdjContrast;
				if (sceneLightGroupConfig.ColAdjContrast)
				{
					component2.contrast.value = sceneLightGroupConfig.ColAdjContrastValue;
				}
			}
			if (lightVolume.profile.TryGet<ShadowsMidtonesHighlights>(out var component3))
			{
				Vector4 value = component3.shadows.value;
				value.w = sceneLightGroupConfig.SMHShadows;
				component3.shadows.value = value;
				value = component3.midtones.value;
				value.w = sceneLightGroupConfig.SMHMidtones;
				component3.midtones.value = value;
				value = component3.highlights.value;
				value.w = sceneLightGroupConfig.SMHHighlights;
				component3.highlights.value = value;
			}
			if (lightVolume.profile.TryGet<Vignette>(out var component4))
			{
				component4.intensity.value = sceneLightGroupConfig.VignetteIntensity;
				component4.smoothness.value = sceneLightGroupConfig.VignetteSmoothness;
			}
			if (lightVolume.profile.TryGet<ColorCurves>(out var component5))
			{
				component5.active = sceneLightGroupConfig.ColorCurves;
			}
			if (lightVolume.profile.TryGet<SceneUber>(out var component6))
			{
				if (sceneLightGroupConfig.SceneUColor.Length >= 3)
				{
					float sceneUColorIntensity = sceneLightGroupConfig.SceneUColorIntensity;
					float num = MathF.Pow(2f, sceneUColorIntensity);
					Color value2 = (Color)ConvertToColor(sceneLightGroupConfig.SceneUColor) * num;
					component6.sceneColorUber.value = value2;
				}
				if (sceneLightGroupConfig.SceneUPlanerRColor.Length >= 3)
				{
					float sceneUPlanerRColorIntensity = sceneLightGroupConfig.SceneUPlanerRColorIntensity;
					float num2 = MathF.Pow(2f, sceneUPlanerRColorIntensity);
					Color value3 = (Color)ConvertToColor(sceneLightGroupConfig.SceneUPlanerRColor) * num2;
					component6.planerReflectionColorUber.value = value3;
				}
			}
			if (lightVolume.profile.TryGet<BloomExt>(out var component7))
			{
				component7.intensity.value = sceneLightGroupConfig.BloomIntensity;
				component7.clamp.value = sceneLightGroupConfig.BloomClamp;
			}
			if (lightVolume.profile.TryGet<DepthOfField>(out var component8))
			{
				component8.active = sceneLightGroupConfig.DepthOfField;
			}
		}
		ChangeLightById(mainLight, sceneLightGroupConfig.MainLight, out var _);
		ChangeBackLightGrp(sceneLightGroupConfig);
		if (spotLights == null)
		{
			return;
		}
		for (int i = 0; i < spotLights.Length; i++)
		{
			if (!(spotLights[i] == null))
			{
				if (sceneLightGroupConfig.SpotLightGroup.Count > i)
				{
					ChangeLightById(spotLights[i], sceneLightGroupConfig.SpotLightGroup.get_Item(i), out var _);
				}
				else
				{
					UIUtils.SetActive(spotLights[i].gameObject, flag: false);
				}
			}
		}
		if (sceneLightGroupConfig.SpotLightGroup.Count > spotLights.Length)
		{
			Debug.LogError($"[LightController] TbSceneLightGroupConfig配置错误, Id:{curLightMode} SpotLightGroup.");
		}
	}

	private void ChangeLightById(Light target, int lightId, out bool controlColor)
	{
		controlColor = false;
		if (target == null)
		{
			return;
		}
		LightEffectConfig lightEffectConfig = PbConfigManager.GetTables().TbLightEffectConfig.Get(lightId);
		if (lightEffectConfig == null)
		{
			UIUtils.SetActive(target.gameObject, flag: false);
			Debug.LogError($"[LightController] TbLightEffectConfig配置错误, Id:{lightId}不存在.");
		}
		UIUtils.SetActive(target.gameObject, flag: true);
		if (lightEffectConfig.LightColor.Length >= 3)
		{
			target.color = ConvertToColor(lightEffectConfig.LightColor);
			controlColor = true;
		}
		target.intensity = lightEffectConfig.LightIntensity;
		if (Enum.IsDefined(typeof(LightRenderMode), lightEffectConfig.LightRenderMode))
		{
			target.renderMode = (LightRenderMode)lightEffectConfig.LightRenderMode;
		}
		if (lightEffectConfig.LightCullingMask != null && lightEffectConfig.LightCullingMask.Count > 0)
		{
			int num = 0;
			if (lightEffectConfig.LightCullingMask.get_Item(0) >= 0)
			{
				for (int i = 0; i < lightEffectConfig.LightCullingMask.Count; i++)
				{
					num |= 1 << lightEffectConfig.LightCullingMask.get_Item(i);
				}
			}
			else
			{
				num = -1;
				for (int j = 0; j < lightEffectConfig.LightCullingMask.Count; j++)
				{
					num ^= 1 << lightEffectConfig.LightCullingMask.get_Item(j);
				}
			}
			target.cullingMask = num;
		}
		if (Enum.IsDefined(typeof(LightShadows), lightEffectConfig.LightShadowType))
		{
			target.shadows = (LightShadows)lightEffectConfig.LightShadowType;
		}
		if (target.type == LightType.Point)
		{
			if (lightEffectConfig.LightPosition != null && lightEffectConfig.LightPosition.Length >= 3)
			{
				target.transform.position = new Vector3(lightEffectConfig.LightPosition[0], lightEffectConfig.LightPosition[1], lightEffectConfig.LightPosition[2]);
			}
			target.range = lightEffectConfig.LightRange;
		}
		else if (lightEffectConfig.LightRotation != null && lightEffectConfig.LightRotation.Length >= 3)
		{
			target.transform.rotation = Quaternion.Euler(lightEffectConfig.LightRotation[0], lightEffectConfig.LightRotation[1], lightEffectConfig.LightRotation[2]);
		}
	}

	private void ChangeBackLightGrp(SceneLightGroupConfig config)
	{
		if (backLights == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < backLights.Length; i++)
		{
			if (!(backLights[i] == null))
			{
				if (config.BackLightGroup.Count > i)
				{
					ChangeLightById(backLights[i], config.BackLightGroup.get_Item(i), out var controlColor);
					flag |= controlColor;
				}
				else
				{
					UIUtils.SetActive(backLights[i].gameObject, flag: false);
				}
				_useAutoBackLight = !flag;
				Signals.Get<SceneBackLightAutoChange>().Dispatch(_useAutoBackLight);
			}
		}
		if (config.BackLightGroup.Count > backLights.Length)
		{
			Debug.LogError($"[LightController] TbSceneLightGroupConfig配置错误, Id:{curLightMode} BackLightGroup数量超过配置上限.");
		}
	}

	private Color32 ConvertToColor(int[] colorParam)
	{
		Color32 result;
		if (colorParam.Length >= 4)
		{
			result = new Color32((byte)colorParam[0], (byte)colorParam[1], (byte)colorParam[2], (byte)colorParam[3]);
		}
		else
		{
			result = ((colorParam.Length != 3) ? default(Color32) : new Color32((byte)colorParam[0], (byte)colorParam[1], (byte)colorParam[2], byte.MaxValue));
		}
		return result;
	}

	private void SetBackLightShow(bool showBackList)
	{
		if (showBackList)
		{
			SceneLightGroupConfig sceneLightGroupConfig = PbConfigManager.GetTables().TbSceneLightGroupConfig.Get((int)curLightMode);
			if (sceneLightGroupConfig != null)
			{
				ChangeBackLightGrp(sceneLightGroupConfig);
			}
		}
		else
		{
			if (backLights == null || !_useAutoBackLight)
			{
				return;
			}
			SceneLightGroupConfig sceneLightGroupConfig2 = PbConfigManager.GetTables().TbSceneLightGroupConfig.Get(0);
			if (sceneLightGroupConfig2 != null)
			{
				for (int i = 0; i < backLights.Length; i++)
				{
					if (!(backLights[i] == null))
					{
						if (sceneLightGroupConfig2.BackLightGroup.Count > i)
						{
							ChangeLightById(backLights[i], sceneLightGroupConfig2.BackLightGroup.get_Item(i), out var _);
						}
						else
						{
							UIUtils.SetActive(backLights[i].gameObject, flag: false);
						}
					}
				}
			}
			_useAutoBackLight = false;
			Signals.Get<SceneBackLightAutoChange>().Dispatch(_useAutoBackLight);
		}
	}
}
