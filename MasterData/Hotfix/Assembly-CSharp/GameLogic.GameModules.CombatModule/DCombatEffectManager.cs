using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameLogic.GameModules.CombatModule;

public class DCombatEffectManager : IDisposable, DCombatDefine.IFrameUpdator
{
	private enum EnvironmentEffectType
	{
		Abyss,
		TimeStop
	}

	private class EnvironmentEffectChanger
	{
		public EnvironmentEffectType Type;

		public int WeatherIndex;

		public Color? FogColor;

		public float? FogStart;

		public float? FogEnd;

		public Vector4? MagicColor;

		private List<CommonEffect> _listEffect = new List<CommonEffect>();

		private Dictionary<CommonEffect, int> _dictEffectLayer = new Dictionary<CommonEffect, int>();

		private bool _enable = true;

		public void Create(EnvironmentEffectType in_type, int in_weatherIndex)
		{
			Type = in_type;
			WeatherIndex = in_weatherIndex;
		}

		public void SetFog(Color in_fogColor, float in_fogStart, float in_fogEnd)
		{
			FogColor = in_fogColor;
			FogStart = in_fogStart;
			FogEnd = in_fogEnd;
		}

		public void SetMagicColor(Vector4 in_magicColor)
		{
			MagicColor = in_magicColor;
		}

		public void Destroy()
		{
			for (int i = 0; i < _listEffect.Count; i++)
			{
				if (_listEffect.get_Item(i) != null)
				{
					_listEffect.get_Item(i).Term();
				}
			}
		}

		public void AddEffect(CommonEffect in_effect)
		{
			if (!(in_effect == null))
			{
				if (!_listEffect.Contains(in_effect))
				{
					_listEffect.Add(in_effect);
				}
				if (!_dictEffectLayer.ContainsKey(in_effect))
				{
					_dictEffectLayer.Add(in_effect, in_effect.Layer);
				}
			}
		}

		public void RemoveEffect(CommonEffect in_effect)
		{
			if (!(in_effect == null))
			{
				if (_listEffect.Contains(in_effect))
				{
					_listEffect.Remove(in_effect);
				}
				if (_dictEffectLayer.ContainsKey(in_effect))
				{
					_dictEffectLayer.Remove(in_effect);
				}
			}
		}

		public void SetEffectEnable(bool in_enable)
		{
			if (_enable == in_enable)
			{
				return;
			}
			_enable = in_enable;
			for (int i = 0; i < _listEffect.Count; i++)
			{
				if (_listEffect.get_Item(i) != null)
				{
					if (!in_enable)
					{
						Misc.SetLayer(_listEffect.get_Item(i).ArrNodeNeedChangelayer, 31);
					}
					else if (_dictEffectLayer.ContainsKey(_listEffect.get_Item(i)))
					{
						Misc.SetLayer(_listEffect.get_Item(i).ArrNodeNeedChangelayer, _dictEffectLayer.get_Item(_listEffect.get_Item(i)));
					}
				}
			}
		}
	}

	private static readonly float _ENVIRONMENT_SWITCH_TIME_DEFAULT = 0.3f;

	private static readonly float _ENVIRONMENT_SWITCH_TIME_TIME = 0.3f;

	public static float _ENVIRONMENT_SWITCH_TIME_ABYSS_IN_FOG = 0.3f;

	public static float _ENVIRONMENT_SWITCH_TIME_ABYSS_IN_WEATHER = 0.3f;

	public static float _ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_DELAY = 0.5f;

	public static float _ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_FOG = 2.5f;

	public static float _ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_WEATHER = 2f;

	private static readonly int _EFFECT_COMBAT_TIME_SCALE_WEATHER_NODE_INDEX = 2;

	private static readonly string _EFFECT_COMBAT_TIME_SCALE_IN_EFFECT1 = "Prefab/Effect/Effect_Scene_BulletTime_Start";

	private static readonly string _EFFECT_COMBAT_TIME_SCALE_IN_EFFECT2 = "Prefab/Effect/Effect_Scene_BulletTime_Loop";

	private static readonly string _EFFECT_COMBAT_TIME_SCALE_IN_EFFECT3 = "Prefab/Effect/Effect_Scene_BulletTime_End";

