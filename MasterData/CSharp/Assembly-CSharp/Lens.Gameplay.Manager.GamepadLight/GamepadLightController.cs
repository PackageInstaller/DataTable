using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Manager.GamepadLight;

public sealed class GamepadLightController : MonoBehaviour
{
	private sealed class LightInstance
	{
		private float _elapsed;

		public GamepadLightPattern Pattern { get; private set; }

		public float Phase { get; private set; }

		public float Duration => Pattern.duration;

		public bool IsFinished
		{
			get
			{
				if (!Pattern.loop)
				{
					return _elapsed >= Duration;
				}
				return false;
			}
		}

		public void Reset(GamepadLightPattern pattern, float phase)
		{
			Pattern = pattern;
			Phase = phase;
			_elapsed = 0f;
		}

		public void Restart()
		{
			_elapsed = 0f;
			Phase = 0f;
		}

		public void Tick(float deltaTime)
		{
			_elapsed += deltaTime;
			Phase = (Pattern.loop ? Mathf.Repeat(Phase + deltaTime / Duration, 1f) : Mathf.Clamp01(_elapsed / Duration));
		}

		public void Sample(out Color color, out float brightness)
		{
			Pattern.Evaluate(Phase, out color, out brightness);
		}
	}

	private static GamepadLightController s_instance;

	private const int MaxLightInstancePoolSize = 16;

	private readonly List<LightInstance> _overlays = new List<LightInstance>();

	private readonly Stack<LightInstance> _lightInstancePool = new Stack<LightInstance>();

	private IGamepadLightOutput _output;

	private Gamepad _gamepad;

	private LightInstance _baseLight;

	private Color _lastOutputColor = Color.black;

	private float _lastOutputBrightness;

	public GamepadLightPlatform? Platform { get; private set; }

	public static bool TryGetDebugState(out GamepadLightDebugState state)
	{
		if (s_instance == null)
		{
			state = default;
			return false;
		}
		state = s_instance.CreateDebugState();
		return true;
	}

	private static GamepadLightController GetInstance()
	{
		if (s_instance == null)
		{
			s_instance = new GameObject("[Gamepad Light Controller]").AddComponent<GamepadLightController>();
		}
		return s_instance;
	}

	private void Awake()
	{
		if (s_instance != null && s_instance != this)
		{
			Object.Destroy(gameObject);
			return;
		}
		s_instance = this;
		Object.DontDestroyOnLoad(gameObject);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RefreshOutput();
	}

