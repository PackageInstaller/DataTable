using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Manager.GamepadLight;

public sealed class GamepadLightPattern
{
	private static readonly Dictionary<int, GamepadLightPattern> s_patternCache = new Dictionary<int, GamepadLightPattern>();

	private static readonly Dictionary<(int heroId, int lightId), GamepadLightPattern> s_mainHeroPatternCache = new Dictionary<(int, int), GamepadLightPattern>();

	private static readonly Dictionary<int, AnimationCurve> s_brightnessCurveCache = new Dictionary<int, AnimationCurve>();

	private Color _color;

	private readonly AnimationCurve _brightnessOverTime;

	public int Id { get; }

	public float duration { get; }

	public bool loop { get; }

	public GamepadLightBlendMode blendMode { get; }

	public GamepadLightRetriggerMode retriggerMode { get; }

	public int maxStackCount { get; }

	private GamepadLightPattern(int id, float duration, bool loop, GamepadLightBlendMode blendMode, GamepadLightRetriggerMode retriggerMode, int maxStackCount, Color color, AnimationCurve brightnessOverTime)
	{
		Id = id;
		this.duration = Mathf.Max(0.01f, duration);
		this.loop = loop;
		this.blendMode = blendMode;
		this.retriggerMode = retriggerMode;
		this.maxStackCount = Mathf.Max(1, maxStackCount);
		_color = color;
		_brightnessOverTime = brightnessOverTime;
	}

	public static GamepadLightPattern Create(int lightId)
	{
		if (s_patternCache.TryGetValue(lightId, out var value))
		{
			return value;
		}
		TDGamepadLight data = TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetData(lightId);
		if (data.id != lightId || string.IsNullOrEmpty(data.curve))
		{
			Debug.LogError($"[GamepadLight] TDGamepadLight not found or curve is empty. id={lightId}");
			return null;
		}
		if (!int.TryParse(data.curve, out var result))
		{
			Debug.LogError($"[GamepadLight] Invalid curve id '{data.curve}' in TDGamepadLight. id={lightId}");
			return null;
		}
		TDGamepadLightCurve data2 = TDBaseTable<TDGamepadLightCurveTable, TDGamepadLightCurve, int>.GetData(result);
		if (data2.id != result || string.IsNullOrEmpty(data2.path))
		{
			Debug.LogError($"[GamepadLight] TDGamepadLightCurve not found or path is empty. id={result}");
			return null;
		}
		AnimationCurve brightnessCurve = GetBrightnessCurve(data2);
		if (brightnessCurve == null)
		{
			return null;
		}
		GamepadLightPattern gamepadLightPattern = new GamepadLightPattern(data.id, data.duration, data.loop != 0, ToBlendMode(data.blend), ToRetriggerMode(data.retrigger), data.maxStackCount, CreateColor(data.color), brightnessCurve);
		s_patternCache.Add(lightId, gamepadLightPattern);
		return gamepadLightPattern;
	}

	public static GamepadLightPattern CreateForMainHero(int heroId, int lightId, Color color)
	{
		color.a = 1f;
		(int, int) key = (heroId, lightId);
		if (s_mainHeroPatternCache.TryGetValue(key, out var value))
		{
			value._color = color;
			return value;
		}
		GamepadLightPattern gamepadLightPattern = Create(lightId);
		if (gamepadLightPattern == null)
		{
			return null;
		}
		GamepadLightPattern gamepadLightPattern2 = new GamepadLightPattern(gamepadLightPattern.Id, gamepadLightPattern.duration, gamepadLightPattern.loop, gamepadLightPattern.blendMode, gamepadLightPattern.retriggerMode, gamepadLightPattern.maxStackCount, color, gamepadLightPattern._brightnessOverTime);
		s_mainHeroPatternCache.set_Item(key, gamepadLightPattern2);
		return gamepadLightPattern2;
	}

	public static void ClearCache()
	{
		s_patternCache.Clear();
		s_mainHeroPatternCache.Clear();
		s_brightnessCurveCache.Clear();
	}

	public void Evaluate(float phase, out Color color, out float brightness)
	{
		phase = Mathf.Clamp01(phase);
		color = _color;
		brightness = Mathf.Clamp01(_brightnessOverTime.Evaluate(phase));
	}

	private static GamepadLightRetriggerMode ToRetriggerMode(int value)
	{
		return value switch
		{
			1 => GamepadLightRetriggerMode.Stack, 
			2 => GamepadLightRetriggerMode.Ignore, 
			_ => GamepadLightRetriggerMode.Restart, 
		};
	}

	private static GamepadLightBlendMode ToBlendMode(int value)
	{
		return value switch
		{
			1 => GamepadLightBlendMode.Additive, 
			2 => GamepadLightBlendMode.BrightnessBoost, 
			_ => GamepadLightBlendMode.Override, 
		};
	}

	private static AnimationCurve GetBrightnessCurve(TDGamepadLightCurve curveData)
	{
		if (s_brightnessCurveCache.TryGetValue(curveData.id, out var value))
		{
			return value;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GamepadLightBrightnessCurve>(curveData.path, EAssetOperationModule.None);
		GamepadLightBrightnessCurve asset = assetOperation.GetAsset<GamepadLightBrightnessCurve>();
		if (asset == null || asset.curve == null)
		{
			Debug.LogError("[GamepadLight] Failed to load brightness curve. path=" + curveData.path);
			assetOperation.Dispose();
			return null;
		}
		AnimationCurve animationCurve = new AnimationCurve(asset.curve.keys)
		{
			preWrapMode = asset.curve.preWrapMode,
			postWrapMode = asset.curve.postWrapMode
		};
		assetOperation.Dispose();
		s_brightnessCurveCache.Add(curveData.id, animationCurve);
		return animationCurve;
	}

	private static Color CreateColor(List<int> rgbValues)
	{
		if (rgbValues == null || rgbValues.Count < 3)
		{
			Debug.LogError("[GamepadLight] TDGamepadLight.color requires [R,G,B]. Falling back to white.");
			return Color.white;
		}
		return new Color((float)Mathf.Clamp(rgbValues.get_Item(0), 0, 255) / 255f, (float)Mathf.Clamp(rgbValues.get_Item(1), 0, 255) / 255f, (float)Mathf.Clamp(rgbValues.get_Item(2), 0, 255) / 255f, 1f);
	}
}