	private static readonly Vector4 _EFFECT_COMBAT_TIME_SCALE_MAGIC_COLOR = new Vector4(1f, 1f, 0.3f, 0f);

	private static readonly int _EFFECT_ABYSS_WEATHER_NODE_INDEX = 1;

	private static readonly int _EFFECT_ABYSS_FOG_H = 265;

	private static readonly int _EFFECT_ABYSS_FOG_S = 47;

	private static readonly int _EFFECT_ABYSS_FOG_V = 28;

	private static readonly float _EFFECT_ABYSS_FOG_START = -10f;

	private static readonly float _EFFECT_ABYSS_FOG_END = 20f;

	public static readonly string _EFFECT_ABYSS_NODE_CONTROL = "sce_cloud";

	private static readonly string _EFFECT_ABYSS_IN_EFFECT1 = "Prefab/Effect/Effect_erode_camera_in";

	public static readonly string _EFFECT_ABYSS_IN_EFFECT2 = "Prefab/Effect/Effect_Scene_OtherSpace_camera";

	public static readonly string _EFFECT_ABYSS_IN_EFFECT3 = "Prefab/Effect/Effect_Scene_OtherSpace_Flash01";

	private static readonly string _EFFECT_ABYSS_OUT_EFFECT1 = "Prefab/Effect/Effect_Scene_OtherSpace_camera_death";

	private static readonly string _EFFECT_ABYSS_OUT_EFFECT2 = "Prefab/Effect/Effect_Scene_OtherSpace_End";

	public static readonly string _KEY_MAGIC_COLOR_ENABLE = "_MAGIC_COLOR";

	public static readonly string _KEY_MAGIC_COLOR_SET = "_DyeValue";

	private Action<DCombatDefine.FrameWatch> _updator;

	private Camera _mainCam;

	private RFVolRadialBlur _radialBlurItem;

	private float _radialBlurStartStrength;

	private Color? _oriSceneFogColor;

	private Vector2 _oriSceneFogStartEnd;

	private bool _oriSceneMagicColorEnable;

	private Vector4 _oriSceneMagicColor = new Vector4(0f, 0f, 0f, 0f);

	private int _oriWeatherIndex;

	private Dictionary<CommonEffect, DCombater> _combaterEffects = new Dictionary<CommonEffect, DCombater>();

	private bool _shakeEnabled = true;

	private int _nowShakeTopPriority = int.MinValue;

	private float _nowShakeTopPriorityTime = float.MinValue;

	private int _nowBlurTopPriority = int.MinValue;

	private float _nowBlurTopPriorityTime = float.MinValue;

	private bool _blurEnabled = true;

	private List<EnvironmentEffectChanger> _listEnvironmentEffect = new List<EnvironmentEffectChanger>();

	private bool _isIncombatTimeScaleEffect;

	private bool _isInAbyss;

	private float _changeBegin_fog;

	private Color _changeFrom_fogColor;

	private float _changeFrom_fogStart;

	private float _changeFrom_fogEnd;

	private Color _changeTo_fogColor;

	private float _changeTo_fogStart;

	private float _changeTo_fogEnd;

	private float _changeTime_fog = _ENVIRONMENT_SWITCH_TIME_DEFAULT;

	private float _changeBegin_magicColor;

	private Vector4 _changeFrom_magicColor;

	private Vector4 _changeTo_magicColor;

	private int _nowWeatherIndex;

	private float _changeTime_weather = _ENVIRONMENT_SWITCH_TIME_DEFAULT;

	private bool _endReset;

	private int _efficiencyCounter;

	private bool _openMagicColor;

	private Vector4 _targetColor = new Vector4(1f, 1f, 1f, 0f);

	private List<MagicDyeColor> _magicList = new List<MagicDyeColor>();

	public bool isTestMagic;

	public bool IsIncombatTimeScaleEffect => _isIncombatTimeScaleEffect;

	public bool IsInAbyss => _isInAbyss;