	private void OnDestroy()
	{
		if (s_instance == this)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			_output?.Clear();
			ReleaseLightInstance(_baseLight);
			_baseLight = null;
			for (int i = 0; i < _overlays.Count; i++)
			{
				ReleaseLightInstance(_overlays.get_Item(i));
			}
			_overlays.Clear();
			s_instance = null;
		}
	}

	private void Update()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (_baseLight != null)
		{
			_baseLight.Tick(unscaledDeltaTime);
		}
		for (int num = _overlays.Count - 1; num >= 0; num--)
		{
			_overlays.get_Item(num).Tick(unscaledDeltaTime);
			if (_overlays.get_Item(num).IsFinished)
			{
				ReleaseLightInstance(_overlays.get_Item(num));
				_overlays.RemoveAt(num);
			}
		}
		ApplyMixedLight();
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		RefreshOutput();
	}

	public void SetBasePattern(GamepadLightPattern pattern)
	{
		if (pattern != null)
		{
			float phase = ((_baseLight != null && _baseLight.Pattern.Id == pattern.Id) ? _baseLight.Phase : 0f);
			ReleaseLightInstance(_baseLight);
			_baseLight = GetLightInstance(pattern, phase);
		}
	}

	public void SetBasePattern(int lightId)
	{
		SetBasePattern(GamepadLightPattern.Create(lightId));
	}

	private static void Play(GamepadLightPattern pattern)
	{
		GetInstance().PlayInternal(pattern);
	}

	private void PlayInternal(GamepadLightPattern pattern)
	{
		if (pattern == null)
		{
			return;
		}
		if (pattern.blendMode == GamepadLightBlendMode.Override)
		{
			SetBasePattern(pattern);
			return;
		}
		LightInstance lightInstance = null;
		int num = 0;
		for (int i = 0; i < _overlays.Count; i++)
		{
			if (_overlays.get_Item(i).Pattern.Id == pattern.Id)
			{
				num++;
				if (lightInstance == null)
				{
					lightInstance = _overlays.get_Item(i);
				}
			}
		}
		if (pattern.retriggerMode != GamepadLightRetriggerMode.Ignore || num <= 0)
		{
			if (pattern.retriggerMode == GamepadLightRetriggerMode.Restart && lightInstance != null)
			{
				lightInstance.Restart();
			}
			else if (pattern.retriggerMode == GamepadLightRetriggerMode.Stack && num >= pattern.maxStackCount)
			{
				lightInstance.Restart();
			}
			else
			{
				_overlays.Add(GetLightInstance(pattern));
			}
		}
	}

	public static void Play(int lightId)
	{
		Play(GamepadLightPattern.Create(lightId));
	}

	public static void Play(ulong heroUid, int heroId)
	{
		Play(heroUid, heroId, isInBattle: false);
	}

	public static void Play(ulong heroUid, int heroId, bool isInBattle)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(heroUid, heroId));
		if (data == null)
		{
			return;
		}
		List<int> gamepad_light_id = data.gamepad_light_id;
		if (gamepad_light_id == null || gamepad_light_id.Count == 0)
		{
			return;
		}
		int num = ((isInBattle && gamepad_light_id.Count > 1 && gamepad_light_id.get_Item(1) > 0) ? gamepad_light_id.get_Item(1) : gamepad_light_id.get_Item(0));
		if (num > 0)
		{
			GamepadLightPattern gamepadLightPattern = (GameUtil.IsMainHero(heroId) ? GamepadLightPattern.CreateForMainHero(heroId, num, GetMainHeroColor(heroId)) : GamepadLightPattern.Create(num));
			if (gamepadLightPattern != null)
			{
				Play(gamepadLightPattern);
			}
		}
	}

	private static Color GetMainHeroColor(int heroId)
	{
		int sexByHeroId = (int)GameUtil.GetSexByHeroId(heroId);
		IReadOnlyList<PartInfo> readOnlyList = AzurWorld.playerMgr.myPlayerData.GetPlayerWardrobeDataBySex(sexByHeroId)?.list_Clothes;
		if (readOnlyList != null)
		{
			foreach (PartInfo item in readOnlyList)
			{
				if (item == null || item.type != 1)
				{
					continue;
				}
				if (item.colors != null && item.colors.Count > 0)
				{
					foreach (ColorPair color3 in item.colors)
					{
						if (color3 != null && color3.index == 0 && ColorUtility.TryParseHtmlString(AvatarManager.ColorIntToString((int)color3.colorId), out var color))
						{
							return color;
						}
					}
					continue;
				}
				int key;
				if (item.colorFormularIds != null && item.colorFormularIds.Length != 0)
				{
					key = (int)item.colorFormularIds[0];
				}
				else
				{
					TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData((int)item.id);
					if (data == null)
					{
						continue;
					}
					List<int> list = ((sexByHeroId == 1) ? data.maleColor : data.femaleColor);
					if (list == null || list.Count == 0)
					{
						continue;
					}
					key = list.get_Item(0);
				}
				TDColorFormula data2 = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(key);
				if (data2 != null && ColorUtility.TryParseHtmlString(data2.color1, out var color2))
				{
					return color2;
				}
			}
		}
		return Color.black;
	}

	public static void PlayDefaultBaseLight()
	{
		Play(200);
	}

	private void RefreshOutput()
	{
		Gamepad gamepad = SingletonMono<InputManager>.Instance?.GetGamepad();
		if (_gamepad != gamepad)
		{
			_output?.Clear();
			_gamepad = gamepad;
			_output = GamepadLightOutputFactory.Create(gamepad, out var platform);
			Platform = platform;
		}
	}

	private void ApplyMixedLight()
	{
		if (_output == null)
		{
			return;
		}
		Color colorEnergy = Color.black;
		float totalBrightness = 0f;
		float brightnessBoost = 0f;
		if (_baseLight != null)
		{
			AddLayer(_baseLight, ref colorEnergy, ref totalBrightness);
		}
		for (int i = 0; i < _overlays.Count; i++)
		{
			LightInstance lightInstance = _overlays.get_Item(i);
			if (lightInstance.Pattern.blendMode == GamepadLightBlendMode.BrightnessBoost)
			{
				AddBrightnessBoost(lightInstance, ref brightnessBoost);
			}
			else
			{
				AddLayer(lightInstance, ref colorEnergy, ref totalBrightness);
			}
		}
		if (totalBrightness <= 0.0001f)
		{
			SetOutput(Color.black, 0f);
			return;
		}
		Color color = colorEnergy / totalBrightness;
		SetOutput(color, Mathf.Clamp01(totalBrightness + brightnessBoost));
	}

	private void SetOutput(Color color, float brightness)
	{
		_lastOutputColor = color;
		_lastOutputBrightness = brightness;
		_output.SetLight(color, brightness);
	}

	private static void AddLayer(LightInstance instance, ref Color colorEnergy, ref float totalBrightness)
	{
		instance.Sample(out var color, out var brightness);
		colorEnergy += color * brightness;
		totalBrightness += brightness;
	}

	private static void AddBrightnessBoost(LightInstance instance, ref float brightnessBoost)
	{
		instance.Sample(out var _, out var brightness);
		brightnessBoost += brightness;
	}

	private LightInstance GetLightInstance(GamepadLightPattern pattern, float phase = 0f)
	{
		LightInstance lightInstance = ((_lightInstancePool.Count > 0) ? _lightInstancePool.Pop() : new LightInstance());
		lightInstance.Reset(pattern, phase);
		return lightInstance;
	}

	private void ReleaseLightInstance(LightInstance instance)
	{
		if (instance != null && _lightInstancePool.Count < 16)
		{
			instance.Reset(null, 0f);
			_lightInstancePool.Push(instance);
		}
	}

	private GamepadLightDebugState CreateDebugState()
	{
		GamepadLightInstanceDebugInfo? baseLight = ((_baseLight == null) ? ((GamepadLightInstanceDebugInfo?)null) : new GamepadLightInstanceDebugInfo?(CreateDebugInfo(_baseLight)));
		GamepadLightInstanceDebugInfo[] array = new GamepadLightInstanceDebugInfo[_overlays.Count];
		for (int i = 0; i < _overlays.Count; i++)
		{
			array[i] = CreateDebugInfo(_overlays.get_Item(i));
		}
		return new GamepadLightDebugState(Platform, _lastOutputColor, _lastOutputBrightness, baseLight, array);
	}

	private static GamepadLightInstanceDebugInfo CreateDebugInfo(LightInstance instance)
	{
		instance.Sample(out var color, out var brightness);
		return new GamepadLightInstanceDebugInfo(instance.Pattern.Id, instance.Pattern.blendMode, instance.Phase, instance.Duration, color, brightness);
	}
}