	protected DCombatEffectManager()
	{
		if (MonoSingleton<EffectMgr>.Valid())
		{
			_updator = MonoSingleton<EffectMgr>.Get().EnterOuterUpdate();
		}
		if (MonoSingleton<GameMain>.Valid())
		{
			_mainCam = MonoSingleton<GameMain>.Get().MainCamera;
		}
		if (MonoSingleton<WorldSceneMgr>.Valid())
		{
			Volume currentWorldRenderVolume = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldRenderVolume;
			if (currentWorldRenderVolume != null)
			{
				for (int i = 0; i < currentWorldRenderVolume.profile.components.Count; i++)
				{
					if (currentWorldRenderVolume.profile.components.get_Item(i) is RFVolRadialBlur)
					{
						_radialBlurItem = (RFVolRadialBlur)currentWorldRenderVolume.profile.components.get_Item(i);
						_radialBlurStartStrength = _radialBlurItem.sampleStrength.value;
						_radialBlurItem.sampleStrength.value = 0f;
					}
				}
			}
		}
		SetCombatSceneToEfficiencyMode(in_efficiency: true);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectCreateByEnable>(Callback_EffectCreateByEnable);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectCreateByDisable>(Callback_EffectCreateByDisable);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectShakeEffect>(Callback_EffectShakeEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectBlurEffect>(Callback_EffectBlurEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterEffectRegister>(Callback_CombaterEffectRegister);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterEffectUnregister>(Callback_CombaterEffectUnregister);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectVignetteEffect>(Callback_EffectVignetteEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(Callback_EffectDestroyOnTimeEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(sig_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectSetSceneColor>(sig_EffectSetSceneColor);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectSetSceneColorNormal>(sig_EffectSetSceneColorNormal);
		Singleton<SignalManager>.Get().Subscribe<Signal_EnvironmentEffect_timeStop>(sig_EnvironmentEffect_timeStop);
		Singleton<SignalManager>.Get().Subscribe<Signal_EnvironmentEffect_abyss>(sig_EnvironmentEffect_abyss);
		if (MonoSingleton<GameMain>.Valid())
		{
			Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
			if (mainCamera != null)
			{
				mainCamera.SetRenderFeatureActive("PPAfterRenderingTransparentsSketch", active: false);
			}
		}
	}

	public void Dispose()
	{
		if (MonoSingleton<EffectMgr>.Valid())
		{
			MonoSingleton<EffectMgr>.Get().ExitOuterUpdate();
		}
		EndResetCombatEffectToNormal();
		SetCombatSceneToEfficiencyMode(in_efficiency: false);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectCreateByEnable>(Callback_EffectCreateByEnable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectCreateByDisable>(Callback_EffectCreateByDisable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectShakeEffect>(Callback_EffectShakeEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectBlurEffect>(Callback_EffectBlurEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterEffectRegister>(Callback_CombaterEffectRegister);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterEffectUnregister>(Callback_CombaterEffectUnregister);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectVignetteEffect>(Callback_EffectVignetteEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDestroyOnTimeEnd>(Callback_EffectDestroyOnTimeEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(sig_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectSetSceneColor>(sig_EffectSetSceneColor);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectSetSceneColorNormal>(sig_EffectSetSceneColorNormal);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EnvironmentEffect_timeStop>(sig_EnvironmentEffect_timeStop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EnvironmentEffect_abyss>(sig_EnvironmentEffect_abyss);
	}

	public void ClearAllEffect()
	{
		if (_mainCam != null)
		{
			_mainCam.transform.localPosition = Vector3.zero;
		}
		if (_radialBlurItem != null)
		{
			_radialBlurItem.sampleStrength.value = 0f;
		}
	}

	public void SetCombatSceneToEfficiencyMode(bool in_efficiency)
	{
		if (MonoSingleton<RenderMgr>.Valid())
		{
			_efficiencyCounter += (in_efficiency ? 1 : (-1));
			if (_efficiencyCounter > 0)
			{
				MonoSingleton<RenderMgr>.Get().OverrideGraphicSetting(new RenderMgr.OverrideSetting
				{
					renderTargetScaleRatio = 0.9f,
					disableMSAA = true
				});
			}
			else
			{
				MonoSingleton<RenderMgr>.Get().OverrideGraphicSetting(null);
			}
		}
	}

	public DCombater GetCombaterByEffect(CommonEffect effect)
	{
		if (!_combaterEffects.ContainsKey(effect))
		{
			return null;
		}
		return _combaterEffects.get_Item(effect);
	}

	public void EnableShake(bool value)
	{
		_shakeEnabled = value;
		if (!value && _mainCam != null)
		{
			_mainCam.transform.localPosition = Vector3.zero;
		}
	}

	public void EnableBlur(bool value)
	{
		_blurEnabled = value;
	}

	public int GetTimeScale()
	{
		return 1;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		_updator(time);
		if (!_endReset && !isTestMagic)
		{
			updateEnvironment();
			updateFogChange();
			updateMagicColor();
		}
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}

	public void EndResetCombatEffectToNormal()
	{
		_endReset = true;
		_listEnvironmentEffect.Clear();
		if (_oriSceneFogColor.HasValue)
		{
			RenderSettings.fogColor = _oriSceneFogColor.Value;
			RenderSettings.fogStartDistance = _oriSceneFogStartEnd.x;
			RenderSettings.fogEndDistance = _oriSceneFogStartEnd.y;
		}
		Shader.SetGlobalVector(_KEY_MAGIC_COLOR_SET, new Vector4(0f, 0f, 0f, 0f));
		Shader.DisableKeyword(_KEY_MAGIC_COLOR_ENABLE);
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			MonoSingleton<WeatherMgr>.Get().ChangeWeatherNode(_oriWeatherIndex, 0f);
		}
	}

	private void updateEnvironment()
	{
		for (int i = 0; i < _listEnvironmentEffect.Count; i++)
		{
			_listEnvironmentEffect.get_Item(i).SetEffectEnable(i == 0);
		}
		if (_oriSceneFogColor.HasValue)
		{
			Color value = _oriSceneFogColor.Value;
			float in_start = _oriSceneFogStartEnd.x;
			float in_end = _oriSceneFogStartEnd.y;
			if (_listEnvironmentEffect.Count > 0)
			{
				if (_listEnvironmentEffect.get_Item(0).FogColor.HasValue)
				{
					value = _listEnvironmentEffect.get_Item(0).FogColor.Value;
				}
				if (_listEnvironmentEffect.get_Item(0).FogStart.HasValue)
				{
					in_start = _listEnvironmentEffect.get_Item(0).FogStart.Value;
				}
				if (_listEnvironmentEffect.get_Item(0).FogEnd.HasValue)
				{
					in_end = _listEnvironmentEffect.get_Item(0).FogEnd.Value;
				}
			}
			trySetFog(value, in_start, in_end);
		}
		Vector4 in_color = _oriSceneMagicColor;
		if (_listEnvironmentEffect.Count > 0 && _listEnvironmentEffect.get_Item(0).MagicColor.HasValue)
		{
			in_color = _listEnvironmentEffect.get_Item(0).MagicColor.Value;
		}
		trySetMagicColor(in_color);
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			int in_weatherIndex = _oriWeatherIndex;
			if (_listEnvironmentEffect.Count > 0)
			{
				in_weatherIndex = _listEnvironmentEffect.get_Item(0).WeatherIndex;
			}
			trySetWeather(in_weatherIndex, _changeTime_weather);
		}
	}

	private void updateFogChange()
	{
		if (_changeBegin_fog > 0f)
		{
			float num = (getTime() - _changeBegin_fog) / _changeTime_fog;
			if (num < 1f)
			{
				RenderSettings.fogColor = new Color(Mathf.Lerp(_changeFrom_fogColor.r, _changeTo_fogColor.r, num), Mathf.Lerp(_changeFrom_fogColor.g, _changeTo_fogColor.g, num), Mathf.Lerp(_changeFrom_fogColor.b, _changeTo_fogColor.b, num));
				RenderSettings.fogStartDistance = Mathf.Lerp(_changeFrom_fogStart, _changeTo_fogStart, num);
				RenderSettings.fogEndDistance = Mathf.Lerp(_changeFrom_fogEnd, _changeTo_fogEnd, num);
			}
			else
			{
				_changeBegin_fog = 0f;
				RenderSettings.fogColor = _changeTo_fogColor;
				RenderSettings.fogStartDistance = _changeTo_fogStart;
				RenderSettings.fogEndDistance = _changeTo_fogEnd;
			}
		}
	}

	private void sig_EffectSetSceneColorNormal(bool isOpen, MagicDyeColor magic)
	{
		if (isOpen)
		{
			Shader.EnableKeyword(_KEY_MAGIC_COLOR_ENABLE);
			if (_magicList.Find((MagicDyeColor x) => x.alias == magic.alias) == null)
			{
				_magicList.Add(magic);
			}
		}
		else
		{
			_magicList.Remove(magic);
		}
		_openMagicColor = _magicList.Count > 0;
	}

	private void RefreshBackwardTargetColor(bool inStage)
	{
		if (!_openMagicColor)
		{
			_targetColor = (inStage ? new Vector4(0f, 0f, 1f, 0f) : ((Vector4)Vector3.one));
		}
	}

	private void DoMagic(MagicDyeColor magic)
	{
		float? param = magic.GetParam(MagicDyeColor.ParamType.Hue, _targetColor.x);
		if (param.HasValue)
		{
			_targetColor.x += param.Value;
		}
		float? param2 = magic.GetParam(MagicDyeColor.ParamType.Saturation, _targetColor.y);
		if (param2.HasValue)
		{
			_targetColor.y *= param2.Value;
		}
		float? param3 = magic.GetParam(MagicDyeColor.ParamType.Intensity, _targetColor.z);
		if (param3.HasValue)
		{
			_targetColor.z *= param3.Value;
		}
	}

	private void updateMagicColor()
	{
		_targetColor = new Vector4(1f, 1f, 1f, 0f);
		if (_magicList.Count == 0)
		{
			Shader.SetGlobalVector(_KEY_MAGIC_COLOR_SET, _targetColor);
			return;
		}
		int num = 0;
		MagicDyeColor magicDyeColor = null;
		for (int num2 = _magicList.Count - 1; num2 >= 0; num2--)
		{
			MagicDyeColor magicDyeColor2 = _magicList.get_Item(num2);
			magicDyeColor2.Tick(Time.deltaTime);
			if (magicDyeColor2.priority == 0)
			{
				DoMagic(magicDyeColor2);
			}
			else if (magicDyeColor2.priority > num)
			{
				magicDyeColor = magicDyeColor2;
			}
		}
		if (magicDyeColor != null)
		{
			DoMagic(magicDyeColor);
		}
		Shader.SetGlobalVector(_KEY_MAGIC_COLOR_SET, _targetColor);
	}

	private void trySetFog(Color in_color, float in_start, float in_end)
	{
		Color color = RenderSettings.fogColor;
		float in_v = RenderSettings.fogStartDistance;
		float in_v2 = RenderSettings.fogEndDistance;
		if (_changeBegin_fog > 0f)
		{
			color = _changeTo_fogColor;
			in_v = _changeTo_fogStart;
			in_v2 = _changeTo_fogEnd;
		}
		if (in_color != color || !in_start.AlmostSame(in_v) || !in_end.AlmostSame(in_v2))
		{
			_changeFrom_fogColor = RenderSettings.fogColor;
			_changeFrom_fogStart = RenderSettings.fogStartDistance;
			_changeFrom_fogEnd = RenderSettings.fogEndDistance;
			_changeTo_fogColor = in_color;
			_changeTo_fogStart = in_start;
			_changeTo_fogEnd = in_end;
			_changeBegin_fog = getTime();
		}
	}

	private void trySetMagicColor(Vector4 in_color)
	{
		Vector4 vector = Shader.GetGlobalVector(_KEY_MAGIC_COLOR_SET);
		if (_changeBegin_magicColor > 0f)
		{
			vector = _changeTo_magicColor;
		}
		if (in_color != vector)
		{
			_changeFrom_magicColor = Shader.GetGlobalVector(_KEY_MAGIC_COLOR_SET);
			_changeTo_magicColor = in_color;
			_changeBegin_magicColor = getTime();
		}
	}

	private void trySetWeather(int in_weatherIndex, float in_switchTime)
	{
		if (MonoSingleton<WeatherMgr>.Valid() && _nowWeatherIndex != in_weatherIndex)
		{
			_nowWeatherIndex = in_weatherIndex;
			MonoSingleton<WeatherMgr>.Get().ChangeWeatherNode(_nowWeatherIndex, in_switchTime);
		}
	}

	private float getTime()
	{
		return Time.realtimeSinceStartup;
	}

	private void addEnvironmentEffectChanger(EnvironmentEffectChanger in_eec)
	{
		if (in_eec == null)
		{
			return;
		}
		for (int i = 0; i < _listEnvironmentEffect.Count; i++)
		{
			if (_listEnvironmentEffect.get_Item(i).Type == in_eec.Type)
			{
				return;
			}
		}
		int num = 0;
		for (int j = 0; j < _listEnvironmentEffect.Count && in_eec.Type <= _listEnvironmentEffect.get_Item(j).Type; j++)
		{
			num++;
		}
		_listEnvironmentEffect.Insert(num, in_eec);
	}

	private void removeEnvironmentEffectChanger(EnvironmentEffectType in_type)
	{
		for (int i = 0; i < _listEnvironmentEffect.Count; i++)
		{
			EnvironmentEffectChanger environmentEffectChanger = _listEnvironmentEffect.get_Item(i);
			if (environmentEffectChanger.Type == in_type)
			{
				environmentEffectChanger.Destroy();
				_listEnvironmentEffect.RemoveAt(i);
				break;
			}
		}
	}

	private void Callback_EffectCreateByEnable(CommonEffect effect, CommonEffect parent)
	{
		if (parent is DCombatBulletSkill dCombatBulletSkill)
		{
			DCombaterEffectModifier component = effect.GetComponent<DCombaterEffectModifier>();
			if (component != null)
			{
				component.SetCombater(dCombatBulletSkill.Instigator?.combater);
			}
		}
	}

	private void Callback_EffectCreateByDisable(CommonEffect effect, CommonEffect parent)
	{
		if (_combaterEffects.TryGetValue(parent, out var value))
		{
			value.Find<Combat_EffectInitByParent>()?.Invoke(effect, parent);
		}
	}

	private void Callback_EffectShakeEffect(EffectShake effect, Vector3 pos)
	{
		if (_shakeEnabled && !(effect == null) && !(effect.Owner == null) && _combaterEffects.ContainsKey(effect.Owner) && (!_combaterEffects.get_Item(effect.Owner).IsSupporter || MonoSingleton<VGMain>.Get().InDevPlay) && effect.ShakePriority >= _nowShakeTopPriority && (effect.ShakePriority != _nowShakeTopPriority || !(effect.EnableTime < _nowShakeTopPriorityTime)))
		{
			_nowShakeTopPriority = effect.ShakePriority;
			_nowShakeTopPriorityTime = effect.EnableTime;
			if (effect.End)
			{
				_nowShakeTopPriority = int.MinValue;
				_nowShakeTopPriorityTime = float.MinValue;
			}
			if (_mainCam != null)
			{
				_mainCam.transform.localPosition = pos;
			}
		}
	}

	public void ClearBlurEffect()
	{
		if (!(_radialBlurItem == null))
		{
			_radialBlurItem.sampleStrength.value = 0f;
			_radialBlurItem.radialCenterX.value = 0f;
			_radialBlurItem.radialCenterY.value = 0f;
			_radialBlurItem.sampleDist.value = 0f;
		}
	}

	private void Callback_EffectBlurEffect(EffectBlur effect, float intensity)
	{
		if (MonoSingleton<EffectMgr>.Get().BtPause || !_blurEnabled || effect == null || effect.Owner == null || !_combaterEffects.ContainsKey(effect.Owner) || (_combaterEffects.get_Item(effect.Owner).IsSupporter && !MonoSingleton<VGMain>.Get().InDevPlay) || effect.BlurPriority < _nowBlurTopPriority || (effect.BlurPriority == _nowBlurTopPriority && effect.EnableTime < _nowBlurTopPriorityTime))
		{
			return;
		}
		_nowBlurTopPriority = effect.BlurPriority;
		_nowBlurTopPriorityTime = effect.EnableTime;
		if (effect.End)
		{
			_nowBlurTopPriority = int.MinValue;
			_nowBlurTopPriorityTime = float.MinValue;
		}
		if (!(_radialBlurItem != null) || !(_mainCam != null))
		{
			return;
		}
		Vector2 vector = new Vector2(0.5f, 0.5f);
		if (effect.BlurCenterOnPlayer)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater != null && validCombater.BindChar != null)
			{
				vector = _mainCam.WorldToViewportPoint(validCombater.BindChar.Position);
			}
		}
		if (!intensity.AlmostZero())
		{
			_radialBlurItem.sampleStrength.value = _radialBlurStartStrength;
		}
		else
		{
			_radialBlurItem.sampleStrength.value = 0f;
		}
		_radialBlurItem.radialCenterX.value = vector.x;
		_radialBlurItem.radialCenterY.value = vector.y;
		_radialBlurItem.sampleDist.value = intensity;
	}

	private void Callback_CombaterEffectRegister(CommonEffect eff, DCombater combater)
	{
		_combaterEffects.set_Item(eff, combater);
	}

	private void Callback_CombaterEffectUnregister(CommonEffect eff)
	{
		_combaterEffects.Remove(eff);
	}

	private void Callback_EffectVignetteEffect(EffectVignette effect, float intensity)
	{
	}

	private void Callback_EffectDestroyOnTimeEnd(CommonEffect effect)
	{
		if (effect != null)
		{
			for (int i = 0; i < _listEnvironmentEffect.Count; i++)
			{
				_listEnvironmentEffect.get_Item(i).RemoveEffect(effect);
			}
		}
	}

	private void sig_EnvironmentEffect_timeStop(bool in_on)
	{
		if (_endReset || _isIncombatTimeScaleEffect == in_on)
		{
			return;
		}
		_isIncombatTimeScaleEffect = in_on;
		Singleton<SignalManager>.Get().Find<Signal_Combat__DodgeTimeStopOn>()?.Invoke(_isIncombatTimeScaleEffect);
		_changeTime_fog = _ENVIRONMENT_SWITCH_TIME_TIME;
		_changeTime_weather = _ENVIRONMENT_SWITCH_TIME_TIME;
		if (in_on)
		{
			EnvironmentEffectChanger environmentEffectChanger = new EnvironmentEffectChanger();
			environmentEffectChanger.Create(EnvironmentEffectType.TimeStop, _EFFECT_COMBAT_TIME_SCALE_WEATHER_NODE_INDEX);
			environmentEffectChanger.SetMagicColor(_EFFECT_COMBAT_TIME_SCALE_MAGIC_COLOR);
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
			{
				validCombater.CreateEffect(_EFFECT_COMBAT_TIME_SCALE_IN_EFFECT1, "", validCombater.BindChar.ActiveModel[EnumEffectBindPoint.v_root.ToString()], followPos: true, followRot: false, DCombatDefine.EffectSource.None);
				CommonEffect commonEffect = validCombater.CreateEffect(_EFFECT_COMBAT_TIME_SCALE_IN_EFFECT2, "", validCombater.BindChar.ActiveModel[EnumEffectBindPoint.v_root.ToString()], followPos: false, followRot: false, DCombatDefine.EffectSource.None);
				if (commonEffect != null)
				{
					environmentEffectChanger.AddEffect(commonEffect);
				}
			}
			environmentEffectChanger.SetEffectEnable(in_enable: false);
			addEnvironmentEffectChanger(environmentEffectChanger);
			if (!_oriSceneMagicColorEnable)
			{
				RefreshBackwardTargetColor(inStage: true);
				Shader.EnableKeyword(_KEY_MAGIC_COLOR_ENABLE);
			}
		}
		else
		{
			DCombater validCombater2 = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater2 != null && validCombater2.BindChar != null && validCombater2.BindChar.ActiveModel != null)
			{
				validCombater2.CreateEffect(_EFFECT_COMBAT_TIME_SCALE_IN_EFFECT3, "", validCombater2.BindChar.ActiveModel[EnumEffectBindPoint.v_root.ToString()], followPos: true, followRot: false, DCombatDefine.EffectSource.None);
			}
			removeEnvironmentEffectChanger(EnvironmentEffectType.TimeStop);
			if (!_oriSceneMagicColorEnable)
			{
				RefreshBackwardTargetColor(inStage: false);
				if (!_openMagicColor)
				{
					Shader.DisableKeyword(_KEY_MAGIC_COLOR_ENABLE);
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_World__NodeControl>()?.Invoke(_EFFECT_ABYSS_NODE_CONTROL, !in_on);
	}

	private void sig_EnvironmentEffect_abyss(bool in_on)
	{
		if (_endReset || _isInAbyss == in_on)
		{
			return;
		}
		_isInAbyss = in_on;
		_changeTime_fog = (in_on ? _ENVIRONMENT_SWITCH_TIME_ABYSS_IN_FOG : _ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_FOG);
		_changeTime_weather = (in_on ? _ENVIRONMENT_SWITCH_TIME_ABYSS_IN_WEATHER : _ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_WEATHER);
		if (in_on)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(1, 0, "");
			EnvironmentEffectChanger environmentEffectChanger = new EnvironmentEffectChanger();
			environmentEffectChanger.Create(EnvironmentEffectType.Abyss, _EFFECT_ABYSS_WEATHER_NODE_INDEX);
			environmentEffectChanger.SetFog(Misc.GetHsvColor(_EFFECT_ABYSS_FOG_H, _EFFECT_ABYSS_FOG_S, _EFFECT_ABYSS_FOG_V), _EFFECT_ABYSS_FOG_START, _EFFECT_ABYSS_FOG_END);
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
			{
				CommonEffect commonEffect = validCombater.CreateEffect(_EFFECT_ABYSS_IN_EFFECT3, "", validCombater.BindChar.ActiveModel[EnumEffectBindPoint.v_root.ToString()], followPos: true, followRot: false, DCombatDefine.EffectSource.None);
				if (commonEffect != null)
				{
					environmentEffectChanger.AddEffect(commonEffect);
				}
			}
			if (MonoSingleton<GameMain>.Valid() && MonoSingleton<EffectMgr>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
			{
				MonoSingleton<EffectMgr>.Get().PlayEffect(_EFFECT_ABYSS_IN_EFFECT1, MonoSingleton<GameMain>.Get().MainCamera.transform);
				CommonEffect commonEffect2 = MonoSingleton<EffectMgr>.Get().PlayEffect(_EFFECT_ABYSS_IN_EFFECT2, MonoSingleton<GameMain>.Get().MainCamera.transform);
				if (commonEffect2 != null)
				{
					environmentEffectChanger.AddEffect(commonEffect2);
				}
			}
			environmentEffectChanger.SetEffectEnable(in_enable: false);
			addEnvironmentEffectChanger(environmentEffectChanger);
			Singleton<SignalManager>.Get().Find<Signal_World__NodeControl>()?.Invoke(_EFFECT_ABYSS_NODE_CONTROL, !in_on);
			return;
		}
		GameTimer.Create(_ENVIRONMENT_SWITCH_TIME_ABYSS_OUT_DELAY, null, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(1, 1, "");
			removeEnvironmentEffectChanger(EnvironmentEffectType.Abyss);
			if (MonoSingleton<GameMain>.Valid() && MonoSingleton<EffectMgr>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
			{
				MonoSingleton<EffectMgr>.Get().PlayEffect(_EFFECT_ABYSS_OUT_EFFECT1, MonoSingleton<GameMain>.Get().MainCamera.transform);
				CommonEffect commonEffect3 = MonoSingleton<EffectMgr>.Get().PlayEffect(_EFFECT_ABYSS_OUT_EFFECT2, null);
				if (commonEffect3 != null)
				{
					Character target = Singleton<CharacterManager>.Get().Target;
					if (target != null)
					{
						commonEffect3.transform.position = target.Position;
					}
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_World__NodeControl>()?.Invoke(_EFFECT_ABYSS_NODE_CONTROL, !in_on);
		});
	}

	private void sig_WorldLoadEnd(int in_id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		if (MonoSingleton<WeatherMgr>.Valid())
		{
			_oriWeatherIndex = 0;
			List<WeatherNode> weatherNodeList = MonoSingleton<WeatherMgr>.Get().weatherNodeList;
			if (weatherNodeList != null && _oriWeatherIndex >= 0 && _oriWeatherIndex < weatherNodeList.Count && weatherNodeList.get_Item(_oriWeatherIndex) != null)
			{
				WeatherNode weatherNode = weatherNodeList.get_Item(_oriWeatherIndex);
				_oriSceneFogColor = weatherNode.fogColor;
				_oriSceneFogStartEnd = new Vector2(weatherNode.fogStartDistance, weatherNode.fogEndDistance);
			}
		}
	}

	private void sig_EffectSetSceneColor(float hue, float sat, float intensity)
	{
	}
}
