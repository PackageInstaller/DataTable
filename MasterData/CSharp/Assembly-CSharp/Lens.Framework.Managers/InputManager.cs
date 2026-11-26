using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Text;
using Lens.Framework.Core;
using Lens.Framework.UI;
using Lens.Framework.UI.Events;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using MJUnionSDK;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.Managers;

public class InputManager : SingletonMono<InputManager>
{
	public enum EInputAxisType
	{
		None = 0,
		EMainMoveMent = 1,
		EChiyoPerformanceRotate = 2,
		ENavigate = 3,
		ECommonLStickMove = 4,
		ECommonScrollText = 5,
		ECommonRStickMove = 6,
		EArenaRotateCamera = 7,
		EGamepadUI_Navigate = 9,
		EPagePhotoEditZoom = 10,
		EPagePhotoEditMove = 11,
		Max = 12
	}

	public enum EInputSingleAxisType
	{
		None,
		EMainMouseScroll,
		ECommonInteractMouseScroll,
		EBigMapInputZoomIn,
		EBigMapInputZoomOut,
		EMainSwitchLockTarget,
		EGamepadUI_R2_Axis,
		EGamepadUI_L2_Axis,
		Max
	}

	public enum EForbidInputReason
	{
		Common,
		QQSpeedGameStart,
		ReviveHeros,
		PetCatch,
		PlayStory,
		PlayNoUIStory,
		EggTakeup,
		LuaPageForbid,
		MountRequest,
		PlayTimeline,
		BattleField,
		ReEnterDungeon,
		Task,
		TaskPlayCamera,
		AirWall,
		OpenChest,
		RogueDugeon,
		Fondle,
		UILoading,
		CountDown,
		Cutin,
		WorldCamera,
		PagePopup,
		Playable,
		CulDungeon,
		RuntimeDebugWindow,
		GMPanel,
		TaskRecovery,
		SwitchWalkMove,
		WorldInteractAnimation,
		KiboTransform
	}

	private struct LeftInsertKeyListener(EInputKeyType type, KeyCallback callback, Func<bool> canConsume)
	{
		public EInputKeyType type = type;

		public KeyCallback callback = callback;

		public Func<bool> canConsume = canConsume;
	}

	private struct ConsumedLeftInsertKey
	{
		public string key;

		public ButtonControl button;

		public LeftInsertInteraction interaction;
	}

	[Flags]
	private enum LeftInsertInteraction
	{
		None = 0,
		Tap = 1,
		Hold = 2,
		Other = 4
	}

	private struct PSGamepadEntry
	{
		public DualShockGamepad device;

		public long handle;
	}

	public sealed class GamepadAssetsConfig
	{
		[JsonProperty("BasicKeyImgCommon")]
		private Dictionary<string, string> BasicKeyImgCommon;

		[JsonProperty("BasicKeyImgSpecific")]
		private Dictionary<string, Dictionary<string, string>> BasicKeyImgSpecific;

		[JsonIgnore]
		public Dictionary<string, Dictionary<string, string>> AllBasicKeyImg;

		private static readonly Lazy<GamepadAssetsConfig> s_lazyInstance = new Lazy<GamepadAssetsConfig>(() => LoadGamepadAssetsConfig());

		private const string CONFIG_PATH = "Program/UIConfig/GamepadAssetsConfig.json";

		private const string IMAGE_MOBILE_SUFFIX = "_mobile";

		[JsonProperty("ImgSrcDir")]
		public Dictionary<string, string> ImgSrcDir { get; private set; }

		[JsonProperty("KeyRedirect")]
		public Dictionary<string, string> KeyRedirect { get; private set; }

		[JsonProperty("SpecialKeyImg")]
		public Dictionary<string, string> SpecialKeyImg { get; private set; }

		[JsonProperty("DefaultLayoutVendor")]
		public string DefaultLayoutVendor { get; private set; }

		[JsonProperty("SpecificLayoutVendor")]
		public Dictionary<string, string> SpecificLayoutVendor { get; private set; }

		[JsonProperty("PadDisplayImage")]
		public string PadDisplayImage { get; private set; }

		public string PadDisplayImageMobile { get; private set; }

		public static GamepadAssetsConfig Instance => s_lazyInstance.Value;

		private GamepadAssetsConfig()
		{
		}

		private static GamepadAssetsConfig LoadGamepadAssetsConfig()
		{
			GamepadAssetsConfig config = ParseGamepadAssetsConfigJson("Program/UIConfig/GamepadAssetsConfig.json");
			GamepadAssetsConfig gamepadAssetsConfig = config;
			if (gamepadAssetsConfig.ImgSrcDir == null)
			{
				Dictionary<string, string> dictionary = (gamepadAssetsConfig.ImgSrcDir = new Dictionary<string, string>());
			}
			gamepadAssetsConfig = config;
			if (gamepadAssetsConfig.KeyRedirect == null)
			{
				Dictionary<string, string> dictionary = (gamepadAssetsConfig.KeyRedirect = new Dictionary<string, string>());
			}
			gamepadAssetsConfig = config;
			if (gamepadAssetsConfig.SpecialKeyImg == null)
			{
				Dictionary<string, string> dictionary = (gamepadAssetsConfig.SpecialKeyImg = new Dictionary<string, string>());
			}
			gamepadAssetsConfig = config;
			if (gamepadAssetsConfig.BasicKeyImgCommon == null)
			{
				gamepadAssetsConfig.BasicKeyImgCommon = new Dictionary<string, string>();
			}
			gamepadAssetsConfig = config;
			if (gamepadAssetsConfig.BasicKeyImgSpecific == null)
			{
				gamepadAssetsConfig.BasicKeyImgSpecific = new Dictionary<string, Dictionary<string, string>>();
			}
			gamepadAssetsConfig = config;
			if (gamepadAssetsConfig.SpecificLayoutVendor == null)
			{
				Dictionary<string, string> dictionary = (gamepadAssetsConfig.SpecificLayoutVendor = new Dictionary<string, string>());
			}
			gamepadAssetsConfig = config;
			if (gamepadAssetsConfig.PadDisplayImageMobile == null)
			{
				string text = (gamepadAssetsConfig.PadDisplayImageMobile = BuildPadDisplayImageMobile(config.PadDisplayImage));
			}
			config.AllBasicKeyImg = config.ImgSrcDir.ToDictionary((KeyValuePair<string, string> srcPair) => srcPair.Key, (KeyValuePair<string, string> srcPair) => config.BasicKeyImgCommon.ToDictionary((KeyValuePair<string, string> commonPair) => commonPair.Key, (KeyValuePair<string, string> commonPair) => commonPair.Value));
			foreach (string key in config.AllBasicKeyImg.Keys)
			{
				if (!config.BasicKeyImgSpecific.TryGetValue(key, out var value))
				{
					continue;
				}
				foreach (KeyValuePair<string, string> item in value)
				{
					config.AllBasicKeyImg.get_Item(key).set_Item(item.Key, item.Value);
				}
			}
			return config;
		}

		private static GamepadAssetsConfig ParseGamepadAssetsConfigJson(string filePath)
		{
			try
			{
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(filePath, EAssetOperationModule.UI);
				if (!assetOperation.Success)
				{
					MJLog.LogError("GamepadAssetsConfig.json资源加载失败: {0}", filePath);
					return new GamepadAssetsConfig();
				}
				string text = assetOperation.GetAsset<TextAsset>().text;
				assetOperation.Dispose();
				return JsonConvert.DeserializeObject<GamepadAssetsConfig>(text);
			}
			catch (Exception ex)
			{
				MJLog.LogError("解析GamepadAssetsConfig.json失败: {0}", ex.Message);
				return new GamepadAssetsConfig();
			}
		}

		private static string BuildPadDisplayImageMobile(string padDisplayImage)
		{
			int num = padDisplayImage.LastIndexOf(".");
			if (num > 0)
			{
				return padDisplayImage.Insert(num, "_mobile");
			}
			return padDisplayImage + "_mobile";
		}
	}

	public enum EInputDispatchGroup
	{
		None,
		UI,
		Control
	}

	public enum EInputConflictPolicy
	{
		None,
		FirstOnly,
		All
	}

	public struct InputDispatchRule(EInputDispatchGroup group, EInputConflictPolicy policy, int param = -1)
	{
		public EInputDispatchGroup group = group;

		public EInputConflictPolicy policy = policy;

		public int param = param;
	}

	public struct PendingKeyDispatchEvent
	{
		public int frame;

		public int order;

		public EInputKeyType keyType;

		public bool isPress;

		public bool isUIOperation;

		public Action<EInputKeyType, bool> callback;

		public EInputDispatchGroup group;

		public EInputConflictPolicy policy;

		public int param;
	}

	public class InputDispatchRuleConfigData
	{
		public string keyName;

		public int group;

		public int policy;

		public bool enable;

		public int keyType;

		public int param = -1;
	}

	[Serializable]
	public class InputActionDispatchRuleTable
	{
		public List<InputActionDispatchRuleMap> maps = new List<InputActionDispatchRuleMap>();
	}

	[Serializable]
	public class InputActionDispatchRuleMap
	{
		public string actionMapName;

		public string mapName;

		public int mapType;

		public bool matched;

		public List<InputActionDispatchRule> rules = new List<InputActionDispatchRule>();
	}

	[Serializable]
	public class InputActionDispatchRule
	{
		public string actionName;

		public string keyName;

		public int keyType;

		public string actionType;

		public string expectedControlType;

		public bool matched;

		public int group;

		public int policy;

		public bool enable = true;

		public int param = -1;
	}

	internal sealed class ShortcutKeyDescCache
	{
		public readonly InputAction action;

		public readonly List<string> keys = new List<string>();

		public int version = -1;

		public bool isBuilding;

		public ShortcutKeyDescCache(InputAction action)
		{
			this.action = action;
		}
	}

	private struct ShortcutKeyDescLookup
	{
		public InputActionAsset asset;

		public ShortcutKeyDescCache cache;

		public int version;
	}

	public struct ShortcutKeyDescriptions
	{
		public struct Enumerator : IDisposable
		{
			private readonly ShortcutKeyDescCache m_cache;

			private readonly int m_version;

			private readonly string m_scheme;

			private int m_bindingIndex;

			private int m_keyIndex;

			private bool m_isBuilding;

			public string Current { get; private set; }

			internal Enumerator(ShortcutKeyDescCache cache)
			{
				m_cache = cache;
				m_version = ShortcutKeyDescVersion;
				m_scheme = null;
				m_bindingIndex = 0;
				m_keyIndex = 0;
				m_isBuilding = false;
				Current = null;
				if (cache != null && cache.version != m_version)
				{
					m_scheme = CurrentControlScheme;
					if (cache.isBuilding)
					{
						m_cache = new ShortcutKeyDescCache(cache.action);
					}
					m_cache.keys.Clear();
					m_cache.isBuilding = true;
					m_isBuilding = true;
				}
			}

			public bool MoveNext()
			{
				if (m_cache == null)
				{
					return false;
				}
				if (!m_isBuilding)
				{
					if (m_keyIndex >= m_cache.keys.Count)
					{
						return false;
					}
					Current = m_cache.keys.get_Item(m_keyIndex++);
					return true;
				}
				InputAction action = m_cache.action;
				while (m_bindingIndex < action.bindings.Count)
				{
					int index = m_bindingIndex++;
					InputBinding binding = action.bindings.get_Item(index);
					if (binding.isComposite)
					{
						continue;
					}
					string effectivePath = binding.effectivePath;
					if ((effectivePath == null || !effectivePath.StartsWith("<Touchscreen>", StringComparison.OrdinalIgnoreCase)) && binding.groups.Contains(m_scheme) && IsBindingMatchCurrentDevice(binding))
					{
						string keyDesc = GetKeyDesc(action, index);
						if (!string.IsNullOrEmpty(keyDesc) && !m_cache.keys.Contains(keyDesc))
						{
							m_cache.keys.Add(keyDesc);
							m_keyIndex++;
							Current = keyDesc;
							return true;
						}
					}
				}
				m_cache.version = m_version;
				Dispose();
				return false;
			}

			public void Dispose()
			{
				if (m_isBuilding)
				{
					m_cache.isBuilding = false;
					m_isBuilding = false;
				}
			}
		}

		private readonly ShortcutKeyDescCache m_cache;

		internal ShortcutKeyDescriptions(ShortcutKeyDescCache cache)
		{
			m_cache = cache;
		}

		public Enumerator GetEnumerator()
		{
			return new Enumerator(m_cache);
		}
	}

	private struct StrippedGamepadOverride
	{
		public InputAction action;

		public int bindingIndex;

		public string overridePath;
	}

	public enum EInputDeviceType
	{
		PS4,
		PS5,
		XBox,
		Switch,
		KeyBoard
	}

	public enum InputLogType
	{
		Info,
		Warning,
		Error
	}

	private struct BufferUIInput(bool _isMutex, UnityEvent2 _callback)
	{
		public bool isMutex = _isMutex;

		public UnityEvent2 inputCallBack = _callback;
	}

	private struct BufferKeyInput(EInputKeyType _type, bool _isPress, Action<EInputKeyType, bool> callback, bool _isUIOperation)
	{
		public EInputKeyType type = _type;

		public bool isPress = _isPress;

		public Action<EInputKeyType, bool> inputCallBack = callback;

		public bool isUIOperation = _isUIOperation;
	}

	private struct BufferAxisInput(EInputAxisType _type, Vector2 _axis, Action<EInputAxisType, Vector2> callback, string _sourceMap)
	{
		public EInputAxisType type = _type;

		public Vector2 axis = _axis;

		public Action<EInputAxisType, Vector2> inputCallBack = callback;

		public string sourceMap = _sourceMap;
	}

	private struct BufferSingleAxisInput(EInputSingleAxisType _type, float _singleAxis, Action<EInputSingleAxisType, float> callback)
	{
		public EInputSingleAxisType type = _type;

		public float singleAxis = _singleAxis;

		public Action<EInputSingleAxisType, float> inputCallBack = callback;
	}

	private class BufferLongPressedInput
	{
		public EInputKeyType longClick { get; private set; }

		public List<EInputKeyType> interruptAction { get; private set; }

		public float currCountTime { get; private set; }

		public float longClickBounaryTime { get; private set; }

		public Func<bool> conditionCallBack { get; private set; }

		public Action<float> tickEffectCallBack { get; private set; }

		public Action resultLongCallBack { get; private set; }

		public Action stopLongCallBack { get; private set; }

		public BufferLongPressedInput(EInputKeyType _longClick, List<EInputKeyType> _interruptAction, float _longClickBounaryTime, Func<bool> _conditionCallBack, Action<float> _tickEffectCallBack, Action _resultLongCallBack, Action _stopLongCallBack)
		{
			longClick = _longClick;
			conditionCallBack = _conditionCallBack;
			interruptAction = _interruptAction;
			currCountTime = 0f;
			longClickBounaryTime = _longClickBounaryTime;
			tickEffectCallBack = _tickEffectCallBack;
			resultLongCallBack = _resultLongCallBack;
			stopLongCallBack = _stopLongCallBack;
		}

		public void SetCurrentTime(float time)
		{
			currCountTime = time;
		}
	}

	public delegate void KeyCallback(bool isPress);

	public delegate void AxisCallback(Vector2 axis);

	public delegate void FloatCallback(float singleAxis);

	private Dictionary<int, string> m_inputMapName = new Dictionary<int, string>
	{
		{ 0, "BlanketInput" },
		{ 1, "UI" },
		{ 2, "MainInput" },
		{ 3, "FishingInput" },
		{ 5, "PagePlayerEditInput" },
		{ 4, "PageMOD" },
		{ 6, "PageHomeEditBagInput" },
		{ 7, "PagePhoto" },
		{ 8, "PageChatInput" },
		{ 9, "BattleInput" },
		{ 10, "BigMapInput" },
		{ 11, "PageMapCollection" },
		{ 12, "InteractionInput" },
		{ 13, "HomeCrop" },
		{ 14, "SettingInput" },
		{ 15, "PageBattlePetCatch" },
		{ 16, "PageBag" },
		{ 17, "PageHomeBag" },
		{ 18, "KiBoDuel" },
		{ 20, "KiBoSummon" },
		{ 19, "KiBoDuelAutoBattle" },
		{ 21, "KiBoDuelSkill" },
		{ 22, "PagePetBox" },
		{ 23, "PageDialogue" },
		{ 24, "PageDialogueBranch" },
		{ 25, "PagePhotographPoint" },
		{ 26, "MainPlayableInput" },
		{ 27, "PageQTE" },
		{ 28, "PagePhotoTask" },
		{ 29, "FlyTravel" },
		{ 30, "PageSituation" },
		{ 31, "PagePetDuelFormationNew" },
		{ 32, "PagePetDuelMain" },
		{ 33, "PageChat" },
		{ 34, "PageWearPet" },
		{ 35, "pageMultiTeam" },
		{ 36, "ChiyoPerformance" },
		{ 38, "PageHomeCropEditor" },
		{ 39, "PageHomeCropBox" },
		{ 41, "NestSwapSummon" },
		{ 42, "NestMovement" },
		{ 40, "PageNestTeam" },
		{ 43, "PagePopperParty" },
		{ 44, "pageGuideInfoWindow" },
		{ 45, "PageQuickItemBar" },
		{ 46, "PlayableRotatePlate" },
		{ 49, "PlayableJigsawPuzzle" },
		{ 51, "PageSkyBattle" },
		{ 53, "pageGuideBossInfo" },
		{ 54, "PageMainMenu" },
		{ 47, "pageRepairJadeGame" },
		{ 48, "pageMidiShoot" },
		{ 55, "PageHomeCenter" },
		{ 56, "PageHomeExchangeSell" },
		{ 52, "PageCoolRunning" },
		{ 57, "PageMultipleTeam" },
		{ 58, "RealTimePetCatch" },
		{ 59, "PageWorldMapLv" },
		{ 60, "PageMusicGame" },
		{ 61, "PageGachaGift" },
		{ 62, "PageBowling" },
		{ 63, "PageHomeDormQte" },
		{ 64, "FarmOneStrokeInput" }
	};

	private Dictionary<int, KeyCallback> m_keyHooks;

	private GuideInputActionArgs eventArgs;

	private PlayerInput m_playerInput;

	private readonly List<LeftInsertKeyListener> leftInsertKeyListeners = new List<LeftInsertKeyListener>();

	private readonly List<ConsumedLeftInsertKey> m_leftInsertConsumedKeys = new List<ConsumedLeftInsertKey>();

	private Dictionary<string, List<string>> allAction2Keys = new Dictionary<string, List<string>>();

	private EInputMapType m_CacheInputMapType = EInputMapType.MainInputMap;

	private EInputMapType m_CurrentInputMapType;

	private string m_currentActionMapName;

	private static HashSet<EForbidInputReason> m_ForbidInputReasons = new HashSet<EForbidInputReason>();

	private static readonly HashSet<EInputKeyType> m_InputFieldPassKeys = new HashSet<EInputKeyType>
	{
		EInputKeyType.EBack,
		EInputKeyType.ESubmit,
		EInputKeyType.EPageChatReturn,
		EInputKeyType.EPlayerCreationReturn,
		EInputKeyType.ECommonSearch,
		EInputKeyType.EGamepadUI_TouchPad,
		EInputKeyType.EPlayerCreationSelectLeft,
		EInputKeyType.EPlayerCreationSelectRight,
		EInputKeyType.EPlayerCreationRandomName,
		EInputKeyType.EPlayerCreationConfirm
	};

	private static readonly HashSet<EInputKeyType> m_InputFieldGamepadPassKeys = new HashSet<EInputKeyType>
	{
		EInputKeyType.EleftMsgKeyN,
		EInputKeyType.EleftMsgKeyY
	};

	private bool m_uiMapEnabled;

	private bool m_highLevelControlEnabled;

	private List<InputAction> m_highLevelActionList = new List<InputAction>();

	private InputActionMap m_highLevelActionMap;

	private int m_highLevelInputLimit = -1;

	private int m_highLevelInputCount;

	private float m_CDTime;

	private bool m_canPreInput = true;

	public static bool InputDebugEnabled = false;

	private static List<string> s_tempList = new List<string>();

	private IInputMode m_inputMode;

	private bool m_isEnableVirtualMouse;

	private bool m_isEnableGamePad;

	private bool m_wasEnableGamePad;

	public const string SCHEME_GAMEPAD = "Gamepad";

	public const string SCHEME_KEYBOARD = "Keyboard&Mouse";

	private VirtualMouseInput m_virtualMouseInput;

	private SystemUnlockStore _systemUnlockStore;

	private static Dictionary<string, string> actionToMapDict = new Dictionary<string, string>();

	private static Dictionary<string, InputActionMap> actionToMapFullDict = new Dictionary<string, InputActionMap>();

	private static Dictionary<string, (string mapName, InputAction action, InputActionMap map)> actionInfoDict = new Dictionary<string, (string, InputAction, InputActionMap)>();

	public bool IsGamepadFocus;

	private static HashSet<EInputKeyType> s_gamepadFocusPassKeyTypes = new HashSet<EInputKeyType>
	{
		EInputKeyType.EBack,
		EInputKeyType.ESubmit
	};

	private static HashSet<EInputAxisType> s_gamepadFocusPassAxisTypes = new HashSet<EInputAxisType> { EInputAxisType.ENavigate };

	private static RectTransform uiMask;

	private bool controlsChangedDirty;

	private readonly HashSet<int> m_connectedGamepadDeviceIds = new HashSet<int>();

	private IDisposable m_anyButtonPressListener;

	private IDisposable m_anyAxisPressListener;

	private const string UIClickActionPath = "UI/Click";

	private static InputActionRebindingExtensions.RebindingOperation m_RebindOperation;

	public static bool ignoreLock = false;

	private static readonly List<EInputKeyType> s_CDCheckWhiteList = new List<EInputKeyType> { EInputKeyType.EMainFlyUp };

	private const int MaxControllers = 4;

	private PSGamepadEntry[] m_psGamepadEntries = new PSGamepadEntry[4];

	private int m_psGamepadEntryCount;

	private bool m_isPSGamepadEntryDirty = true;

	private long[] m_handlesBuffer = new long[4];

	private bool m_stuckGamepadRecoverAttempted;

	public const string KEYCODE_DPAD_FULL = "D-Pad";

	public const string KEYCODE_DPAD_UP = "D-Pad/Up";

	public const string KEYCODE_DPAD_DOWN = "D-Pad/Down";

	public const string KEYCODE_DPAD_UP_DOWN = "D-Pad/UpDown";

	public const string KEYCODE_DPAD_LEFT = "D-Pad/Left";

	public const string KEYCODE_DPAD_RIGHT = "D-Pad/Right";

	public const string KEYCODE_DPAD_LEFT_RIGHT = "D-Pad/LeftRight";

	public const string KEYCODE_RS_UP_DOWN = "RS/UpDown";

	public const string KEYCODE_RS_LEFT_RIGHT = "RS/LeftRight";

	public const string KEYCODE_LS_UP_DOWN = "LS/UpDown";

	public const string KEYCODE_LS_LEFT_RIGHT = "LS/LeftRight";

	public const string KEYCODE_X = "X";

	public const string KEYCODE_Y = "Y";

	public const string KEYCODE_A = "A";

	public const string KEYCODE_B = "B";

	public const string KEYCODE_RB = "RB";

	public const string KEYCODE_RT = "RT";

	public const string KEYCODE_LB = "LB";

	public const string KEYCODE_LT = "LT";

	private const string GAMEPAD_LAYOUT_XBOX = "XInputControllerWindows";

	private const string GAMEPAD_LAYOUT_PS4 = "DualShock4GamepadHID";

	private const string GAMEPAD_LAYOUT_PS5 = "DualSenseGamepadHID";

	private const string GAMEPAD_LAYOUT_SWITCH = "SwitchProControllerHID";

	private static InputAction m_CachedRStickAction;

	private static readonly Regex s_pressTapRegex = new Regex("Tap|Press\\(behavior=(1|2)\\)", RegexOptions.Compiled);

	private bool m_isVirtualMousePressed;

	private bool m_isVirtualMouseDragging;

	private Vector2 m_virtualMousePressPos = Vector2.zero;

	private float m_virtualMousePressTime;

	public static bool UseActionMutexGroup = true;

	private const string FRAME_DISPATCH_RULE_JSON_RES_PATH = "Assets/ResourcesAssets/Program/UIConfig/InputDispatchRules.json";

	private int m_frameKeyDispatchOrder;

	private readonly List<PendingKeyDispatchEvent> m_pendingFrameKeyEvents = new List<PendingKeyDispatchEvent>();

	private readonly Dictionary<EInputKeyType, HashSet<string>> m_keyType2ShortcutSignCache = new Dictionary<EInputKeyType, HashSet<string>>();

	private string m_shortcutCacheScheme = string.Empty;

	private bool m_shortcutCacheDirty = true;

	private static readonly Dictionary<EInputMapType, Dictionary<EInputKeyType, InputDispatchRule>> s_keyDispatchRules = new Dictionary<EInputMapType, Dictionary<EInputKeyType, InputDispatchRule>>();

	private static bool s_keyDispatchRulesLoaded = false;

	private static readonly Dictionary<EInputKeyType, int> s_whiteNamesDic = new Dictionary<EInputKeyType, int>
	{
		{
			EInputKeyType.EBack,
			1
		},
		{
			EInputKeyType.EMainBack,
			1
		},
		{
			EInputKeyType.EKiBoDuelBack,
			1
		},
		{
			EInputKeyType.ECancelSwapSummon,
			1
		}
	};

	private static readonly Dictionary<string, string[]> s_derivedButtonControlPaths = new Dictionary<string, string[]>
	{
		{
			"*/{submit}",
			new string[3] { "<keyboard>/enter", "<gamepad>/buttonsouth", "<switchprocontrollerhid>/buttoneast" }
		},
		{
			"*/{cancel}",
			new string[3] { "<keyboard>/escape", "<gamepad>/buttoneast", "<switchprocontrollerhid>/buttonsouth" }
		},
		{
			"*/{back}",
			new string[4] { "<keyboard>/escape", "<mouse>/backbutton", "<gamepad>/buttoneast", "<switchprocontrollerhid>/buttonsouth" }
		}
	};

	private readonly Dictionary<InputAction, ShortcutKeyDescCache> m_shortcutKeyDescCache = new Dictionary<InputAction, ShortcutKeyDescCache>();

	private readonly Dictionary<string, ShortcutKeyDescLookup> m_shortcutKeyDescLookup = new Dictionary<string, ShortcutKeyDescLookup>(StringComparer.Ordinal);

	private static readonly string[] s_buildEditorFixedActions = new string[2] { "HomePlayerBuilding", "HomeEditorPlace" };

	private const string GAMEPAD_BINDING_GROUP = "Gamepad";

	private static readonly List<StrippedGamepadOverride> s_strippedGamepadOverrides = new List<StrippedGamepadOverride>();

	private static bool s_buildEditorFixedKeyActive;

	private bool m_petSkillPressSuppressed;

	private bool m_petRouletteHoldPerformed;

	private const float SWITCH_LOCK_TARGET_PRESS_THRESHOLD = 0.5f;

	private const float SWITCH_LOCK_TARGET_RELEASE_THRESHOLD = 0.2f;

	private int m_switchLockTargetDirection;

	public static Dictionary<EInputAxisType, string> InputAxisKey2ActionMap = new Dictionary<EInputAxisType, string>
	{
		{
			EInputAxisType.EMainMoveMent,
			"MainMovement"
		},
		{
			EInputAxisType.EChiyoPerformanceRotate,
			"ChiyoPerformanceRotate"
		},
		{
			EInputAxisType.ENavigate,
			"Navigate"
		},
		{
			EInputAxisType.ECommonLStickMove,
			"Common_LStickMove"
		},
		{
			EInputAxisType.ECommonScrollText,
			"Common_ScrollText"
		},
		{
			EInputAxisType.ECommonRStickMove,
			"Common_RStickMove"
		},
		{
			EInputAxisType.EArenaRotateCamera,
			"ArenaRotateCamera"
		},
		{
			EInputAxisType.EGamepadUI_Navigate,
			"GamepadUI_Navigate"
		}
	};

	public static Dictionary<string, EInputAxisType> Action2InputAxisMap = new Dictionary<string, EInputAxisType>
	{
		{
			"MainMovement",
			EInputAxisType.EMainMoveMent
		},
		{
			"ChiyoPerformanceRotate",
			EInputAxisType.EChiyoPerformanceRotate
		},
		{
			"Navigate",
			EInputAxisType.ENavigate
		},
		{
			"Common_LStickMove",
			EInputAxisType.ECommonLStickMove
		},
		{
			"Common_ScrollText",
			EInputAxisType.ECommonScrollText
		},
		{
			"Common_RStickMove",
			EInputAxisType.ECommonRStickMove
		},
		{
			"ArenaRotateCamera",
			EInputAxisType.EArenaRotateCamera
		},
		{
			"GamepadUI_Navigate",
			EInputAxisType.EGamepadUI_Navigate
		}
	};

	public static Dictionary<EInputSingleAxisType, string> InputSingleAxisKey2ActionMap = new Dictionary<EInputSingleAxisType, string>
	{
		{
			EInputSingleAxisType.EMainMouseScroll,
			"MainMouseScroll"
		},
		{
			EInputSingleAxisType.ECommonInteractMouseScroll,
			"ScrollWheel"
		},
		{
			EInputSingleAxisType.EBigMapInputZoomIn,
			"BigMapInput_ZoomIn"
		},
		{
			EInputSingleAxisType.EBigMapInputZoomOut,
			"BigMapInput_ZoomOut"
		},
		{
			EInputSingleAxisType.EMainSwitchLockTarget,
			"MainSwitchLockTarget"
		}
	};

	public static Dictionary<string, EInputSingleAxisType> Action2InputSingleAxisMap = new Dictionary<string, EInputSingleAxisType>
	{
		{
			"MainMouseScroll",
			EInputSingleAxisType.EMainMouseScroll
		},
		{
			"ScrollWheel",
			EInputSingleAxisType.ECommonInteractMouseScroll
		},
		{
			"BigMapInput_ZoomIn",
			EInputSingleAxisType.EBigMapInputZoomIn
		},
		{
			"BigMapInput_ZoomOut",
			EInputSingleAxisType.EBigMapInputZoomOut
		},
		{
			"MainSwitchLockTarget",
			EInputSingleAxisType.EMainSwitchLockTarget
		}
	};

	public static Dictionary<EInputKeyType, string> InputKey2ActionMap = new Dictionary<EInputKeyType, string>
	{
		{
			EInputKeyType.EInteract,
			"Interact"
		},
		{
			EInputKeyType.EUp,
			"Up"
		},
		{
			EInputKeyType.EDown,
			"Down"
		},
		{
			EInputKeyType.EBack,
			"Cancel"
		},
		{
			EInputKeyType.EMainEvade,
			"MainEvade"
		},
		{
			EInputKeyType.EMainJump,
			"MainJump"
		},
		{
			EInputKeyType.EMainCrouch,
			"MainCrouch"
		},
		{
			EInputKeyType.EMainSwitchWalkMove,
			"MainSwitchWalkMove"
		},
		{
			EInputKeyType.EMainInteraction,
			"MainInteraction"
		},
		{
			EInputKeyType.EMainSwitchHero1,
			"MainSwitchHero1"
		},
		{
			EInputKeyType.EMainSwitchHero2,
			"MainSwitchHero2"
		},
		{
			EInputKeyType.EMainSwitchHero3,
			"MainSwitchHero3"
		},
		{
			EInputKeyType.EMainSwitchHero4,
			"MainSwitchHero4"
		},
		{
			EInputKeyType.EMainNumber1,
			"MainNumber1"
		},
		{
			EInputKeyType.EMainNumber2,
			"MainNumber2"
		},
		{
			EInputKeyType.EMainNumber3,
			"MainNumber3"
		},
		{
			EInputKeyType.EMainNumber4,
			"MainNumber4"
		},
		{
			EInputKeyType.EMainNumber5,
			"MainNumber5"
		},
		{
			EInputKeyType.EMainNumber6,
			"MainNumber6"
		},
		{
			EInputKeyType.EMainNumber7,
			"MainNumber7"
		},
		{
			EInputKeyType.EMainNumber8,
			"MainNumber8"
		},
		{
			EInputKeyType.EMainNumber9,
			"MainNumber9"
		},
		{
			EInputKeyType.EMainNumberF1,
			"MainNumberF1"
		},
		{
			EInputKeyType.EMainNumberF2,
			"MainNumberF2"
		},
		{
			EInputKeyType.EMainNumberF3,
			"MainNumberF3"
		},
		{
			EInputKeyType.EMainNumberF4,
			"MainNumberF4"
		},
		{
			EInputKeyType.EMainNumberF5,
			"MainNumberF5"
		},
		{
			EInputKeyType.EMainTab,
			"MainTab"
		},
		{
			EInputKeyType.EMainTilde,
			"MainTilde"
		},
		{
			EInputKeyType.EMainTildeNext,
			"MainTildeNext"
		},
		{
			EInputKeyType.EMainTildePrev,
			"MainTildePrev"
		},
		{
			EInputKeyType.EMainMountSlot1,
			"MainMountSlot1"
		},
		{
			EInputKeyType.EMainMountSlot2,
			"MainMountSlot2"
		},
		{
			EInputKeyType.EMainMountSlot3,
			"MainMountSlot3"
		},
		{
			EInputKeyType.EMainMountSlot4,
			"MainMountSlot4"
		},
		{
			EInputKeyType.EMainMountRoulette,
			"MainMountRoulette"
		},
		{
			EInputKeyType.EMainCallMount,
			"MainCallMount"
		},
		{
			EInputKeyType.EMainMountFly,
			"MainMountFly"
		},
		{
			EInputKeyType.EMainNowTask,
			"MainNowTask"
		},
		{
			EInputKeyType.EMainTalking,
			"MainTalking"
		},
		{
			EInputKeyType.EMainSocialRoulette,
			"MainSocialRoulette"
		},
		{
			EInputKeyType.EMainMouseLock,
			"MainMouseLock"
		},
		{
			EInputKeyType.EMainQuickItemBar,
			"MainQuickItemBar"
		},
		{
			EInputKeyType.EMainMouseLockAlways,
			"MainMouseLockAlways"
		},
		{
			EInputKeyType.EMainAttack,
			"MainAttack"
		},
		{
			EInputKeyType.EMainSkill,
			"MainSkill"
		},
		{
			EInputKeyType.EMainUltimateSkill,
			"MainUltimateSkill"
		},
		{
			EInputKeyType.EMainPetSkill,
			"MainPetSkill"
		},
		{
			EInputKeyType.EMainPetSkillRoulette,
			"MainPetSkillRoulette"
		},
		{
			EInputKeyType.EMainPetSkillRouletteHold,
			"MainPetSkillRouletteHold"
		},
		{
			EInputKeyType.EMainHideShowPet,
			"MainHideShowPet"
		},
		{
			EInputKeyType.EBattleGeneTipSwitch,
			"BattleGeneTipSwitch"
		},
		{
			EInputKeyType.EMainPetBreakSkill,
			"MainPetBreakSkill"
		},
		{
			EInputKeyType.EMainOpenBag,
			"MainOpenBag"
		},
		{
			EInputKeyType.EMainOpenTeam,
			"MainOpenTeam"
		},
		{
			EInputKeyType.EMainOpenMap,
			"MainOpenMap"
		},
		{
			EInputKeyType.EMainOpenHero,
			"MainOpenHero"
		},
		{
			EInputKeyType.EMainScanning,
			"MainScanning"
		},
		{
			EInputKeyType.EMainBack,
			"MainBack"
		},
		{
			EInputKeyType.EMainOpenHome,
			"MainOpenHome"
		},
		{
			EInputKeyType.EMainOpenHomeBag,
			"MainOpenHomeBag"
		},
		{
			EInputKeyType.EMainOpenTasks,
			"MainOpenTasks"
		},
		{
			EInputKeyType.EMainOpenPet,
			"MainOpenPet"
		},
		{
			EInputKeyType.EMainOneKeySwitch,
			"MainOneKeySwitch"
		},
		{
			EInputKeyType.EMainFlyUp,
			"MainFlyUp"
		},
		{
			EInputKeyType.EMainFlyFall,
			"MainFlyFall"
		},
		{
			EInputKeyType.EMainFlySprint,
			"MainFlySprint"
		},
		{
			EInputKeyType.EMainSwimSprint,
			"MainSwimSprint"
		},
		{
			EInputKeyType.EMainLockTarget,
			"MainLockTarget"
		},
		{
			EInputKeyType.EMainOpenActivity,
			"MainOpenActivity"
		},
		{
			EInputKeyType.EMainTutorial,
			"MainTutorial"
		},
		{
			EInputKeyType.EMainOpenGameAct,
			"MainOpenGameAct"
		},
		{
			EInputKeyType.EMainOpenEntrustTask,
			"MainOpenEntrustTask"
		},
		{
			EInputKeyType.EMainOpenTutorial,
			"MainOpenTutorial"
		},
		{
			EInputKeyType.EMainOpenNoviceTask,
			"MainOpenNoviceTask"
		},
		{
			EInputKeyType.ETaskToMap,
			"MainTaskToMap"
		},
		{
			EInputKeyType.EMainPetGet,
			"MainPetGet"
		},
		{
			EInputKeyType.EMainPetCatalog,
			"MainPetCatalog"
		},
		{
			EInputKeyType.EMainJourneyShow,
			"MainJourneyShow"
		},
		{
			EInputKeyType.EMainLibraryBook,
			"MainLibraryBook"
		},
		{
			EInputKeyType.EMainAchievement,
			"MainAchievement"
		},
		{
			EInputKeyType.EMainCountermeasures,
			"MainCountermeasures"
		},
		{
			EInputKeyType.EMainShowRoulette,
			"MainShowRoulette"
		},
		{
			EInputKeyType.EMainShowRouletteEdit,
			"MainShowRouletteEdit"
		},
		{
			EInputKeyType.EMainHomeTechnology,
			"MainHomeTechnology"
		},
		{
			EInputKeyType.EMainOpenAchieve,
			"MainOpenAchieve"
		},
		{
			EInputKeyType.EFishingBack,
			"FishingBack"
		},
		{
			EInputKeyType.EFishingUp,
			"FishingUp"
		},
		{
			EInputKeyType.EFishingDown,
			"FishingDown"
		},
		{
			EInputKeyType.EFishingLeft,
			"FishingLeft"
		},
		{
			EInputKeyType.EFishingRight,
			"FishingRight"
		},
		{
			EInputKeyType.EFishSprint,
			"FishingSprint"
		},
		{
			EInputKeyType.EFishOperate,
			"FishingOperate"
		},
		{
			EInputKeyType.EHomePlayerEditRotate,
			"HomePlayerRotate"
		},
		{
			EInputKeyType.EHomePlayerContinue,
			"HomePlayerContinue"
		},
		{
			EInputKeyType.EHomePlayerLook,
			"HomePlayerLook"
		},
		{
			EInputKeyType.EHomePlayerBuilding,
			"HomePlayerBuilding"
		},
		{
			EInputKeyType.EHomeBuildingGarbage,
			"HomeBuildingGarbage"
		},
		{
			EInputKeyType.EHomePlayerBag,
			"HomePlayerBag"
		},
		{
			EInputKeyType.EPageChatReturn,
			"PageChatReturn"
		},
		{
			EInputKeyType.EPageBigMapClose,
			"PageBigMapClose"
		},
		{
			EInputKeyType.EPageBigMapInteract,
			"PageBigMapInteract"
		},
		{
			EInputKeyType.EHomeCropMain,
			"HomeCropMain"
		},
		{
			EInputKeyType.EHomeCropSub,
			"HomeCropSub"
		},
		{
			EInputKeyType.EHomeCropShift,
			"HomeCropShift"
		},
		{
			EInputKeyType.ETriggerPlayableInteraction,
			"TriggerPlayableInteraction"
		},
		{
			EInputKeyType.EExitPlayableInteraction,
			"ExitPlayableInteraction"
		},
		{
			EInputKeyType.ETriggerPlayableInteractionAlter1,
			"TriggerPlayableInteractionAlter1"
		},
		{
			EInputKeyType.TriggerPlayableReset,
			"TriggerPlayableReset"
		},
		{
			EInputKeyType.EMainPetCatch,
			"MainPetCatch"
		},
		{
			EInputKeyType.EMainPetStartCatch,
			"MainPetStartCatch"
		},
		{
			EInputKeyType.EMainPetCatchLeft,
			"MainPetCatchLeft"
		},
		{
			EInputKeyType.EMainPetCatchRight,
			"MainPetCatchRight"
		},
		{
			EInputKeyType.EMainPetCatchBall1,
			"MainPetCatchBall1"
		},
		{
			EInputKeyType.EMainPetCatchBall2,
			"MainPetCatchBall2"
		},
		{
			EInputKeyType.EMainPetCatchBall3,
			"MainPetCatchBall3"
		},
		{
			EInputKeyType.EMainPetCatchBall4,
			"MainPetCatchBall4"
		},
		{
			EInputKeyType.EMainPetCatchBall5,
			"MainPetCatchBall5"
		},
		{
			EInputKeyType.EMainPetCatchBall6,
			"MainPetCatchBall6"
		},
		{
			EInputKeyType.EMainPetCatchBallNext,
			"MainPetCatchBallNext"
		},
		{
			EInputKeyType.EMainPetCatchBallPrev,
			"MainPetCatchBallPrev"
		},
		{
			EInputKeyType.EMainPetCatchUseBuffItem1,
			"MainPetCatchUseBuffItem1"
		},
		{
			EInputKeyType.EMainPetCatchUseBuffItem2,
			"MainPetCatchUseBuffItem2"
		},
		{
			EInputKeyType.EMainPetCatchUseBuffItem3,
			"MainPetCatchUseBuffItem3"
		},
		{
			EInputKeyType.EMainPetCatchUseBuffItem4,
			"MainPetCatchUseBuffItem4"
		},
		{
			EInputKeyType.EPageBagShift,
			"PageBagShift"
		},
		{
			EInputKeyType.ESettingChangeKey,
			"SettingChangeKey"
		},
		{
			EInputKeyType.ESelectKiBo1,
			"SelectKiBo1"
		},
		{
			EInputKeyType.ESelectKiBo2,
			"SelectKiBo2"
		},
		{
			EInputKeyType.ESelectKiBo3,
			"SelectKiBo3"
		},
		{
			EInputKeyType.ESelectKiBo4,
			"SelectKiBo4"
		},
		{
			EInputKeyType.ESelectKiBo5,
			"SelectKiBo5"
		},
		{
			EInputKeyType.ESelectKiBo6,
			"SelectKiBo6"
		},
		{
			EInputKeyType.ESelectKiBo7,
			"SelectKiBo7"
		},
		{
			EInputKeyType.ESelectKiBo8,
			"SelectKiBo8"
		},
		{
			EInputKeyType.EConfirmKiBo,
			"ConfirmKiBo"
		},
		{
			EInputKeyType.ECancelKiBo,
			"CancelKiBo"
		},
		{
			EInputKeyType.EKiBoVersusCommonSkill1,
			"KiBoVersusCommonSkill1"
		},
		{
			EInputKeyType.EKiBoVersusCommonSkill2,
			"KiBoVersusCommonSkill2"
		},
		{
			EInputKeyType.EKiBoSkillInfoSwitch1,
			"KiBoSkillInfoSwitch1"
		},
		{
			EInputKeyType.EKiBoSkillInfoSwitch2,
			"KiBoSkillInfoSwitch2"
		},
		{
			EInputKeyType.EKiBoSkillInfoSwitch3,
			"KiBoSkillInfoSwitch3"
		},
		{
			EInputKeyType.EKiBoSkillInfoSwitch4,
			"KiBoSkillInfoSwitch4"
		},
		{
			EInputKeyType.EConfirmKiBoSkill,
			"ConfirmKiBoSkill"
		},
		{
			EInputKeyType.ECancelKiBoSkill,
			"CancelKiBoSkill"
		},
		{
			EInputKeyType.EPetDuelStatistics,
			"PetDuelStatistics"
		},
		{
			EInputKeyType.EKiBoDuelBack,
			"KiBoDuelBack"
		},
		{
			EInputKeyType.ESwitchBirdView,
			"SwitchBirdView"
		},
		{
			EInputKeyType.ENextBox,
			"NextBox"
		},
		{
			EInputKeyType.ELastBox,
			"LastBox"
		},
		{
			EInputKeyType.SwitchSkillTip,
			"SwitchSkillTip"
		},
		{
			EInputKeyType.SwitchPetTagTip,
			"SwitchPetTagTip"
		},
		{
			EInputKeyType.SwitchSkillDetail,
			"SwitchSkillDetail"
		},
		{
			EInputKeyType.ENextPetBox,
			"NextPetBox"
		},
		{
			EInputKeyType.ELastPetBox,
			"LastPetBox"
		},
		{
			EInputKeyType.LookPetBattleTagTip,
			"LookPetBattleTagTip"
		},
		{
			EInputKeyType.LookBattleDuelTagTip,
			"LookBattleDuelTagTip"
		},
		{
			EInputKeyType.LookPetSkillTip,
			"LookPetSkillTip"
		},
		{
			EInputKeyType.SwitchPetSkillDetail,
			"SwitchPetSkillDetail"
		},
		{
			EInputKeyType.ELeftMsgKeyI,
			"MainLeftMsgKeyI"
		},
		{
			EInputKeyType.EleftMsgKeyY,
			"MainLeftMsgKeyY"
		},
		{
			EInputKeyType.EleftMsgKeyN,
			"MainLeftMsgKeyN"
		},
		{
			EInputKeyType.EleftMsgKeyP,
			"MainLeftMsgKeyP"
		},
		{
			EInputKeyType.ETopMsgKeyK,
			"MainTopMsgKeyK"
		},
		{
			EInputKeyType.EDialogSelectUp,
			"DialogSelectUp"
		},
		{
			EInputKeyType.EDialogSelectDown,
			"DialogSelectDown"
		},
		{
			EInputKeyType.EDialogSelectConfirm,
			"DialogSelectConfirm"
		},
		{
			EInputKeyType.EDialogSelectConfirmSpace,
			"DialogSelectConfirmSpace"
		},
		{
			EInputKeyType.EDialogConfirmKeyF,
			"DialogConfirmKeyF"
		},
		{
			EInputKeyType.EDialogConfirmMouseLeft,
			"DailogConfirmMouseLeft"
		},
		{
			EInputKeyType.EInputField,
			"InputFocus"
		},
		{
			EInputKeyType.EShowPetSkill,
			"ShowPetSkill"
		},
		{
			EInputKeyType.EShowPetFactor,
			"ShowPetFactor"
		},
		{
			EInputKeyType.EMultiChat,
			"MultiChat"
		},
		{
			EInputKeyType.EMainProductQuick,
			"MainProductQuick"
		},
		{
			EInputKeyType.EHomeEnterPlowMode,
			"HomeEnterPlowMode"
		},
		{
			EInputKeyType.EHomeEditorPlace,
			"HomeEditorPlace"
		},
		{
			EInputKeyType.EHomeEditorReturn,
			"HomeEditorReturn"
		},
		{
			EInputKeyType.EHomeEditorRotate,
			"HomeEditorRotate"
		},
		{
			EInputKeyType.EHomeEditorAccept,
			"HomeEditorAccept"
		},
		{
			EInputKeyType.EHomeEditorFarmlandEffectTip,
			"HomeEditorFarmlandEffectTip"
		},
		{
			EInputKeyType.ECancelSwapSummon,
			"CancelSwapSummon"
		},
		{
			EInputKeyType.ENestSwapSummon1,
			"NestSwapSummon1"
		},
		{
			EInputKeyType.ENestSwapSummon2,
			"NestSwapSummon2"
		},
		{
			EInputKeyType.ENestSwapSummon3,
			"NestSwapSummon3"
		},
		{
			EInputKeyType.ECloseGuideInfoWindow,
			"CloseGuideInfoWindow"
		},
		{
			EInputKeyType.EShowPreviousGuideInfo,
			"ShowPreviousGuideInfo"
		},
		{
			EInputKeyType.EShowNextGuideInfo,
			"ShowNextGuideInfo"
		},
		{
			EInputKeyType.EPopperPartyClickEsc,
			"PopperPartyClickEsc"
		},
		{
			EInputKeyType.EPopperPartyClickEnter,
			"PopperPartyClickEnter"
		},
		{
			EInputKeyType.EPopperPartyClickMouseLook,
			"PopperPartyClickMouseLook"
		},
		{
			EInputKeyType.EMainOpenGacha,
			"MainOpenGacha"
		},
		{
			EInputKeyType.EMainMenuNumberF1,
			"MainMenuNumberF1"
		},
		{
			EInputKeyType.EMainMenuNumberF2,
			"MainMenuNumberF2"
		},
		{
			EInputKeyType.EMainMenuNumberF3,
			"MainMenuNumberF3"
		},
		{
			EInputKeyType.EMainMenuNumberF4,
			"MainMenuNumberF4"
		},
		{
			EInputKeyType.EMainMenuNumberF5,
			"MainMenuNumberF5"
		},
		{
			EInputKeyType.EMainMenuBagBtn,
			"MainMenuBagBtn"
		},
		{
			EInputKeyType.EMainMenuFormationBtn,
			"MainMenuFormationBtn"
		},
		{
			EInputKeyType.EMainMenuPetBtn,
			"MainMenuPetBtn"
		},
		{
			EInputKeyType.EMainMenuHeroBtn,
			"MainMenuHeroBtn"
		},
		{
			EInputKeyType.EMainOpenBattlePass,
			"MainOpenBattlePass"
		},
		{
			EInputKeyType.EMainKiboCatchShoot,
			"MainKiboCatchShoot"
		},
		{
			EInputKeyType.EMainKiboCatchAim,
			"MainKiboCatchAim"
		},
		{
			EInputKeyType.EPageBagUseItem,
			"PageBag_UseItem"
		},
		{
			EInputKeyType.ESubmit,
			"Submit"
		},
		{
			EInputKeyType.ECancel,
			"Cancel"
		},
		{
			EInputKeyType.EPageMainMenuNavLeftTop,
			"PageMainMenu_NavLeftTop"
		},
		{
			EInputKeyType.EPageMainMenuNavRightTop,
			"PageMainMenu_NavRightTop"
		},
		{
			EInputKeyType.EPageMainMenuChange,
			"PageMainMenu_Change"
		},
		{
			EInputKeyType.EPageMainMenuEyes,
			"PageMainMenu_Eyes"
		},
		{
			EInputKeyType.EPageMainMenuShop,
			"PageMainMenu_Shop"
		},
		{
			EInputKeyType.EPageMainMenuAdventure,
			"PageMainMenu_Adventure"
		},
		{
			EInputKeyType.EPageMainMenuBanner,
			"PageMainMenu_Banner"
		},
		{
			EInputKeyType.EPageMainMenuExitGame,
			"PageMainMenu_ExitGame"
		},
		{
			EInputKeyType.EPageBattlePetCatchLongPressQuit,
			"PageBattlePetCatch_LongPressQuit"
		},
		{
			EInputKeyType.EPageBattlePetCatchPrevCard,
			"PageBattlePetCatch_PrevCard"
		},
		{
			EInputKeyType.EPageBattlePetCatchNextCard,
			"PageBattlePetCatch_NextCard"
		},
		{
			EInputKeyType.EPageBattlePetCatchPrevCardTab,
			"PageBattlePetCatch_PrevCardTab"
		},
		{
			EInputKeyType.EPageBattlePetCatchNextCardTab,
			"PageBattlePetCatch_NextCardTab"
		},
		{
			EInputKeyType.ECommonPrevTab,
			"Common_PrevTab"
		},
		{
			EInputKeyType.ECommonNextTab,
			"Common_NextTab"
		},
		{
			EInputKeyType.ECommonConfirm,
			"Common_Confirm"
		},
		{
			EInputKeyType.ECommonShowItemDetail,
			"Common_ShowItemDetail"
		},
		{
			EInputKeyType.ECommonSearch,
			"Common_Search"
		},
		{
			EInputKeyType.ECommonToggleShowVirtualMouse,
			"Common_ToggleShowVirtualMouse"
		},
		{
			EInputKeyType.EHomePlayerEditRotateCCW,
			"PagePlayerEditInput_RotateCCW"
		},
		{
			EInputKeyType.EHomeEditorToggleAdsorb,
			"PageHomeCropEditor_ToggleAdsorb"
		},
		{
			EInputKeyType.EItemBarPrevPage,
			"UI_ItemBarPrevPage"
		},
		{
			EInputKeyType.EItemBarNextPage,
			"UI_ItemBarNextPage"
		},
		{
			EInputKeyType.EItemBarPrevItem,
			"UI_ItemBarPrevItem"
		},
		{
			EInputKeyType.EItemBarNextItem,
			"UI_ItemBarNextItem"
		},
		{
			EInputKeyType.EModuleLogin_ShowAgeNotice,
			"ModuleLogin_ShowAgeNotice"
		},
		{
			EInputKeyType.EBigMapInputExplore,
			"BigMapInput_Explore"
		},
		{
			EInputKeyType.EBigMapInputWorldMap,
			"BigMapInput_WorldMap"
		},
		{
			EInputKeyType.EBigMapInputMapLevel,
			"BigMapInput_MapLevel"
		},
		{
			EInputKeyType.EBigMapInputReturnToPlayer,
			"BigMapInput_ReturnToPlayer"
		},
		{
			EInputKeyType.EBigMapInputFilter,
			"BigMapInput_Filter"
		},
		{
			EInputKeyType.EBigMapInputCollection,
			"BigMapInput_Collection"
		},
		{
			EInputKeyType.EBigMapInputCancelCollection,
			"BigMapInput_CancelCollection"
		},
		{
			EInputKeyType.EModuleMapCommonInfoTeleport,
			"ModuleMapCommonInfo_Teleport"
		},
		{
			EInputKeyType.EModuleMapCommonInfoTrace,
			"ModuleMapCommonInfo_Trace"
		},
		{
			EInputKeyType.EPageChallengeMainRestart,
			"PageChallengeMain_Restart"
		},
		{
			EInputKeyType.EMainInput_LeaveHome,
			"MainInput_LeaveHome"
		},
		{
			EInputKeyType.EPlayerCreationSelectLeft,
			"PageMOD_SelectLeft"
		},
		{
			EInputKeyType.EPlayerCreationSelectRight,
			"PageMOD_SelectRight"
		},
		{
			EInputKeyType.EPlayerCreationRandomName,
			"PageMOD_RandomName"
		},
		{
			EInputKeyType.EPlayerCreationEnterName,
			"PageMOD_EnterName"
		},
		{
			EInputKeyType.EPlayerCreationReturn,
			"PageMOD_Return"
		},
		{
			EInputKeyType.EPlayerCreationConfirm,
			"PageMOD_Confirm"
		},
		{
			EInputKeyType.EMainInputFocusTaskHUD,
			"MainInput_FocusTaskHUD"
		},
		{
			EInputKeyType.ECommonInteractConfirm,
			"Common_InteractConfirm"
		},
		{
			EInputKeyType.EPageSocialEditRouletteUnloadAll,
			"PageSocialEditRoulette_UnloadAll"
		},
		{
			EInputKeyType.EPageSocialEditRoulettePrevTab,
			"PageSocialEditRoulette_PrevTab"
		},
		{
			EInputKeyType.EPageSocialEditRouletteNextTab,
			"PageSocialEditRoulette_NextTab"
		},
		{
			EInputKeyType.EPageMountEditRouletteNavFilterBar,
			"PageMountEditRoulette_NavFilterBar"
		},
		{
			EInputKeyType.EPageMountEditRoulettePrevTab,
			"PageMountEditRoulette_PrevTab"
		},
		{
			EInputKeyType.EPageMountEditRouletteNextTab,
			"PageMountEditRoulette_NextTab"
		},
		{
			EInputKeyType.EPageDialogueHideUI,
			"PageDialogue_HideUI"
		},
		{
			EInputKeyType.EPageDialogueReview,
			"PageDialogue_Review"
		},
		{
			EInputKeyType.EPageDialogueAutoPlay,
			"PageDialogue_AutoPlay"
		},
		{
			EInputKeyType.EPageDialogueSkip,
			"PageDialogue_Skip"
		},
		{
			EInputKeyType.EPageDialogueSwitchSpeed,
			"PageDialogue_SwitchSpeed"
		},
		{
			EInputKeyType.EPageDialogueContinue,
			"PageDialogue_Continue"
		},
		{
			EInputKeyType.EPageCommonTipToggleShowOption,
			"PageCommonTip_ToggleShowOption"
		},
		{
			EInputKeyType.ECommonInteractUp,
			"Common_InteractUp"
		},
		{
			EInputKeyType.ECommonInteractDown,
			"Common_InteractDown"
		},
		{
			EInputKeyType.EPageWildCollectionBuildingInfoUnlock,
			"PageWildCollectionBuildingInfo_Unlock"
		},
		{
			EInputKeyType.EPageWildCollectionBuildingInfoNavCost,
			"PageWildCollectionBuildingInfo_NavCost"
		},
		{
			EInputKeyType.EPageWildCollectionBuildingInfoToggleTip,
			"PageWildCollectionBuildingInfo_ToggleTip"
		},
		{
			EInputKeyType.EQuickProductStart,
			"UI_QuickProductStart"
		},
		{
			EInputKeyType.EQuickProductMaterialList,
			"UI_QuickProductMaterialList"
		},
		{
			EInputKeyType.EQuickProductAddWishlist,
			"UI_QuickProductAddWishlist"
		},
		{
			EInputKeyType.EQuickProductOpenWishlist,
			"UI_QuickProductOpenWishlist"
		},
		{
			EInputKeyType.EPageProductFocusProductQueue,
			"UI_PageProductFocusProductQueue"
		},
		{
			EInputKeyType.EPageProductKiboManage,
			"UI_PageProductKiboManage"
		},
		{
			EInputKeyType.EModuleStationInfoKiboAdd,
			"UI_ModuleStationInfoKiboAdd"
		},
		{
			EInputKeyType.EModuleStationInfoKiboSwitch,
			"UI_ModuleStationInfoKiboSwitch"
		},
		{
			EInputKeyType.EModuleSelectNumDec,
			"UI_ModuleSelectNumDec"
		},
		{
			EInputKeyType.EModuleSelectNumInc,
			"UI_ModuleSelectNumInc"
		},
		{
			EInputKeyType.EModuleSelectNumMin,
			"UI_ModuleSelectNumMin"
		},
		{
			EInputKeyType.EModuleSelectNumMax,
			"UI_ModuleSelectNumMax"
		},
		{
			EInputKeyType.EMainInputControllerQuickRoulette,
			"MainInput_ControllerQuickRoulette"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteButtonEast,
			"PageControllerQuickRoulette_ButtonEast"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteButtonSouth,
			"PageControllerQuickRoulette_ButtonSouth"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteButtonWest,
			"PageControllerQuickRoulette_ButtonWest"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteButtonNorth,
			"PageControllerQuickRoulette_ButtonNorth"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteDpadRight,
			"PageControllerQuickRoulette_DpadRight"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteDpadDown,
			"PageControllerQuickRoulette_DpadDown"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteDpadLeft,
			"PageControllerQuickRoulette_DpadLeft"
		},
		{
			EInputKeyType.EPageControllerQuickRouletteDpadUp,
			"PageControllerQuickRoulette_DpadUp"
		},
		{
			EInputKeyType.EPageControllerRouletteSwitcherSwitch,
			"PageControllerRouletteSwitcher_Switch"
		},
		{
			EInputKeyType.EPageControllerRouletteSwitcherZoomIn,
			"PageControllerRouletteSwitcher_ZoomIn"
		},
		{
			EInputKeyType.EPageControllerRouletteSwitcherZoomOut,
			"PageControllerRouletteSwitcher_ZoomOut"
		},
		{
			EInputKeyType.EPageControllerRouletteSwitcherEdit,
			"PageControllerRouletteSwitcher_Edit"
		},
		{
			EInputKeyType.EPageControllerRouletteSwitcherLeave,
			"PageControllerRouletteSwitcher_Leave"
		},
		{
			EInputKeyType.EQuickItemBarExit,
			"MainInput_QuickItemBarExit"
		},
		{
			EInputKeyType.EQuickItemBarOpenBag,
			"MainInput_QuickItemBarOpenBag"
		},
		{
			EInputKeyType.EPageHomeCenterNewOnClickGet,
			"PageHomeCenterNew_OnClickGet"
		},
		{
			EInputKeyType.EPageHomeCenterNewOpenManage,
			"PageHomeCenterNew_OpenManage"
		},
		{
			EInputKeyType.EPageHomeRanchNewOpenPastureManager,
			"PageHomeRanchNew_OpenPastureManager"
		},
		{
			EInputKeyType.EPageHomeRanchNewOneClickGet,
			"PageHomeRanchNew_OneClickGet"
		},
		{
			EInputKeyType.EPageHomeRanchNewLevelUp,
			"PageHomeRanchNew_LevelUp"
		},
		{
			EInputKeyType.EPageHomeRanchNewStationKibo,
			"PageHomeRanchNew_StationKibo"
		},
		{
			EInputKeyType.EPageHomeRanchNewSwitchKibo,
			"PageHomeRanchNew_SwitchKibo"
		},
		{
			EInputKeyType.EPageStationDispatch,
			"PageStation_Dispatch"
		},
		{
			EInputKeyType.EPageStationToggleCancelHomeDispatch,
			"PageStation_ToggleCancelHomeDispatch"
		},
		{
			EInputKeyType.EPageStationShowTips,
			"PageStation_ShowTips"
		},
		{
			EInputKeyType.EPageStationOpenManage,
			"PageStation_OpenManage"
		},
		{
			EInputKeyType.EPageHomePastureManagePrevArea,
			"PageHomePastureManage_PrevArea"
		},
		{
			EInputKeyType.EPageHomePastureManageNextArea,
			"PageHomePastureManage_NextArea"
		},
		{
			EInputKeyType.EPageHomePastureManageNavRewardArea,
			"PageHomePastureManage_NavRewardArea"
		},
		{
			EInputKeyType.EPageHomeLaborManageFilter,
			"PageHomeLaborManage_Filter"
		},
		{
			EInputKeyType.EPageMultiplySortFilterReset,
			"PageMultiplySortFilter_Reset"
		},
		{
			EInputKeyType.EPageMultiplySortFilterConfirm,
			"PageMultiplySortFilter_Confirm"
		},
		{
			EInputKeyType.EPageHomeBagPlace,
			"PageHomeBag_Place"
		},
		{
			EInputKeyType.EPageHomeBagSwitchArea,
			"PageHomeBag_SwitchArea"
		},
		{
			EInputKeyType.EPageCommonTipShowItemDetail,
			"PageCommonTip_ShowItemDetail"
		},
		{
			EInputKeyType.ECommonTopBarReturnMain,
			"Common_TopBarReturnMain"
		},
		{
			EInputKeyType.ECommonTopBarHelp,
			"Common_TopBarHelp"
		},
		{
			EInputKeyType.EPageHomeCropBoxOpenNumTip,
			"PageHomeCropBox_OpenNumTip"
		},
		{
			EInputKeyType.EPageHomeCropBoxCloseNumTip,
			"PageHomeCropBox_CloseNumTip"
		},
		{
			EInputKeyType.EPageHomeCropBoxSwitchArea,
			"PageHomeCropBox_SwitchArea"
		},
		{
			EInputKeyType.EPageHomeCropBoxAddAll,
			"PageHomeCropBox_AddAll"
		},
		{
			EInputKeyType.EPageHomeCropBoxChooseSeedPriority,
			"PageHomeCropBox_ChooseSeedPriority"
		},
		{
			EInputKeyType.EPageHomeCropBoxExecute,
			"PageHomeCropBox_Execute"
		},
		{
			EInputKeyType.EPageHomeCropBoxQuickSave,
			"PageHomeCropBox_QuickSave"
		},
		{
			EInputKeyType.EPageHomeCropBoxQuickSaveHalf,
			"PageHomeCropBox_QuickSaveHalf"
		},
		{
			EInputKeyType.EPageWishAddDetailShowItemDetail,
			"PageWishAddDetail_ShowItemDetail"
		},
		{
			EInputKeyType.EModuleMapPointPanelDeleteMode,
			"ModuleMapPointPanel_DeleteMode"
		},
		{
			EInputKeyType.EModuleMapPointPanelCreateTrace,
			"ModuleMapPointPanel_CreateTrace"
		},
		{
			EInputKeyType.EModuleMapPointPanelDeleteConfirm,
			"ModuleMapPointPanel_DeleteConfirm"
		},
		{
			EInputKeyType.EModuleMapPointPanelDropdown,
			"ModuleMapPointPanel_Dropdown"
		},
		{
			EInputKeyType.EPageWishlistRemove,
			"PageWishlist_Remove"
		},
		{
			EInputKeyType.EPageWishlistTomake,
			"PageWishlist_Tomake"
		},
		{
			EInputKeyType.EPageWishlistToggleFold,
			"PageWishlist_ToggleFold"
		},
		{
			EInputKeyType.EPageWishlistToggleMaterial,
			"PageWishlist_ToggleMaterial"
		},
		{
			EInputKeyType.EPageWorldMapLvCurrentLevel,
			"PageWorldMapLv_CurrentLevel"
		},
		{
			EInputKeyType.EHomeBeltPlatformOpenBag,
			"MainInput_HomeBeltOpenBag"
		},
		{
			EInputKeyType.EPageCommonRewardsTipCheckRewards,
			"PageCommonRewardsTip_CheckRewards"
		},
		{
			EInputKeyType.EModuleSelectPetTraining,
			"ModuleSelectPet_Training"
		},
		{
			EInputKeyType.EModuleSelectPetShowProperty,
			"ModuleSelectPet_ShowProperty"
		},
		{
			EInputKeyType.EModuleSelectPetFocusProperty,
			"ModuleSelectPet_FocusProperty"
		},
		{
			EInputKeyType.EModulePetSkillTipsTogglePropertyDetail,
			"ModulePetSkillTips_TogglePropertyDetail"
		},
		{
			EInputKeyType.EPageGiveGiftFavorDetail,
			"PageGiveGift_FavorDetail"
		},
		{
			EInputKeyType.EModuleGiftListConfirmSend,
			"ModuleGiftList_ConfirmSend"
		},
		{
			EInputKeyType.EModuleGiftListGetGift,
			"ModuleGiftList_GetGift"
		},
		{
			EInputKeyType.EModuleFurnitureListConfirmSend,
			"ModuleFurnitureList_ConfirmSend"
		},
		{
			EInputKeyType.EModuleFurnitureListGetGift,
			"ModuleFurnitureList_GetGift"
		},
		{
			EInputKeyType.EPagePetBoxLockItem,
			"PagePetBox_Lock"
		},
		{
			EInputKeyType.EPagePetBoxRenameItem,
			"PagePetBox_Rename"
		},
		{
			EInputKeyType.EPagePetBoxFocusOnPetInfo,
			"PagePetBox_FocusOnPetInfo"
		},
		{
			EInputKeyType.EPagePetBoxFocusOnFilters,
			"PagePetBox_FocusOnFilters"
		},
		{
			EInputKeyType.EModulePetReleaseClearSelect,
			"ModulePetRelease_ClearSelect"
		},
		{
			EInputKeyType.EModulePetReleaseConfirmRelease,
			"ModulePetRelease_ConfirmRelease"
		},
		{
			EInputKeyType.EPagePetReleaseConfirmFocusOnPetList,
			"PagePetReleaseConfirm_FocusOnPetList"
		},
		{
			EInputKeyType.EPagePetReleaseConfirmFocusOnRewardList,
			"PagePetReleaseConfirm_FocusOnRewardList"
		},
		{
			EInputKeyType.EPageHeroFavorabilityDetailRewardReview,
			"PageHeroFavorabilityDetail_RewardReview"
		},
		{
			EInputKeyType.EPageHeroFavorabilityDetailPreviousInfo,
			"PageHeroFavorabilityDetail_PreviousInfo"
		},
		{
			EInputKeyType.EPageHeroFavorabilityDetailNextInfo,
			"PageHeroFavorabilityDetail_NextInfo"
		},
		{
			EInputKeyType.EGamepadUI_Square,
			"GamepadUI_West"
		},
		{
			EInputKeyType.EGamepadUI_Square_Long,
			"GamepadUI_West_Long"
		},
		{
			EInputKeyType.EGamepadUI_Square_Down,
			"GamepadUI_Square_Down"
		},
		{
			EInputKeyType.EGamepadUI_Square_Up,
			"GamepadUI_Square_Up"
		},
		{
			EInputKeyType.EGamepadUI_Cross,
			"GamepadUI_South"
		},
		{
			EInputKeyType.EGamepadUI_Cross_Long,
			"GamepadUI_South_Long"
		},
		{
			EInputKeyType.EGamepadUI_Triangle,
			"GamepadUI_North"
		},
		{
			EInputKeyType.EGamepadUI_Triangle_Long,
			"GamepadUI_North_Long"
		},
		{
			EInputKeyType.EGamepadUI_Circle,
			"GamepadUI_East"
		},
		{
			EInputKeyType.EGamepadUI_Circle_Long,
			"GamepadUI_East_Long"
		},
		{
			EInputKeyType.EGamepadUI_L1,
			"GamepadUI_L1"
		},
		{
			EInputKeyType.EGamepadUI_L1_Down,
			"GamepadUI_L1_Down"
		},
		{
			EInputKeyType.EGamepadUI_L1_Up,
			"GamepadUI_L1_Up"
		},
		{
			EInputKeyType.EGamepadUI_L2,
			"GamepadUI_L2"
		},
		{
			EInputKeyType.EGamepadUI_L3,
			"GamepadUI_L3"
		},
		{
			EInputKeyType.EGamepadUI_L3_Long,
			"GamepadUI_L3_Long"
		},
		{
			EInputKeyType.EGamepadUI_R1,
			"GamepadUI_R1"
		},
		{
			EInputKeyType.EGamepadUI_R1_Down,
			"GamepadUI_R1_Down"
		},
		{
			EInputKeyType.EGamepadUI_R1_Up,
			"GamepadUI_R1_Up"
		},
		{
			EInputKeyType.EGamepadUI_R2,
			"GamepadUI_R2"
		},
		{
			EInputKeyType.EGamepadUI_R3,
			"GamepadUI_R3"
		},
		{
			EInputKeyType.EGamepadUI_Option,
			"GamepadUI_Option"
		},
		{
			EInputKeyType.EGamepadUI_Option_Long,
			"GamepadUI_Option_Long"
		},
		{
			EInputKeyType.EGamepadUI_TouchPad,
			"GamepadUI_Select"
		},
		{
			EInputKeyType.EGamepadUI_TouchPad_Long,
			"GamepadUI_Select_Long"
		},
		{
			EInputKeyType.EGamepadUI_NavigateUp,
			"GamepadUI_NavigateUp"
		},
		{
			EInputKeyType.EGamepadUI_NavigateDown,
			"GamepadUI_NavigateDown"
		},
		{
			EInputKeyType.EGamepadUI_NavigateLeft,
			"GamepadUI_NavigateLeft"
		},
		{
			EInputKeyType.EGamepadUI_NavigateRight,
			"GamepadUI_NavigateRight"
		},
		{
			EInputKeyType.EGamepadUI_DpadUp,
			"GamepadUI_DpadUp"
		},
		{
			EInputKeyType.EGamepadUI_DpadDown,
			"GamepadUI_DpadDown"
		},
		{
			EInputKeyType.EGamepadUI_DpadLeft,
			"GamepadUI_DpadLeft"
		},
		{
			EInputKeyType.EGamepadUI_DpadRight,
			"GamepadUI_DpadRight"
		},
		{
			EInputKeyType.EGamepadUI_LStickUp,
			"GamepadUI_LStickUp"
		},
		{
			EInputKeyType.EGamepadUI_LStickDown,
			"GamepadUI_LStickDown"
		},
		{
			EInputKeyType.EGamepadUI_LStickLeft,
			"GamepadUI_LStickLeft"
		},
		{
			EInputKeyType.EGamepadUI_LStickRight,
			"GamepadUI_LStickRight"
		},
		{
			EInputKeyType.EMainPopperPartySkill,
			"MainPopperPartySkill"
		},
		{
			EInputKeyType.EMainCollectToolChange,
			"MainCollectToolChange"
		},
		{
			EInputKeyType.ECardsBar,
			"CardsBar"
		},
		{
			EInputKeyType.ERotatePlateRotateLeft,
			"RotatePlateRotateLeft"
		},
		{
			EInputKeyType.ERotatePlateRotateRight,
			"RotatePlateRotateRight"
		},
		{
			EInputKeyType.ERotatePlateChangeCircle,
			"RotatePlateChangeCircle"
		},
		{
			EInputKeyType.ERotateJigsawPuzzle,
			"RotateJigsawPuzzle"
		},
		{
			EInputKeyType.EClickJigsawPuzzle,
			"ClickJigsawPuzzle"
		},
		{
			EInputKeyType.EPageHomeCenter,
			"PageHomeCenter"
		},
		{
			EInputKeyType.EChallengeReset,
			"ChallengeReset"
		},
		{
			EInputKeyType.EPageHomeExchangeSellShift,
			"PageHomeExchangeSellShift"
		},
		{
			EInputKeyType.EPageHomeExchangeSellCtrl,
			"PageHomeExchangeSellCtrl"
		},
		{
			EInputKeyType.EPageSkyBattleAttack,
			"SkyBattleAttack"
		},
		{
			EInputKeyType.EPageSkyBattleStoreAttack,
			"SkyBattleStoreAttack"
		},
		{
			EInputKeyType.EPageSkyBattleRushSkill,
			"SkyBattleRushSkill"
		},
		{
			EInputKeyType.ERotateJadeRestoreRotateLeft,
			"RotateJadeRestoreRotateLeft"
		},
		{
			EInputKeyType.ERotateJadeRestoreRotateRight,
			"RotateJadeRestoreRotateRight"
		},
		{
			EInputKeyType.EMidiShootLast,
			"MidiShootLast"
		},
		{
			EInputKeyType.EMidiShootNext,
			"MidiShootNext"
		},
		{
			EInputKeyType.EMidiShootAttack,
			"MidiShootAttack"
		},
		{
			EInputKeyType.EPageCoolRunningSkill,
			"MainCoolRunningSkill"
		},
		{
			EInputKeyType.ERealTimePetCatchSwitchLensPrev,
			"RealTimePetCatchSwitchLensPrev"
		},
		{
			EInputKeyType.ERealTimePetCatchSwitchLensNext,
			"RealTimePetCatchSwitchLensNext"
		},
		{
			EInputKeyType.ERealTimePetCatchUseLens,
			"RealTimePetCatchUseLens"
		},
		{
			EInputKeyType.EMusicGameKeyInputLeft,
			"MusicGameKeyInputLeft"
		},
		{
			EInputKeyType.EMusicGameKeyInputRight,
			"MusicGameKeyInputRight"
		},
		{
			EInputKeyType.EPageGachaGiftLeft,
			"PageGachaGiftLeft"
		},
		{
			EInputKeyType.EPageGachaGiftRight,
			"PageGachaGiftRight"
		},
		{
			EInputKeyType.EPageSkyBattleRollSkill,
			"SkyBattleRollSkill"
		},
		{
			EInputKeyType.EMainRestartGuide,
			"MainRestartGuide"
		},
		{
			EInputKeyType.EPageHomeBagTilde,
			"PageHomeBagTilde"
		},
		{
			EInputKeyType.EMainAutoBattle,
			"MainAutoBattle"
		},
		{
			EInputKeyType.EMainAutoBattleSetting,
			"MainAutoBattleSetting"
		},
		{
			EInputKeyType.ESkillCancel,
			"Skillcancel"
		},
		{
			EInputKeyType.EPagePhotoCapture,
			"PagePhoto_Capture"
		},
		{
			EInputKeyType.EPagePhotoSwitchMode,
			"PagePhoto_SwitchMode"
		}
	};

	public static Dictionary<string, EInputKeyType> Action2InputKeyMap = new Dictionary<string, EInputKeyType>
	{
		{
			"Interact",
			EInputKeyType.EInteract
		},
		{
			"Up",
			EInputKeyType.EUp
		},
		{
			"Down",
			EInputKeyType.EDown
		},
		{
			"Submit",
			EInputKeyType.ESubmit
		},
		{
			"Cancel",
			EInputKeyType.EBack
		},
		{
			"MainEvade",
			EInputKeyType.EMainEvade
		},
		{
			"MainJump",
			EInputKeyType.EMainJump
		},
		{
			"MainCrouch",
			EInputKeyType.EMainCrouch
		},
		{
			"MainSwitchWalkMove",
			EInputKeyType.EMainSwitchWalkMove
		},
		{
			"MainInteraction",
			EInputKeyType.EMainInteraction
		},
		{
			"MainSwitchHero1",
			EInputKeyType.EMainSwitchHero1
		},
		{
			"MainSwitchHero2",
			EInputKeyType.EMainSwitchHero2
		},
		{
			"MainSwitchHero3",
			EInputKeyType.EMainSwitchHero3
		},
		{
			"MainSwitchHero4",
			EInputKeyType.EMainSwitchHero4
		},
		{
			"MainNumber1",
			EInputKeyType.EMainNumber1
		},
		{
			"MainNumber2",
			EInputKeyType.EMainNumber2
		},
		{
			"MainNumber3",
			EInputKeyType.EMainNumber3
		},
		{
			"MainNumber4",
			EInputKeyType.EMainNumber4
		},
		{
			"MainNumber5",
			EInputKeyType.EMainNumber5
		},
		{
			"MainNumber6",
			EInputKeyType.EMainNumber6
		},
		{
			"MainNumber7",
			EInputKeyType.EMainNumber7
		},
		{
			"MainNumber8",
			EInputKeyType.EMainNumber8
		},
		{
			"MainNumber9",
			EInputKeyType.EMainNumber9
		},
		{
			"MainNumberF1",
			EInputKeyType.EMainNumberF1
		},
		{
			"MainNumberF2",
			EInputKeyType.EMainNumberF2
		},
		{
			"MainNumberF3",
			EInputKeyType.EMainNumberF3
		},
		{
			"MainNumberF4",
			EInputKeyType.EMainNumberF4
		},
		{
			"MainNumberF5",
			EInputKeyType.EMainNumberF5
		},
		{
			"MainTab",
			EInputKeyType.EMainTab
		},
		{
			"MainTilde",
			EInputKeyType.EMainTilde
		},
		{
			"MainTildeNext",
			EInputKeyType.EMainTildeNext
		},
		{
			"MainTildePrev",
			EInputKeyType.EMainTildePrev
		},
		{
			"MainMountSlot1",
			EInputKeyType.EMainMountSlot1
		},
		{
			"MainMountSlot2",
			EInputKeyType.EMainMountSlot2
		},
		{
			"MainMountSlot3",
			EInputKeyType.EMainMountSlot3
		},
		{
			"MainMountSlot4",
			EInputKeyType.EMainMountSlot4
		},
		{
			"MainMountRoulette",
			EInputKeyType.EMainMountRoulette
		},
		{
			"MainCallMount",
			EInputKeyType.EMainCallMount
		},
		{
			"MainMountFly",
			EInputKeyType.EMainMountFly
		},
		{
			"MainNowTask",
			EInputKeyType.EMainNowTask
		},
		{
			"MainTalking",
			EInputKeyType.EMainTalking
		},
		{
			"MainSocialRoulette",
			EInputKeyType.EMainSocialRoulette
		},
		{
			"MainMouseLock",
			EInputKeyType.EMainMouseLock
		},
		{
			"MainMouseLockAlways",
			EInputKeyType.EMainMouseLockAlways
		},
		{
			"MainAttack",
			EInputKeyType.EMainAttack
		},
		{
			"MainSkill",
			EInputKeyType.EMainSkill
		},
		{
			"MainUltimateSkill",
			EInputKeyType.EMainUltimateSkill
		},
		{
			"MainPopperPartySkill",
			EInputKeyType.EMainPopperPartySkill
		},
		{
			"MainPetSkill",
			EInputKeyType.EMainPetSkill
		},
		{
			"MainPetSkillRoulette",
			EInputKeyType.EMainPetSkillRoulette
		},
		{
			"MainPetSkillRouletteHold",
			EInputKeyType.EMainPetSkillRouletteHold
		},
		{
			"MainHideShowPet",
			EInputKeyType.EMainHideShowPet
		},
		{
			"BattleGeneTipSwitch",
			EInputKeyType.EBattleGeneTipSwitch
		},
		{
			"MainPetBreakSkill",
			EInputKeyType.EMainPetBreakSkill
		},
		{
			"MainOpenBag",
			EInputKeyType.EMainOpenBag
		},
		{
			"MainOpenTeam",
			EInputKeyType.EMainOpenTeam
		},
		{
			"MainOpenMap",
			EInputKeyType.EMainOpenMap
		},
		{
			"MainOpenHero",
			EInputKeyType.EMainOpenHero
		},
		{
			"MainScanning",
			EInputKeyType.EMainScanning
		},
		{
			"MainBack",
			EInputKeyType.EMainBack
		},
		{
			"MainOpenHome",
			EInputKeyType.EMainOpenHome
		},
		{
			"MainOpenHomeBag",
			EInputKeyType.EMainOpenHomeBag
		},
		{
			"MainOpenTasks",
			EInputKeyType.EMainOpenTasks
		},
		{
			"MainOpenPet",
			EInputKeyType.EMainOpenPet
		},
		{
			"MainOneKeySwitch",
			EInputKeyType.EMainOneKeySwitch
		},
		{
			"MainFlyUp",
			EInputKeyType.EMainFlyUp
		},
		{
			"MainFlyFall",
			EInputKeyType.EMainFlyFall
		},
		{
			"MainFlySprint",
			EInputKeyType.EMainFlySprint
		},
		{
			"MainSwimSprint",
			EInputKeyType.EMainSwimSprint
		},
		{
			"MainLockTarget",
			EInputKeyType.EMainLockTarget
		},
		{
			"MainOpenActivity",
			EInputKeyType.EMainOpenActivity
		},
		{
			"MainTutorial",
			EInputKeyType.EMainTutorial
		},
		{
			"MainOpenGameAct",
			EInputKeyType.EMainOpenGameAct
		},
		{
			"MainOpenEntrustTask",
			EInputKeyType.EMainOpenEntrustTask
		},
		{
			"MainOpenTutorial",
			EInputKeyType.EMainOpenTutorial
		},
		{
			"MainOpenNoviceTask",
			EInputKeyType.EMainOpenNoviceTask
		},
		{
			"MainTaskToMap",
			EInputKeyType.ETaskToMap
		},
		{
			"MainPetGet",
			EInputKeyType.EMainPetGet
		},
		{
			"MainPetCatalog",
			EInputKeyType.EMainPetCatalog
		},
		{
			"MainJourneyShow",
			EInputKeyType.EMainJourneyShow
		},
		{
			"MainLibraryBook",
			EInputKeyType.EMainLibraryBook
		},
		{
			"MainAchievement",
			EInputKeyType.EMainAchievement
		},
		{
			"MainCountermeasures",
			EInputKeyType.EMainCountermeasures
		},
		{
			"MainShowRoulette",
			EInputKeyType.EMainShowRoulette
		},
		{
			"MainShowRouletteEdit",
			EInputKeyType.EMainShowRouletteEdit
		},
		{
			"MainHomeTechnology",
			EInputKeyType.EMainHomeTechnology
		},
		{
			"MainOpenAchieve",
			EInputKeyType.EMainOpenAchieve
		},
		{
			"MainOpenBattlePass",
			EInputKeyType.EMainOpenBattlePass
		},
		{
			"FishingBack",
			EInputKeyType.EFishingBack
		},
		{
			"FishingUp",
			EInputKeyType.EFishingUp
		},
		{
			"FishingDown",
			EInputKeyType.EFishingDown
		},
		{
			"FishingLeft",
			EInputKeyType.EFishingLeft
		},
		{
			"FishingRight",
			EInputKeyType.EFishingRight
		},
		{
			"FishingSprint",
			EInputKeyType.EFishSprint
		},
		{
			"FishingOperate",
			EInputKeyType.EFishOperate
		},
		{
			"HomePlayerRotate",
			EInputKeyType.EHomePlayerEditRotate
		},
		{
			"HomePlayerContinue",
			EInputKeyType.EHomePlayerContinue
		},
		{
			"HomePlayerLook",
			EInputKeyType.EHomePlayerLook
		},
		{
			"HomePlayerBuilding",
			EInputKeyType.EHomePlayerBuilding
		},
		{
			"HomeBuildingGarbage",
			EInputKeyType.EHomeBuildingGarbage
		},
		{
			"HomePlayerBag",
			EInputKeyType.EHomePlayerBag
		},
		{
			"PageChatReturn",
			EInputKeyType.EPageChatReturn
		},
		{
			"PageBigMapClose",
			EInputKeyType.EPageBigMapClose
		},
		{
			"PageBigMapInteract",
			EInputKeyType.EPageBigMapInteract
		},
		{
			"HomeCropMain",
			EInputKeyType.EHomeCropMain
		},
		{
			"HomeCropSub",
			EInputKeyType.EHomeCropSub
		},
		{
			"HomeCropShift",
			EInputKeyType.EHomeCropShift
		},
		{
			"TriggerPlayableInteraction",
			EInputKeyType.ETriggerPlayableInteraction
		},
		{
			"ExitPlayableInteraction",
			EInputKeyType.EExitPlayableInteraction
		},
		{
			"TriggerPlayableInteractionAlter1",
			EInputKeyType.ETriggerPlayableInteractionAlter1
		},
		{
			"TriggerPlayableReset",
			EInputKeyType.TriggerPlayableReset
		},
		{
			"MainCollectToolChange",
			EInputKeyType.EMainCollectToolChange
		},
		{
			"MainPetCatch",
			EInputKeyType.EMainPetCatch
		},
		{
			"MainPetStartCatch",
			EInputKeyType.EMainPetStartCatch
		},
		{
			"MainPetCatchLeft",
			EInputKeyType.EMainPetCatchLeft
		},
		{
			"MainPetCatchRight",
			EInputKeyType.EMainPetCatchRight
		},
		{
			"MainPetCatchBall1",
			EInputKeyType.EMainPetCatchBall1
		},
		{
			"MainPetCatchBall2",
			EInputKeyType.EMainPetCatchBall2
		},
		{
			"MainPetCatchBall3",
			EInputKeyType.EMainPetCatchBall3
		},
		{
			"MainPetCatchBall4",
			EInputKeyType.EMainPetCatchBall4
		},
		{
			"MainPetCatchBall5",
			EInputKeyType.EMainPetCatchBall5
		},
		{
			"MainPetCatchBall6",
			EInputKeyType.EMainPetCatchBall6
		},
		{
			"MainPetCatchBallNext",
			EInputKeyType.EMainPetCatchBallNext
		},
		{
			"MainPetCatchBallPrev",
			EInputKeyType.EMainPetCatchBallPrev
		},
		{
			"MainPetCatchUseBuffItem1",
			EInputKeyType.EMainPetCatchUseBuffItem1
		},
		{
			"MainPetCatchUseBuffItem2",
			EInputKeyType.EMainPetCatchUseBuffItem2
		},
		{
			"MainPetCatchUseBuffItem3",
			EInputKeyType.EMainPetCatchUseBuffItem3
		},
		{
			"MainPetCatchUseBuffItem4",
			EInputKeyType.EMainPetCatchUseBuffItem4
		},
		{
			"CardsBar",
			EInputKeyType.ECardsBar
		},
		{
			"MainQuickItemBar",
			EInputKeyType.EMainQuickItemBar
		},
		{
			"PageBagShift",
			EInputKeyType.EPageBagShift
		},
		{
			"RotatePlateRotateLeft",
			EInputKeyType.ERotatePlateRotateLeft
		},
		{
			"RotatePlateRotateRight",
			EInputKeyType.ERotatePlateRotateRight
		},
		{
			"RotatePlateChangeCircle",
			EInputKeyType.ERotatePlateChangeCircle
		},
		{
			"RotateJigsawPuzzle",
			EInputKeyType.ERotateJigsawPuzzle
		},
		{
			"ClickJigsawPuzzle",
			EInputKeyType.EClickJigsawPuzzle
		},
		{
			"SettingChangeKey",
			EInputKeyType.ESettingChangeKey
		},
		{
			"SelectKiBo1",
			EInputKeyType.ESelectKiBo1
		},
		{
			"SelectKiBo2",
			EInputKeyType.ESelectKiBo2
		},
		{
			"SelectKiBo3",
			EInputKeyType.ESelectKiBo3
		},
		{
			"SelectKiBo4",
			EInputKeyType.ESelectKiBo4
		},
		{
			"SelectKiBo5",
			EInputKeyType.ESelectKiBo5
		},
		{
			"SelectKiBo6",
			EInputKeyType.ESelectKiBo6
		},
		{
			"SelectKiBo7",
			EInputKeyType.ESelectKiBo7
		},
		{
			"SelectKiBo8",
			EInputKeyType.ESelectKiBo8
		},
		{
			"ConfirmKiBo",
			EInputKeyType.EConfirmKiBo
		},
		{
			"CancelKiBo",
			EInputKeyType.ECancelKiBo
		},
		{
			"KiBoVersusCommonSkill1",
			EInputKeyType.EKiBoVersusCommonSkill1
		},
		{
			"KiBoVersusCommonSkill2",
			EInputKeyType.EKiBoVersusCommonSkill2
		},
		{
			"KiBoSkillInfoSwitch1",
			EInputKeyType.EKiBoSkillInfoSwitch1
		},
		{
			"KiBoSkillInfoSwitch2",
			EInputKeyType.EKiBoSkillInfoSwitch2
		},
		{
			"KiBoSkillInfoSwitch3",
			EInputKeyType.EKiBoSkillInfoSwitch3
		},
		{
			"KiBoSkillInfoSwitch4",
			EInputKeyType.EKiBoSkillInfoSwitch4
		},
		{
			"ConfirmKiBoSkill",
			EInputKeyType.EConfirmKiBoSkill
		},
		{
			"CancelKiBoSkill",
			EInputKeyType.ECancelKiBoSkill
		},
		{
			"PetDuelStatistics",
			EInputKeyType.EPetDuelStatistics
		},
		{
			"KiBoDuelBack",
			EInputKeyType.EKiBoDuelBack
		},
		{
			"SwitchBirdView",
			EInputKeyType.ESwitchBirdView
		},
		{
			"PopperPartyClickEsc",
			EInputKeyType.EPopperPartyClickEsc
		},
		{
			"PopperPartyClickEnter",
			EInputKeyType.EPopperPartyClickEnter
		},
		{
			"PopperPartyClickMouseLook",
			EInputKeyType.EPopperPartyClickMouseLook
		},
		{
			"NextBox",
			EInputKeyType.ENextBox
		},
		{
			"LastBox",
			EInputKeyType.ELastBox
		},
		{
			"SwitchSkillTip",
			EInputKeyType.SwitchSkillTip
		},
		{
			"SwitchPetTagTip",
			EInputKeyType.SwitchPetTagTip
		},
		{
			"SwitchSkillDetail",
			EInputKeyType.SwitchSkillDetail
		},
		{
			"NextPetBox",
			EInputKeyType.ENextPetBox
		},
		{
			"LastPetBox",
			EInputKeyType.ELastPetBox
		},
		{
			"LookPetBattleTagTip",
			EInputKeyType.LookPetBattleTagTip
		},
		{
			"LookBattleDuelTagTip",
			EInputKeyType.LookBattleDuelTagTip
		},
		{
			"LookPetSkillTip",
			EInputKeyType.LookPetSkillTip
		},
		{
			"SwitchPetSkillDetail",
			EInputKeyType.SwitchPetSkillDetail
		},
		{
			"MainLeftMsgKeyI",
			EInputKeyType.ELeftMsgKeyI
		},
		{
			"MainLeftMsgKeyY",
			EInputKeyType.EleftMsgKeyY
		},
		{
			"MainLeftMsgKeyN",
			EInputKeyType.EleftMsgKeyN
		},
		{
			"MainLeftMsgKeyP",
			EInputKeyType.EleftMsgKeyP
		},
		{
			"MainTopMsgKeyK",
			EInputKeyType.ETopMsgKeyK
		},
		{
			"DialogSelectUp",
			EInputKeyType.EDialogSelectUp
		},
		{
			"DialogSelectDown",
			EInputKeyType.EDialogSelectDown
		},
		{
			"DialogSelectConfirm",
			EInputKeyType.EDialogSelectConfirm
		},
		{
			"DialogSelectConfirmSpace",
			EInputKeyType.EDialogSelectConfirmSpace
		},
		{
			"DialogConfirmKeyF",
			EInputKeyType.EDialogConfirmKeyF
		},
		{
			"DailogConfirmMouseLeft",
			EInputKeyType.EDialogConfirmMouseLeft
		},
		{
			"InputFocus",
			EInputKeyType.EInputField
		},
		{
			"ShowPetSkill",
			EInputKeyType.EShowPetSkill
		},
		{
			"ShowPetFactor",
			EInputKeyType.EShowPetFactor
		},
		{
			"MultiChat",
			EInputKeyType.EMultiChat
		},
		{
			"MainProductQuick",
			EInputKeyType.EMainProductQuick
		},
		{
			"HomeEnterPlowMode",
			EInputKeyType.EHomeEnterPlowMode
		},
		{
			"PageHomeCenter",
			EInputKeyType.EPageHomeCenter
		},
		{
			"HomeEditorPlace",
			EInputKeyType.EHomeEditorPlace
		},
		{
			"HomeEditorReturn",
			EInputKeyType.EHomeEditorReturn
		},
		{
			"HomeEditorRotate",
			EInputKeyType.EHomeEditorRotate
		},
		{
			"HomeEditorAccept",
			EInputKeyType.EHomeEditorAccept
		},
		{
			"HomeEditorFarmlandEffectTip",
			EInputKeyType.EHomeEditorFarmlandEffectTip
		},
		{
			"HomeEditorToggleAdsorb",
			EInputKeyType.EHomeEditorToggleAdsorb
		},
		{
			"PageHomeExchangeSellShift",
			EInputKeyType.EPageHomeExchangeSellShift
		},
		{
			"PageHomeExchangeSellCtrl",
			EInputKeyType.EPageHomeExchangeSellCtrl
		},
		{
			"CancelSwapSummon",
			EInputKeyType.ECancelSwapSummon
		},
		{
			"NestSwapSummon1",
			EInputKeyType.ENestSwapSummon1
		},
		{
			"NestSwapSummon2",
			EInputKeyType.ENestSwapSummon2
		},
		{
			"NestSwapSummon3",
			EInputKeyType.ENestSwapSummon3
		},
		{
			"CloseGuideInfoWindow",
			EInputKeyType.ECloseGuideInfoWindow
		},
		{
			"ShowPreviousGuideInfo",
			EInputKeyType.EShowPreviousGuideInfo
		},
		{
			"ShowNextGuideInfo",
			EInputKeyType.EShowNextGuideInfo
		},
		{
			"MainOpenGacha",
			EInputKeyType.EMainOpenGacha
		},
		{
			"MainMenuNumberF1",
			EInputKeyType.EMainMenuNumberF1
		},
		{
			"MainMenuNumberF2",
			EInputKeyType.EMainMenuNumberF2
		},
		{
			"MainMenuNumberF3",
			EInputKeyType.EMainMenuNumberF3
		},
		{
			"MainMenuNumberF4",
			EInputKeyType.EMainMenuNumberF4
		},
		{
			"MainMenuNumberF5",
			EInputKeyType.EMainMenuNumberF5
		},
		{
			"MainMenuBagBtn",
			EInputKeyType.EMainMenuBagBtn
		},
		{
			"MainMenuFormationBtn",
			EInputKeyType.EMainMenuFormationBtn
		},
		{
			"MainMenuPetBtn",
			EInputKeyType.EMainMenuPetBtn
		},
		{
			"MainMenuHeroBtn",
			EInputKeyType.EMainMenuHeroBtn
		},
		{
			"SkyBattleAttack",
			EInputKeyType.EPageSkyBattleAttack
		},
		{
			"SkyBattleStoreAttack",
			EInputKeyType.EPageSkyBattleStoreAttack
		},
		{
			"SkyBattleRushSkill",
			EInputKeyType.EPageSkyBattleRushSkill
		},
		{
			"MainKiboCatchShoot",
			EInputKeyType.EMainKiboCatchShoot
		},
		{
			"MainKiboCatchAim",
			EInputKeyType.EMainKiboCatchAim
		},
		{
			"RotateJadeRestoreRotateLeft",
			EInputKeyType.ERotateJadeRestoreRotateLeft
		},
		{
			"RotateJadeRestoreRotateRight",
			EInputKeyType.ERotateJadeRestoreRotateRight
		},
		{
			"MidiShootLast",
			EInputKeyType.EMidiShootLast
		},
		{
			"MidiShootNext",
			EInputKeyType.EMidiShootNext
		},
		{
			"MidiShootAttack",
			EInputKeyType.EMidiShootAttack
		},
		{
			"MainCoolRunningSkill",
			EInputKeyType.EPageCoolRunningSkill
		},
		{
			"RealTimePetCatchSwitchLensPrev",
			EInputKeyType.ERealTimePetCatchSwitchLensPrev
		},
		{
			"RealTimePetCatchSwitchLensNext",
			EInputKeyType.ERealTimePetCatchSwitchLensNext
		},
		{
			"RealTimePetCatchUseLens",
			EInputKeyType.ERealTimePetCatchUseLens
		},
		{
			"MusicGameKeyInputLeft",
			EInputKeyType.EMusicGameKeyInputLeft
		},
		{
			"MusicGameKeyInputRight",
			EInputKeyType.EMusicGameKeyInputRight
		},
		{
			"PageGachaGiftLeft",
			EInputKeyType.EPageGachaGiftLeft
		},
		{
			"PageGachaGiftRight",
			EInputKeyType.EPageGachaGiftRight
		},
		{
			"SkyBattleRollSkill",
			EInputKeyType.EPageSkyBattleRollSkill
		},
		{
			"PagePlayerEditInput_RotateCCW",
			EInputKeyType.EHomePlayerEditRotateCCW
		},
		{
			"PageHomeCropEditor_ToggleAdsorb",
			EInputKeyType.EHomeEditorToggleAdsorb
		},
		{
			"UI_ItemBarPrevPage",
			EInputKeyType.EItemBarPrevPage
		},
		{
			"UI_ItemBarNextPage",
			EInputKeyType.EItemBarNextPage
		},
		{
			"UI_ItemBarPrevItem",
			EInputKeyType.EItemBarPrevItem
		},
		{
			"UI_ItemBarNextItem",
			EInputKeyType.EItemBarNextItem
		},
		{
			"PageMOD_SelectLeft",
			EInputKeyType.EPlayerCreationSelectLeft
		},
		{
			"PageMOD_SelectRight",
			EInputKeyType.EPlayerCreationSelectRight
		},
		{
			"PageMOD_RandomName",
			EInputKeyType.EPlayerCreationRandomName
		},
		{
			"PageMOD_EnterName",
			EInputKeyType.EPlayerCreationEnterName
		},
		{
			"PageMOD_Return",
			EInputKeyType.EPlayerCreationReturn
		},
		{
			"PageMOD_Confirm",
			EInputKeyType.EPlayerCreationConfirm
		},
		{
			"UI_QuickProductStart",
			EInputKeyType.EQuickProductStart
		},
		{
			"UI_QuickProductMaterialList",
			EInputKeyType.EQuickProductMaterialList
		},
		{
			"UI_QuickProductAddWishlist",
			EInputKeyType.EQuickProductAddWishlist
		},
		{
			"UI_QuickProductOpenWishlist",
			EInputKeyType.EQuickProductOpenWishlist
		},
		{
			"UI_PageProductFocusProductQueue",
			EInputKeyType.EPageProductFocusProductQueue
		},
		{
			"UI_PageProductKiboManage",
			EInputKeyType.EPageProductKiboManage
		},
		{
			"UI_ModuleStationInfoKiboAdd",
			EInputKeyType.EModuleStationInfoKiboAdd
		},
		{
			"UI_ModuleStationInfoKiboSwitch",
			EInputKeyType.EModuleStationInfoKiboSwitch
		},
		{
			"UI_ModuleSelectNumDec",
			EInputKeyType.EModuleSelectNumDec
		},
		{
			"UI_ModuleSelectNumInc",
			EInputKeyType.EModuleSelectNumInc
		},
		{
			"UI_ModuleSelectNumMin",
			EInputKeyType.EModuleSelectNumMin
		},
		{
			"UI_ModuleSelectNumMax",
			EInputKeyType.EModuleSelectNumMax
		},
		{
			"MainInput_QuickItemBarExit",
			EInputKeyType.EQuickItemBarExit
		},
		{
			"MainInput_QuickItemBarOpenBag",
			EInputKeyType.EQuickItemBarOpenBag
		},
		{
			"PageWishAddDetail_ShowItemDetail",
			EInputKeyType.EPageWishAddDetailShowItemDetail
		},
		{
			"MainInput_HomeBeltOpenBag",
			EInputKeyType.EHomeBeltPlatformOpenBag
		},
		{
			"PageBag_UseItem",
			EInputKeyType.EPageBagUseItem
		},
		{
			"PageMainMenu_NavLeftTop",
			EInputKeyType.EPageMainMenuNavLeftTop
		},
		{
			"PageMainMenu_NavRightTop",
			EInputKeyType.EPageMainMenuNavRightTop
		},
		{
			"PageMainMenu_Change",
			EInputKeyType.EPageMainMenuChange
		},
		{
			"PageMainMenu_Eyes",
			EInputKeyType.EPageMainMenuEyes
		},
		{
			"PageMainMenu_Shop",
			EInputKeyType.EPageMainMenuShop
		},
		{
			"PageMainMenu_Adventure",
			EInputKeyType.EPageMainMenuAdventure
		},
		{
			"PageMainMenu_Banner",
			EInputKeyType.EPageMainMenuBanner
		},
		{
			"PageMainMenu_ExitGame",
			EInputKeyType.EPageMainMenuExitGame
		},
		{
			"PageBattlePetCatch_LongPressQuit",
			EInputKeyType.EPageBattlePetCatchLongPressQuit
		},
		{
			"PageBattlePetCatch_PrevCard",
			EInputKeyType.EPageBattlePetCatchPrevCard
		},
		{
			"PageBattlePetCatch_NextCard",
			EInputKeyType.EPageBattlePetCatchNextCard
		},
		{
			"PageBattlePetCatch_PrevCardTab",
			EInputKeyType.EPageBattlePetCatchPrevCardTab
		},
		{
			"PageBattlePetCatch_NextCardTab",
			EInputKeyType.EPageBattlePetCatchNextCardTab
		},
		{
			"Common_PrevTab",
			EInputKeyType.ECommonPrevTab
		},
		{
			"Common_NextTab",
			EInputKeyType.ECommonNextTab
		},
		{
			"Common_Confirm",
			EInputKeyType.ECommonConfirm
		},
		{
			"Common_ShowItemDetail",
			EInputKeyType.ECommonShowItemDetail
		},
		{
			"Common_Search",
			EInputKeyType.ECommonSearch
		},
		{
			"Common_ToggleShowVirtualMouse",
			EInputKeyType.ECommonToggleShowVirtualMouse
		},
		{
			"ModuleLogin_ShowAgeNotice",
			EInputKeyType.EModuleLogin_ShowAgeNotice
		},
		{
			"BigMapInput_Explore",
			EInputKeyType.EBigMapInputExplore
		},
		{
			"BigMapInput_WorldMap",
			EInputKeyType.EBigMapInputWorldMap
		},
		{
			"BigMapInput_MapLevel",
			EInputKeyType.EBigMapInputMapLevel
		},
		{
			"BigMapInput_ReturnToPlayer",
			EInputKeyType.EBigMapInputReturnToPlayer
		},
		{
			"BigMapInput_Filter",
			EInputKeyType.EBigMapInputFilter
		},
		{
			"BigMapInput_Collection",
			EInputKeyType.EBigMapInputCollection
		},
		{
			"BigMapInput_CancelCollection",
			EInputKeyType.EBigMapInputCancelCollection
		},
		{
			"ModuleMapCommonInfo_Teleport",
			EInputKeyType.EModuleMapCommonInfoTeleport
		},
		{
			"ModuleMapCommonInfo_Trace",
			EInputKeyType.EModuleMapCommonInfoTrace
		},
		{
			"PageChallengeMain_Restart",
			EInputKeyType.EPageChallengeMainRestart
		},
		{
			"ChallengeReset",
			EInputKeyType.EChallengeReset
		},
		{
			"MainInput_LeaveHome",
			EInputKeyType.EMainInput_LeaveHome
		},
		{
			"PageDialogue_HideUI",
			EInputKeyType.EPageDialogueHideUI
		},
		{
			"PageDialogue_Review",
			EInputKeyType.EPageDialogueReview
		},
		{
			"PageDialogue_AutoPlay",
			EInputKeyType.EPageDialogueAutoPlay
		},
		{
			"PageDialogue_Skip",
			EInputKeyType.EPageDialogueSkip
		},
		{
			"PageDialogue_SwitchSpeed",
			EInputKeyType.EPageDialogueSwitchSpeed
		},
		{
			"PageDialogue_Continue",
			EInputKeyType.EPageDialogueContinue
		},
		{
			"PageCommonTip_ToggleShowOption",
			EInputKeyType.EPageCommonTipToggleShowOption
		},
		{
			"Common_InteractUp",
			EInputKeyType.ECommonInteractUp
		},
		{
			"Common_InteractDown",
			EInputKeyType.ECommonInteractDown
		},
		{
			"PageWildCollectionBuildingInfo_Unlock",
			EInputKeyType.EPageWildCollectionBuildingInfoUnlock
		},
		{
			"PageWildCollectionBuildingInfo_NavCost",
			EInputKeyType.EPageWildCollectionBuildingInfoNavCost
		},
		{
			"PageWildCollectionBuildingInfo_ToggleTip",
			EInputKeyType.EPageWildCollectionBuildingInfoToggleTip
		},
		{
			"MainInput_ControllerQuickRoulette",
			EInputKeyType.EMainInputControllerQuickRoulette
		},
		{
			"PageControllerQuickRoulette_ButtonEast",
			EInputKeyType.EPageControllerQuickRouletteButtonEast
		},
		{
			"PageControllerQuickRoulette_ButtonSouth",
			EInputKeyType.EPageControllerQuickRouletteButtonSouth
		},
		{
			"PageControllerQuickRoulette_ButtonWest",
			EInputKeyType.EPageControllerQuickRouletteButtonWest
		},
		{
			"PageControllerQuickRoulette_ButtonNorth",
			EInputKeyType.EPageControllerQuickRouletteButtonNorth
		},
		{
			"PageControllerQuickRoulette_DpadRight",
			EInputKeyType.EPageControllerQuickRouletteDpadRight
		},
		{
			"PageControllerQuickRoulette_DpadDown",
			EInputKeyType.EPageControllerQuickRouletteDpadDown
		},
		{
			"PageControllerQuickRoulette_DpadLeft",
			EInputKeyType.EPageControllerQuickRouletteDpadLeft
		},
		{
			"PageControllerQuickRoulette_DpadUp",
			EInputKeyType.EPageControllerQuickRouletteDpadUp
		},
		{
			"PageControllerRouletteSwitcher_Switch",
			EInputKeyType.EPageControllerRouletteSwitcherSwitch
		},
		{
			"PageControllerRouletteSwitcher_ZoomIn",
			EInputKeyType.EPageControllerRouletteSwitcherZoomIn
		},
		{
			"PageControllerRouletteSwitcher_ZoomOut",
			EInputKeyType.EPageControllerRouletteSwitcherZoomOut
		},
		{
			"PageControllerRouletteSwitcher_Edit",
			EInputKeyType.EPageControllerRouletteSwitcherEdit
		},
		{
			"PageControllerRouletteSwitcher_Leave",
			EInputKeyType.EPageControllerRouletteSwitcherLeave
		},
		{
			"PageHomeCenterNew_OnClickGet",
			EInputKeyType.EPageHomeCenterNewOnClickGet
		},
		{
			"PageHomeCenterNew_OpenManage",
			EInputKeyType.EPageHomeCenterNewOpenManage
		},
		{
			"PageHomeRanchNew_OpenPastureManager",
			EInputKeyType.EPageHomeRanchNewOpenPastureManager
		},
		{
			"PageHomeRanchNew_OneClickGet",
			EInputKeyType.EPageHomeRanchNewOneClickGet
		},
		{
			"PageHomeRanchNew_LevelUp",
			EInputKeyType.EPageHomeRanchNewLevelUp
		},
		{
			"PageHomeRanchNew_StationKibo",
			EInputKeyType.EPageHomeRanchNewStationKibo
		},
		{
			"PageHomeRanchNew_SwitchKibo",
			EInputKeyType.EPageHomeRanchNewSwitchKibo
		},
		{
			"PageStation_Dispatch",
			EInputKeyType.EPageStationDispatch
		},
		{
			"PageStation_ToggleCancelHomeDispatch",
			EInputKeyType.EPageStationToggleCancelHomeDispatch
		},
		{
			"PageStation_ShowTips",
			EInputKeyType.EPageStationShowTips
		},
		{
			"PageStation_OpenManage",
			EInputKeyType.EPageStationOpenManage
		},
		{
			"PageHomePastureManage_PrevArea",
			EInputKeyType.EPageHomePastureManagePrevArea
		},
		{
			"PageHomePastureManage_NextArea",
			EInputKeyType.EPageHomePastureManageNextArea
		},
		{
			"PageHomePastureManage_NavRewardArea",
			EInputKeyType.EPageHomePastureManageNavRewardArea
		},
		{
			"PageHomeLaborManage_Filter",
			EInputKeyType.EPageHomeLaborManageFilter
		},
		{
			"PageMultiplySortFilter_Reset",
			EInputKeyType.EPageMultiplySortFilterReset
		},
		{
			"PageMultiplySortFilter_Confirm",
			EInputKeyType.EPageMultiplySortFilterConfirm
		},
		{
			"PageHomeBag_Place",
			EInputKeyType.EPageHomeBagPlace
		},
		{
			"PageHomeBag_SwitchArea",
			EInputKeyType.EPageHomeBagSwitchArea
		},
		{
			"PageCommonTip_ShowItemDetail",
			EInputKeyType.EPageCommonTipShowItemDetail
		},
		{
			"Common_TopBarReturnMain",
			EInputKeyType.ECommonTopBarReturnMain
		},
		{
			"Common_TopBarHelp",
			EInputKeyType.ECommonTopBarHelp
		},
		{
			"PageHomeCropBox_OpenNumTip",
			EInputKeyType.EPageHomeCropBoxOpenNumTip
		},
		{
			"PageHomeCropBox_CloseNumTip",
			EInputKeyType.EPageHomeCropBoxCloseNumTip
		},
		{
			"PageHomeCropBox_SwitchArea",
			EInputKeyType.EPageHomeCropBoxSwitchArea
		},
		{
			"PageHomeCropBox_AddAll",
			EInputKeyType.EPageHomeCropBoxAddAll
		},
		{
			"PageHomeCropBox_ChooseSeedPriority",
			EInputKeyType.EPageHomeCropBoxChooseSeedPriority
		},
		{
			"PageHomeCropBox_Execute",
			EInputKeyType.EPageHomeCropBoxExecute
		},
		{
			"PageHomeCropBox_QuickSave",
			EInputKeyType.EPageHomeCropBoxQuickSave
		},
		{
			"PageHomeCropBox_QuickSaveHalf",
			EInputKeyType.EPageHomeCropBoxQuickSaveHalf
		},
		{
			"ModuleMapPointPanel_DeleteMode",
			EInputKeyType.EModuleMapPointPanelDeleteMode
		},
		{
			"ModuleMapPointPanel_CreateTrace",
			EInputKeyType.EModuleMapPointPanelCreateTrace
		},
		{
			"ModuleMapPointPanel_DeleteConfirm",
			EInputKeyType.EModuleMapPointPanelDeleteConfirm
		},
		{
			"ModuleMapPointPanel_Dropdown",
			EInputKeyType.EModuleMapPointPanelDropdown
		},
		{
			"PageWishlist_Remove",
			EInputKeyType.EPageWishlistRemove
		},
		{
			"PageWishlist_Tomake",
			EInputKeyType.EPageWishlistTomake
		},
		{
			"PageWishlist_ToggleFold",
			EInputKeyType.EPageWishlistToggleFold
		},
		{
			"PageWishlist_ToggleMaterial",
			EInputKeyType.EPageWishlistToggleMaterial
		},
		{
			"PageWorldMapLv_CurrentLevel",
			EInputKeyType.EPageWorldMapLvCurrentLevel
		},
		{
			"PageCommonRewardsTip_CheckRewards",
			EInputKeyType.EPageCommonRewardsTipCheckRewards
		},
		{
			"MainInput_FocusTaskHUD",
			EInputKeyType.EMainInputFocusTaskHUD
		},
		{
			"Common_InteractConfirm",
			EInputKeyType.ECommonInteractConfirm
		},
		{
			"PageSocialEditRoulette_UnloadAll",
			EInputKeyType.EPageSocialEditRouletteUnloadAll
		},
		{
			"PageSocialEditRoulette_PrevTab",
			EInputKeyType.EPageSocialEditRoulettePrevTab
		},
		{
			"PageSocialEditRoulette_NextTab",
			EInputKeyType.EPageSocialEditRouletteNextTab
		},
		{
			"PageMountEditRoulette_NavFilterBar",
			EInputKeyType.EPageMountEditRouletteNavFilterBar
		},
		{
			"PageMountEditRoulette_PrevTab",
			EInputKeyType.EPageMountEditRoulettePrevTab
		},
		{
			"PageMountEditRoulette_NextTab",
			EInputKeyType.EPageMountEditRouletteNextTab
		},
		{
			"ModuleSelectPet_Training",
			EInputKeyType.EModuleSelectPetTraining
		},
		{
			"ModuleSelectPet_ShowProperty",
			EInputKeyType.EModuleSelectPetShowProperty
		},
		{
			"ModuleSelectPet_FocusProperty",
			EInputKeyType.EModuleSelectPetFocusProperty
		},
		{
			"ModulePetSkillTips_TogglePropertyDetail",
			EInputKeyType.EModulePetSkillTipsTogglePropertyDetail
		},
		{
			"PageGiveGift_FavorDetail",
			EInputKeyType.EPageGiveGiftFavorDetail
		},
		{
			"ModuleGiftList_ConfirmSend",
			EInputKeyType.EModuleGiftListConfirmSend
		},
		{
			"ModuleGiftList_GetGift",
			EInputKeyType.EModuleGiftListGetGift
		},
		{
			"ModuleFurnitureList_ConfirmSend",
			EInputKeyType.EModuleFurnitureListConfirmSend
		},
		{
			"ModuleFurnitureList_GetGift",
			EInputKeyType.EModuleFurnitureListGetGift
		},
		{
			"PageHeroFavorabilityDetail_RewardReview",
			EInputKeyType.EPageHeroFavorabilityDetailRewardReview
		},
		{
			"PageHeroFavorabilityDetail_PreviousInfo",
			EInputKeyType.EPageHeroFavorabilityDetailPreviousInfo
		},
		{
			"PageHeroFavorabilityDetail_NextInfo",
			EInputKeyType.EPageHeroFavorabilityDetailNextInfo
		},
		{
			"PagePetBox_Lock",
			EInputKeyType.EPagePetBoxLockItem
		},
		{
			"PagePetBox_Rename",
			EInputKeyType.EPagePetBoxRenameItem
		},
		{
			"PagePetBox_FocusOnPetInfo",
			EInputKeyType.EPagePetBoxFocusOnPetInfo
		},
		{
			"PagePetBox_FocusOnFilters",
			EInputKeyType.EPagePetBoxFocusOnFilters
		},
		{
			"ModulePetRelease_ClearSelect",
			EInputKeyType.EModulePetReleaseClearSelect
		},
		{
			"ModulePetRelease_ConfirmRelease",
			EInputKeyType.EModulePetReleaseConfirmRelease
		},
		{
			"PagePetReleaseConfirm_FocusOnPetList",
			EInputKeyType.EPagePetReleaseConfirmFocusOnPetList
		},
		{
			"PagePetReleaseConfirm_FocusOnRewardList",
			EInputKeyType.EPagePetReleaseConfirmFocusOnRewardList
		},
		{
			"GamepadUI_West",
			EInputKeyType.EGamepadUI_Square
		},
		{
			"GamepadUI_West_Long",
			EInputKeyType.EGamepadUI_Square_Long
		},
		{
			"GamepadUI_Square_Down",
			EInputKeyType.EGamepadUI_Square_Down
		},
		{
			"GamepadUI_Square_Up",
			EInputKeyType.EGamepadUI_Square_Up
		},
		{
			"GamepadUI_South",
			EInputKeyType.EGamepadUI_Cross
		},
		{
			"GamepadUI_South_Long",
			EInputKeyType.EGamepadUI_Cross_Long
		},
		{
			"GamepadUI_North",
			EInputKeyType.EGamepadUI_Triangle
		},
		{
			"GamepadUI_North_Long",
			EInputKeyType.EGamepadUI_Triangle_Long
		},
		{
			"GamepadUI_East",
			EInputKeyType.EGamepadUI_Circle
		},
		{
			"GamepadUI_East_Long",
			EInputKeyType.EGamepadUI_Circle_Long
		},
		{
			"GamepadUI_L1",
			EInputKeyType.EGamepadUI_L1
		},
		{
			"GamepadUI_L1_Down",
			EInputKeyType.EGamepadUI_L1_Down
		},
		{
			"GamepadUI_L1_Up",
			EInputKeyType.EGamepadUI_L1_Up
		},
		{
			"GamepadUI_L2",
			EInputKeyType.EGamepadUI_L2
		},
		{
			"GamepadUI_L3",
			EInputKeyType.EGamepadUI_L3
		},
		{
			"GamepadUI_L3_Long",
			EInputKeyType.EGamepadUI_L3_Long
		},
		{
			"GamepadUI_R1",
			EInputKeyType.EGamepadUI_R1
		},
		{
			"GamepadUI_R1_Down",
			EInputKeyType.EGamepadUI_R1_Down
		},
		{
			"GamepadUI_R1_Up",
			EInputKeyType.EGamepadUI_R1_Up
		},
		{
			"GamepadUI_R2",
			EInputKeyType.EGamepadUI_R2
		},
		{
			"GamepadUI_R3",
			EInputKeyType.EGamepadUI_R3
		},
		{
			"GamepadUI_Option",
			EInputKeyType.EGamepadUI_Option
		},
		{
			"GamepadUI_Option_Long",
			EInputKeyType.EGamepadUI_Option_Long
		},
		{
			"GamepadUI_Select",
			EInputKeyType.EGamepadUI_TouchPad
		},
		{
			"GamepadUI_Select_Long",
			EInputKeyType.EGamepadUI_TouchPad_Long
		},
		{
			"GamepadUI_NavigateUp",
			EInputKeyType.EGamepadUI_NavigateUp
		},
		{
			"GamepadUI_NavigateDown",
			EInputKeyType.EGamepadUI_NavigateDown
		},
		{
			"GamepadUI_NavigateLeft",
			EInputKeyType.EGamepadUI_NavigateLeft
		},
		{
			"GamepadUI_NavigateRight",
			EInputKeyType.EGamepadUI_NavigateRight
		},
		{
			"GamepadUI_DpadUp",
			EInputKeyType.EGamepadUI_DpadUp
		},
		{
			"GamepadUI_DpadDown",
			EInputKeyType.EGamepadUI_DpadDown
		},
		{
			"GamepadUI_DpadLeft",
			EInputKeyType.EGamepadUI_DpadLeft
		},
		{
			"GamepadUI_DpadRight",
			EInputKeyType.EGamepadUI_DpadRight
		},
		{
			"GamepadUI_LStickUp",
			EInputKeyType.EGamepadUI_LStickUp
		},
		{
			"GamepadUI_LStickDown",
			EInputKeyType.EGamepadUI_LStickDown
		},
		{
			"GamepadUI_LStickLeft",
			EInputKeyType.EGamepadUI_LStickLeft
		},
		{
			"GamepadUI_LStickRight",
			EInputKeyType.EGamepadUI_LStickRight
		},
		{
			"MainRestartGuide",
			EInputKeyType.EMainRestartGuide
		},
		{
			"PageHomeBagTilde",
			EInputKeyType.EPageHomeBagTilde
		},
		{
			"MainAutoBattle",
			EInputKeyType.EMainAutoBattle
		},
		{
			"MainAutoBattleSetting",
			EInputKeyType.EMainAutoBattleSetting
		},
		{
			"Skillcancel",
			EInputKeyType.ESkillCancel
		},
		{
			"PagePhoto_Capture",
			EInputKeyType.EPagePhotoCapture
		},
		{
			"PagePhoto_SwitchMode",
			EInputKeyType.EPagePhotoSwitchMode
		}
	};

	private static Dictionary<EInputKeyType, string> m_InputKetLimit;

	private static bool m_hasDungeonInputLimit = false;

	private const string GAMEPAD_UI_INPUT_MAP_NAME = "GamepadUI";

	private const string COMMON_PREFIX = "Common_";

	private const string GAMEPAD_UI_PREFIX = "GamepadUI_";

	private static InputActionMap s_gamepadUIMap;

	private static bool s_isGamepadUIForbid;

	private static bool s_virtualMouseEnabledBeforeForbid;

	private static Dictionary<string, List<InputAction>> s_gamepadUIActionsByPrefix;

	private const int VIRTUAL_CURSOR_FINGER_ID = -1;

	private static Gesture s_virtualCursorClickGesture;

	private static bool s_virtualCursorClickListenerRegistered;

	private const string CONTROL_GROUP_GAMEPAD = "Gamepad";

	private const string INPUT_ACTION_NAVIGATE = "Navigate";

	private const string CONTROL_PATH_LSTICK_UP = "<Gamepad>/leftStick/up";

	private const string CONTROL_PATH_LSTICK_DOWN = "<Gamepad>/leftStick/down";

	private const string CONTROL_PATH_LSTICK_LEFT = "<Gamepad>/leftStick/left";

	private const string CONTROL_PATH_LSTICK_RIGHT = "<Gamepad>/leftStick/right";

	internal static readonly object s_oTemporaryGMMouseOwner = new object();

	private static int MaxLines = 50;

	private static StringBuilder inputLog = new StringBuilder();

	private const int callMouseTargetCount = 20;

	private int callMouseCount;

	private const double GamePadTimeReportIntervalMilliseconds = 900000.0;

	private const double InputUsingTimeIntervalMilliseconds = 15000.0;

	private double gamePadTime;

	private double gamePadStart;

	private string gamePadModel = string.Empty;

	private double MouseKeyboardTime;

	private double MouseKeyboardStart;

	private double lastTimeCount;

	private const double KeyboardMouseSwitchSourceValidSeconds = 0.5;

	private string lastKeyboardMouseDeviceName = string.Empty;

	private string lastKeyboardMouseControlName = string.Empty;

	private string lastKeyboardMouseControlPath = string.Empty;

	private string lastKeyboardMouseActionName = string.Empty;

	private double lastKeyboardMouseInputTime;

	private static string mouseFalseDebugStr = "";

	private string clickGameObjectPath = "";

	private float clickCd = 0.05f;

	private float countCd;

	private static readonly object s_oLegacyMouseOwner = new object();

	private readonly MouseControlController m_mouseControl = new MouseControlController();

	private bool m_bApplyingMouseControl;

	private bool m_bHasAppliedMouseControl;

	private bool m_bLastShowMouse;

	private bool m_bMouseHasFocus = true;

	private static List<BufferKeyInput> InputKeyCache = new List<BufferKeyInput>();

	private static List<BufferAxisInput> InputAxisCache = new List<BufferAxisInput>();

	private static List<BufferSingleAxisInput> InputSingleAxisCache = new List<BufferSingleAxisInput>();

	private static BufferLongPressedInput InputLongPressedCache;

	private static List<UnityEvent2> InputButtonCache = new List<UnityEvent2>();

	private static List<BufferUIInput> InputUICache = new List<BufferUIInput>();

	private Dictionary<int, KeyCallback> m_keyCallback = new Dictionary<int, KeyCallback>();

	private Dictionary<int, BufferLongPressedInput> m_longKeyCallback = new Dictionary<int, BufferLongPressedInput>();

	private Dictionary<int, bool> m_keyValueCache = new Dictionary<int, bool>();

	private Dictionary<int, AxisCallback> m_axisCallback = new Dictionary<int, AxisCallback>();

	private Dictionary<int, FloatCallback> m_singleAxisCallback = new Dictionary<int, FloatCallback>();

	private static List<BufferKeyInput> _tempInputKeyCache = new List<BufferKeyInput>();

	private const float blockFrameTime = 0.5f;

	private const float PlayerMoveAxisNeutralSqrMagnitude = 0.0001f;

	private const float PlayerMoveFocusGuardMinDuration = 1f;

	private static readonly string[] PlayerMoveActionNames = new string[2] { "MainMovement", "SkyBattleMovement" };

	private static bool s_playerMoveFocusGuardActive;

	private static int s_playerMoveFocusGuardEpoch;

	private static int s_playerMoveFocusGuardRefocusedFrame = -1;

	private static int s_playerMoveFocusGuardMapChangedFrame = -1;

	private static int s_playerMoveFocusGuardSuppressedCount;

	private static int s_playerMoveFocusGuardPhysicalPassCount;

	private static int s_playerMoveFocusGuardLastLogFrame = -1;

	private static Vector2 s_playerMoveFocusGuardLastSuppressedAxis;

	private static float s_playerMoveFocusGuardReleaseNotBeforeTime = float.PositiveInfinity;

	private static Dictionary<EInputKeyType, float> oneFrameBlock = new Dictionary<EInputKeyType, float>
	{
		{
			EInputKeyType.EMainMountRoulette,
			0f
		},
		{
			EInputKeyType.EMainCallMount,
			0f
		}
	};

	private readonly HashSet<EInputKeyType> m_mapSwitchSuppressReleaseKeys = new HashSet<EInputKeyType>();

	private bool m_suppressingMapSwitchRelease;

	public static bool playbacking;

	public Action<EInputKeyType, bool> InputKeyRecordActions;

	public Action<EInputAxisType, Vector2> InputAxisRecordActions;

	public Action<EInputSingleAxisType, float> InputSingleAxisRecordActions;

	public Action<Vector3> InputCameraPOVActions;

	public static PlayerInput PlayerInput
	{
		get
		{
			if (!SingletonMono<InputManager>.p_instance)
			{
				return null;
			}
			return SingletonMono<InputManager>.p_instance.m_playerInput;
		}
	}

	public static EInputMapType currentInputMapType
	{
		get
		{
			if (string.IsNullOrEmpty(SingletonMono<InputManager>.p_instance.m_currentActionMapName))
			{
				return EInputMapType.MainInputMap;
			}
			if (SingletonMono<InputManager>.p_instance != null)
			{
				foreach (KeyValuePair<int, string> item in SingletonMono<InputManager>.p_instance.m_inputMapName)
				{
					if (item.Value == SingletonMono<InputManager>.p_instance.m_currentActionMapName)
					{
						return (EInputMapType)item.Key;
					}
				}
			}
			return EInputMapType.MainInputMap;
		}
	}

	public bool UIMapEnabled
	{
		get
		{
			return m_uiMapEnabled;
		}
		set
		{
			if (m_uiMapEnabled != value)
			{
				m_uiMapEnabled = value;
				HandleUIActionEnabledChanging();
			}
		}
	}

	public static bool IsGamepadActive
	{
		get
		{
			if (!IsEnableGamePad)
			{
				return false;
			}
			if (!(GetCurrentDevice(includeVirtualMouse: false) is Gamepad { allControls: var allControls } gamepad))
			{
				return false;
			}
			foreach (InputControl item in allControls)
			{
				if (item is ButtonControl { isPressed: not false })
				{
					return true;
				}
			}
			if (gamepad.leftStick.ReadValue().magnitude > 0.1f)
			{
				return true;
			}
			if (gamepad.rightStick.ReadValue().magnitude > 0.1f)
			{
				return true;
			}
			if (gamepad.leftTrigger.ReadValue() > 0.1f)
			{
				return true;
			}
			if (gamepad.rightTrigger.ReadValue() > 0.1f)
			{
				return true;
			}
			return false;
		}
	}

	public bool forceDisable { get; private set; }

	private IInputMode InputMode
	{
		get
		{
			if (m_inputMode == null)
			{
				if (AppConfigManager.IsPcPlatform)
				{
					InitializePCMode();
				}
				else
				{
					InitializeMobileMode();
				}
			}
			return m_inputMode;
		}
	}

	public static bool IsEnableVirtualMouse
	{
		get
		{
			if (!SingletonMono<InputManager>.p_instance)
			{
				return false;
			}
			return SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse;
		}
	}

	public static bool IsEnableGamePad
	{
		get
		{
			if (!SingletonMono<InputManager>.p_instance)
			{
				return false;
			}
			return SingletonMono<InputManager>.p_instance.m_isEnableGamePad;
		}
	}

	public static bool WasEnableGamePad
	{
		get
		{
			if (!SingletonMono<InputManager>.p_instance)
			{
				return false;
			}
			return SingletonMono<InputManager>.p_instance.m_wasEnableGamePad;
		}
	}

	public static string CurrentControlScheme
	{
		get
		{
			if (!(SingletonMono<InputManager>.p_instance.m_playerInput.currentControlScheme == "Gamepad") || IsEnableGamePad)
			{
				return SingletonMono<InputManager>.p_instance.m_playerInput.currentControlScheme;
			}
			return "Keyboard&Mouse";
		}
	}

	public VirtualMouseInput VirtualMouseInput => m_virtualMouseInput;

	public static GamepadAssetsConfig GamepadAssetsConfigInstance => GamepadAssetsConfig.Instance;

	public static int ShortcutKeyDescVersion { get; private set; }

	public static bool IsGamepadUIForbid => s_isGamepadUIForbid;

	private static bool IsPlayerMoveFocusGuardSupported => !Application.isMobilePlatform;

	public static bool IsPlayerMoveFocusGuardActive => s_playerMoveFocusGuardActive;

	public event Action<InputControl> OnGamepadAnyKeyPressed;

	public static event Action<Vector2, Vector2> OnVirtualMouseDragStart;

	public static event Action<Vector2, Vector2> OnVirtualMouseDrag;

	public static event Action<Vector2, Vector2> OnVirtualMouseDragEnd;

	public static event Action<Vector2> OnVirtualMouseClick;

	public static event ScreenTouch.TouchHandler On_VirtualCursorClick;

	public void HandleControlSchemeChanging()
	{
		if ((bool)m_playerInput)
		{
			bool isEnableGamePad = m_isEnableGamePad;
			InputLog("<color=green>[InputManager.HandleControlSchemeChanging] {0} </color>", m_playerInput.currentControlScheme, InputLogType.Info);
			m_isEnableGamePad = m_playerInput.currentControlScheme == "Gamepad" && m_playerInput.GetDevice<Gamepad>() != null;
			m_wasEnableGamePad = isEnableGamePad;
			if (EventSystem.current != null)
			{
				EventSystem.current.sendNavigationEvents = m_isEnableGamePad;
			}
			MarkShortcutKeyDescCacheDirty();
			if (isEnableGamePad && !m_isEnableGamePad)
			{
				LogKeyboardMouseSwitchSource();
				UpdateGamePadUsingSwitch(3, GetKeyboardMouseSwitchKey());
				ClearKeyboardMouseSwitchSource();
			}
			bool virtualCursor = m_isEnableGamePad && m_virtualMouseInput != null && m_isEnableVirtualMouse;
			CameraManager.SetCursor(CameraManager.showCursor);
			CameraManager.SetVirtualCursor(virtualCursor);
			RuntimeConfigurationManager.SyncInputModeFromDevice(m_isEnableGamePad);
			if (!RuntimeConfigurationManager.IsCloudGame)
			{
				AppConfigManager.SetInputPlatformOverride(m_isEnableGamePad ? EAppPlatform.PS5 : AppConfigManager.UIPlatform);
			}
			ExternalManager.DispatchEvent(EExternalEventType.ControlSchemeChange);
		}
	}

	private void OnAnyButtonPress(InputControl control)
	{
		if (control?.device is Gamepad)
		{
			RecordGamePadInputActivity();
			OnGamepadAnyKeyPressed?.Invoke(control);
		}
		else
		{
			CacheKeyboardMouseInputSource(control, null, recordInputActivity: true);
		}
	}

	private void OnInputActionChange(object actionObject, InputActionChange change)
	{
		InvalidateShortcutKeyDescriptions(actionObject, change);
		switch (change)
		{
		case InputActionChange.BoundControlsChanged:
			if (m_playerInput != null && actionObject == m_playerInput.actions)
			{
				MarkShortcutSignCacheDirty();
				RefreshAction2Key();
			}
			break;
		case InputActionChange.ActionPerformed:
			if (!(actionObject is InputAction { activeControl: var activeControl } inputAction))
			{
				break;
			}
			if (activeControl?.device is Gamepad)
			{
				if (!(activeControl is ButtonControl))
				{
					RecordGamePadInputActivity();
				}
			}
			else
			{
				CacheKeyboardMouseInputSource(activeControl, inputAction.name, !(activeControl is ButtonControl));
			}
			break;
		}
	}

	private void CacheKeyboardMouseInputSource(InputControl control, string actionName, bool recordInputActivity)
	{
		if (control != null && (control.device is Keyboard || control.device is Mouse) && !(control.device.layout == "VirtualMouse"))
		{
			lastKeyboardMouseDeviceName = control.device.displayName;
			lastKeyboardMouseControlName = control.displayName;
			if (!string.IsNullOrEmpty(actionName) || lastKeyboardMouseControlPath != control.path)
			{
				lastKeyboardMouseActionName = actionName ?? string.Empty;
			}
			lastKeyboardMouseControlPath = control.path;
			lastKeyboardMouseInputTime = Time.realtimeSinceStartupAsDouble;
			if (recordInputActivity)
			{
				RecordMouseKeyboardInputActivity();
			}
		}
	}

	private void RecordGamePadInputActivity()
	{
		MouseKeyboardStart = 0.0;
		RecordInputUsingTime(ref gamePadStart, ref gamePadTime);
	}

	private void RecordMouseKeyboardInputActivity()
	{
		gamePadStart = 0.0;
		RecordInputUsingTime(ref MouseKeyboardStart, ref MouseKeyboardTime);
	}

	private static void RecordInputUsingTime(ref double inputStart, ref double inputTime)
	{
		double nowMillisecond = TimeUtility.NowMillisecond;
		if (inputStart == 0.0)
		{
			inputStart = nowMillisecond;
			return;
		}
		double num = nowMillisecond - inputStart;
		if (num >= 0.0 && num <= 15000.0)
		{
			inputTime += num / 1000.0;
			inputStart = nowMillisecond;
		}
		else
		{
			inputStart = 0.0;
		}
	}

	private string GetKeyboardMouseSwitchKey()
	{
		double num = Time.realtimeSinceStartupAsDouble - lastKeyboardMouseInputTime;
		if (lastKeyboardMouseInputTime <= 0.0 || num < 0.0 || num > 0.5)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(lastKeyboardMouseControlPath))
		{
			return lastKeyboardMouseControlName;
		}
		return lastKeyboardMouseControlPath;
	}

	private void LogKeyboardMouseSwitchSource()
	{
		double num = Time.realtimeSinceStartupAsDouble - lastKeyboardMouseInputTime;
		if (lastKeyboardMouseInputTime <= 0.0 || num < 0.0 || num > 0.5)
		{
			InputLog("[InputManager] 手柄切换到键鼠，未获取到有效的触发输入", InputLogType.Info);
		}
		else
		{
			InputLog("[InputManager] 手柄切换到键鼠 device={0}, control={1}, path={2}, action={3}", lastKeyboardMouseDeviceName, lastKeyboardMouseControlName, lastKeyboardMouseControlPath, lastKeyboardMouseActionName, InputLogType.Info);
		}
	}

	private void ClearKeyboardMouseSwitchSource()
	{
		lastKeyboardMouseDeviceName = string.Empty;
		lastKeyboardMouseControlName = string.Empty;
		lastKeyboardMouseControlPath = string.Empty;
		lastKeyboardMouseActionName = string.Empty;
		lastKeyboardMouseInputTime = 0.0;
	}

	private void OnInputDeviceChange(InputDevice device, InputDeviceChange change)
	{
		if ((uint)change <= 7u)
		{
			MarkShortcutKeyDescCacheDirty();
		}
		if (!(device is Gamepad gamepad))
		{
			return;
		}
		switch (change)
		{
		case InputDeviceChange.Added:
		case InputDeviceChange.Reconnected:
			if (m_connectedGamepadDeviceIds.Add(gamepad.deviceId))
			{
				RecordGamepadModel(gamepad);
				LogConnectedGamepadInfo(gamepad);
				UpdateGamePadUsingSwitch(1);
			}
			SyncGamePadStateAfterDeviceChange(gamepad);
			break;
		case InputDeviceChange.Removed:
		case InputDeviceChange.Disconnected:
			if (m_connectedGamepadDeviceIds.Remove(gamepad.deviceId))
			{
				InputLog("[GamepadDevice] 拔出手柄 deviceId={0}, displayName={1}", gamepad.deviceId, gamepad.displayName, InputLogType.Info);
				UpdateGamePadUsingSwitch(2);
			}
			break;
		}
	}

	private void SyncGamePadStateAfterDeviceChange(Gamepad gamepad)
	{
		if ((bool)m_playerInput)
		{
			if (m_playerInput.currentControlScheme == "Gamepad" && m_playerInput.GetDevice<Gamepad>() == null)
			{
				InputUser.PerformPairingWithDevice(gamepad, m_playerInput.user);
			}
			HandleControlSchemeChanging();
		}
	}

	private void RecordGamepadModel(Gamepad gamepad)
	{
		if (gamepad != null)
		{
			ref string reference = ref gamePadModel;
			string text;
			if (string.IsNullOrEmpty(gamepad.description.product))
			{
				text = ((!string.IsNullOrEmpty(gamepad.displayName)) ? gamepad.displayName : gamepad.layout);
			}
			else
			{
				text = gamepad.description.product;
			}
			reference = text;
		}
	}

	private static void LogConnectedGamepadInfo(Gamepad gamepad)
	{
		InputDeviceDescription description = gamepad.description;
		InputLog("[GamepadDevice] 插入手柄 deviceId={0}, displayName={1}, layout={2}, interface={3}, manufacturer={4}, product={5}, serial={6}", gamepad.deviceId, gamepad.displayName, gamepad.layout, description.interfaceName, description.manufacturer, description.product, description.serial, InputLogType.Info);
	}

	private void OnServerTimeSync(EWorldEvent et, VarList data)
	{
		double nowMillisecond = TimeUtility.NowMillisecond;
		if (lastTimeCount <= 0.0 || nowMillisecond < lastTimeCount)
		{
			lastTimeCount = nowMillisecond;
		}
		else if (!(nowMillisecond - lastTimeCount < 900000.0))
		{
			lastTimeCount = nowMillisecond;
			UpdateGamePadUsingTime();
		}
	}

	public static void InitializePCMode()
	{
		SingletonMono<InputManager>.p_instance.m_inputMode = new InputModePC();
		SingletonMono<InputManager>.p_instance.m_inputMode.Initialize();
		SingletonMono<InputManager>.p_instance.ApplyMouseControl(bForceApply: true);
	}

	public static void InitializeMobileMode()
	{
		SingletonMono<InputManager>.p_instance.m_inputMode = new InputModeMobile();
		SingletonMono<InputManager>.p_instance.m_inputMode.Initialize();
		SingletonMono<InputManager>.p_instance.ApplyMouseControl(bForceApply: true);
	}

	public static void InitializeCache()
	{
		if (PlayerInput == null)
		{
			InputLog("PlayerInput component not found!", InputLogType.Error);
			return;
		}
		if (PlayerInput.actions == null)
		{
			InputLog("InputActionAsset not assigned to PlayerInput!", InputLogType.Error);
			return;
		}
		actionToMapDict.Clear();
		actionToMapFullDict.Clear();
		actionInfoDict.Clear();
		foreach (InputActionMap actionMap in PlayerInput.actions.actionMaps)
		{
			string text = actionMap.name;
			foreach (InputAction action in actionMap.actions)
			{
				string text2 = action.name;
				if (!actionToMapDict.ContainsKey(text2))
				{
					actionToMapDict.set_Item(text2, text);
				}
				else
				{
					InputLog("Action '{0}' exists in multiple maps. First found in: actionToMapDict[{1}], also found in: {2}", text2, text2, text, InputLogType.Info);
				}
				if (!actionToMapFullDict.ContainsKey(text2))
				{
					actionToMapFullDict.set_Item(text2, actionMap);
				}
				if (!actionInfoDict.ContainsKey(text2))
				{
					actionInfoDict.set_Item(text2, (text, action, actionMap));
				}
			}
		}
		InputLog("ActionMapCache initialized. Found {0} unique actions.", actionToMapDict.Count.ToString(), InputLogType.Info);
	}

	public static bool GetUIActionEnabled()
	{
		if ((bool)SingletonMono<InputManager>.p_instance)
		{
			return SingletonMono<InputManager>.p_instance.UIMapEnabled;
		}
		return false;
	}

	public static bool IsUIInputAllowed()
	{
		if (!SingletonMono<InputManager>.p_instance || !SingletonMono<InputManager>.p_instance.m_playerInput)
		{
			return false;
		}
		if (SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled)
		{
			return SingletonMono<InputManager>.p_instance.m_playerInput.actions.FindAction("UI/Click").enabled;
		}
		if (SingletonMono<InputManager>.p_instance.m_uiMapEnabled)
		{
			return SingletonMono<InputManager>.p_instance.m_playerInput.inputIsActive;
		}
		return false;
	}

	public static void SetUIActionEnabled(bool v)
	{
		if ((bool)SingletonMono<InputManager>.p_instance)
		{
			if (SingletonMono<InputManager>.p_instance.m_playerInput == null)
			{
				InputLog("[InputManager]: 找不到PlayerInput组件", InputLogType.Error);
			}
			else
			{
				SingletonMono<InputManager>.p_instance.UIMapEnabled = v;
			}
		}
	}

	private void HandleUIActionEnabledChanging()
	{
		if (!m_highLevelControlEnabled && (bool)m_playerInput)
		{
			string text = m_inputMapName.get_Item(1);
			InputActionMap inputActionMap = m_playerInput.actions.FindActionMap(text);
			if (m_uiMapEnabled && m_playerInput.inputIsActive)
			{
				ResetBlockFrame();
				inputActionMap.Enable();
				SetGamepadUIInputMap(text, isEnable: true);
			}
			else
			{
				inputActionMap.Disable();
				SetGamepadUIInputMap(text, isEnable: false);
			}
		}
	}

	public static void SetForceDisable(bool disable)
	{
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-13] SetForceDisable old={0} new={1}\nstack={2}", SingletonMono<InputManager>.p_instance.forceDisable, disable, new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
		}
		SingletonMono<InputManager>.p_instance.forceDisable = disable;
	}

	public static InputManager GetSelfInstance()
	{
		return SingletonMono<InputManager>.p_instance;
	}

	public override void EnterGame()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
	}

	public override void ExitGame()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		if (InputDebugEnabled && m_ForbidInputReasons.Count > 0)
		{
			InputLog("[InputDebug-15] ExitGame时存在残留forbid! count={0} reasons=[{1}] forceDisable={2} FORBID_MACRO={3}", m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), forceDisable, Macro.FORBID_PLAYER_INPUT, InputLogType.Warning);
		}
		InputKeyCache.Clear();
		InputLongPressedCache = null;
		m_currentActionMapName = string.Empty;
		m_ForbidInputReasons.Clear();
		m_keyValueCache.Clear();
		ClearFrameKeyDispatch();
		ClearGamepadUICache();
	}

	public static void ForbidPreInput(bool forbid)
	{
		SingletonMono<InputManager>.p_instance.m_canPreInput = forbid;
	}

	public static bool CanPreInput()
	{
		return SingletonMono<InputManager>.p_instance.m_canPreInput;
	}

	public static void ForbidInput(bool fobid, EForbidInputReason reason = EForbidInputReason.Common, EInputMapType forbidMap = EInputMapType.BlanketInputMap)
	{
		if (SingletonMono<InputManager>.p_instance == null)
		{
			return;
		}
		InputLog("切换输入状态： ForbidInput {0} {1} {2} {3} {4}", fobid, reason.ToString(), SingletonMono<InputManager>.p_instance.m_CurrentInputMapType, forbidMap, m_ForbidInputReasons.Count, InputLogType.Info);
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-1] ForbidInput forbid={0} reason={1} reasonCount={2} reasons=[{3}] currentMap={4} cacheMap={5}\nstack={6}", fobid, reason, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), SingletonMono<InputManager>.p_instance.m_CurrentInputMapType, SingletonMono<InputManager>.p_instance.m_CacheInputMapType, new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
		}
		if (fobid)
		{
			if (m_ForbidInputReasons.Count == 0)
			{
				SingletonMono<InputManager>.p_instance.m_CacheInputMapType = SingletonMono<InputManager>.p_instance.m_CurrentInputMapType;
				SetInputmap(forbidMap, SingletonMono<InputManager>.p_instance.UIMapEnabled);
				ForbidPlayerActions(forbid: true);
			}
			m_ForbidInputReasons.Add(reason);
			EntityHandle mainPlayer = EntityManager.MainPlayer;
			if (mainPlayer != null && mainPlayer.IsValid())
			{
				mainPlayer.entity.Transmit(ETransmitType.ResetMountAutoMove, null);
			}
		}
		else
		{
			bool flag = m_ForbidInputReasons.Count > 0;
			m_ForbidInputReasons.Remove(reason);
			if (InputDebugEnabled && m_ForbidInputReasons.Count > 0)
			{
				InputLog("[InputDebug-2] ForbidInput解除reason={0} 但仍有残留 count={1} reasons=[{2}]", reason, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			if (flag && m_ForbidInputReasons.Count == 0)
			{
				SetInputmap(SingletonMono<InputManager>.p_instance.m_CacheInputMapType, SingletonMono<InputManager>.p_instance.UIMapEnabled);
				ForbidPlayerActions(forbid: false);
			}
		}
		EventAdapter<EWorldEvent>.DispatchStatic(EWorldEvent.OnInputForbidChange);
	}

	public static void ForceCleanForbidInput(EForbidInputReason reason = EForbidInputReason.Common)
	{
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-14] ForceCleanForbidInput reason={0} beforeCount={1} reasons=[{2}]\nstack={3}", reason, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
		}
		bool flag = m_ForbidInputReasons.Count > 0;
		while (m_ForbidInputReasons.Contains(reason))
		{
			m_ForbidInputReasons.Remove(reason);
		}
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-14] ForceCleanForbidInput afterCount={0} reasons=[{1}] willRestore={2}", m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), flag && m_ForbidInputReasons.Count == 0, InputLogType.Warning);
		}
		if (flag && m_ForbidInputReasons.Count == 0)
		{
			SetInputmap(SingletonMono<InputManager>.p_instance.m_CacheInputMapType, SingletonMono<InputManager>.p_instance.UIMapEnabled);
		}
		EventAdapter<EWorldEvent>.DispatchStatic(EWorldEvent.OnInputForbidChange);
	}

	public static bool GetForbidInput(EForbidInputReason reason = EForbidInputReason.Common)
	{
		return m_ForbidInputReasons.Contains(reason);
	}

	public static void ForbidPlayerActions(bool forbid)
	{
		Macro.FORBID_PLAYER_INPUT = forbid;
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		bool flag = mainPlayer?.IsValid() ?? false;
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-9] ForbidPlayerActions forbid={0} playerValid={1} FORBID_PLAYER_INPUT={2}\nstack={3}", forbid, flag, Macro.FORBID_PLAYER_INPUT, new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
		}
		if (flag)
		{
			if (SingletonMono<InputManager>.p_instance.m_axisCallback.TryGetValue(1, out var value))
			{
				value?.Invoke(Vector2.zero);
			}
			PlayerData data = mainPlayer.GetData<PlayerData>();
			data.controlProperty.SetCanSkill(!forbid);
			data.controlProperty.SetCanAttack(!forbid);
			data.controlProperty.SetCanMove(!forbid);
			data.controlProperty.SetCanRotate(!forbid);
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, !forbid);
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-9] controlProperty已设置 canSkill={0} canMove={1} atkFrozen={2}", data.controlProperty.canSkill, data.controlProperty.canMove, data.controlProperty.GetFreezeSkillSlotCounter(1), InputLogType.Warning);
			}
			if (forbid)
			{
				mainPlayer.GetEntity<Entity>().Transmit(ETransmitType.ResetPreInputCache, null);
			}
		}
		else if (InputDebugEnabled)
		{
			InputLog("[InputDebug-9] !!!mainPlayer无效 controlProperty未恢复!!! forbid={0}", forbid, InputLogType.Warning);
		}
	}

	public static string GetCurrentInputMapName()
	{
		if (null == SingletonMono<InputManager>.p_instance)
		{
			return string.Empty;
		}
		return SingletonMono<InputManager>.p_instance.m_currentActionMapName;
	}

	public static bool IsInputSystemForbid()
	{
		if (!(SingletonMono<InputManager>.p_instance.m_playerInput == null))
		{
			return !SingletonMono<InputManager>.p_instance.m_playerInput.inputIsActive;
		}
		return true;
	}

	public static bool IsForbid()
	{
		if (m_ForbidInputReasons != null)
		{
			return m_ForbidInputReasons.Count > 0;
		}
		return false;
	}

	public static HashSet<EForbidInputReason> GetForbidReason()
	{
		return m_ForbidInputReasons;
	}

	public static EInputMapType GetCurrentInputMapType()
	{
		return SingletonMono<InputManager>.p_instance.m_CurrentInputMapType;
	}

	public static EInputMapType GetCacheInputMapType()
	{
		return SingletonMono<InputManager>.p_instance.m_CacheInputMapType;
	}

	public static bool IsForceDisable()
	{
		return SingletonMono<InputManager>.p_instance.forceDisable;
	}

	public static void SetInputmap(EInputMapType inputMapType, bool enableUI = false)
	{
		if (SingletonMono<InputManager>.p_instance.forceDisable)
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-5] SetInputmap被forceDisable拦截 requestedMap={0} enableUI={1}\nstack={2}", inputMapType, enableUI, new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
			}
			return;
		}
		if (inputMapType == EInputMapType.DefaultUIInputMap)
		{
			enableUI = true;
			inputMapType = EInputMapType.BlanketInputMap;
		}
		InputLog("切换输入状态： {0} (UI:{1})", inputMapType.ToString(), enableUI, InputLogType.Info);
		if (SingletonMono<InputManager>.p_instance.m_playerInput == null)
		{
			InputLog("[InputManager]: 找不到PlayerInput组件", InputLogType.Error);
			return;
		}
		SingletonMono<InputManager>.p_instance.UIMapEnabled = enableUI;
		int key = (int)inputMapType;
		if (!SingletonMono<InputManager>.p_instance.m_inputMapName.TryGetValue(key, out var _))
		{
			InputLog("[InputManager]: 无效的inputMap切换类型{0}", inputMapType, InputLogType.Error);
			return;
		}
		if (m_ForbidInputReasons.Count > 0)
		{
			InputLog("切换输入状态： m_CacheInputMapType {0}", inputMapType.ToString(), InputLogType.Info);
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-10] cacheMap被覆盖! old={0} new={1} forbidReasons=[{2}]\nstack={3}", SingletonMono<InputManager>.p_instance.m_CacheInputMapType, inputMapType, string.Join(",", m_ForbidInputReasons), new StackTrace(1, fNeedFileInfo: false), InputLogType.Error);
			}
			SingletonMono<InputManager>.p_instance.m_CacheInputMapType = inputMapType;
			return;
		}
		SingletonMono<InputManager>.p_instance.m_CurrentInputMapType = inputMapType;
		string text = SingletonMono<InputManager>.p_instance.m_inputMapName.get_Item(key);
		if (SingletonMono<InputManager>.p_instance.m_currentActionMapName == text)
		{
			return;
		}
		string currentActionMapName = SingletonMono<InputManager>.p_instance.m_currentActionMapName;
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-12] MapSwitch [{0}] → [{1}] highLevel={2}", SingletonMono<InputManager>.p_instance.m_currentActionMapName, text, SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled, InputLogType.Warning);
		}
		SingletonMono<InputManager>.p_instance.m_CDTime = Time.time;
		if (!SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled)
		{
			InputActionMap inputActionMap = SingletonMono<InputManager>.p_instance.m_playerInput.actions.FindActionMap(text);
			if (!string.IsNullOrEmpty(SingletonMono<InputManager>.p_instance.m_currentActionMapName))
			{
				InputActionMap inputActionMap2 = SingletonMono<InputManager>.p_instance.m_playerInput.actions.FindActionMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName);
				SingletonMono<InputManager>.p_instance.BeginSuppressMapSwitchRelease(inputActionMap2, inputActionMap);
				try
				{
					inputActionMap2?.Disable();
				}
				finally
				{
					SingletonMono<InputManager>.p_instance.EndSuppressMapSwitchRelease();
				}
				SetGamepadUIInputMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName, isEnable: false);
			}
			ResetBlockFrame();
			inputActionMap?.Enable();
			SetGamepadUIInputMap(text, isEnable: true);
		}
		SingletonMono<InputManager>.p_instance.m_currentActionMapName = text;
		NotifyPlayerMoveInputMapChanged(currentActionMapName, text);
		EventAdapter<EWorldEvent>.DispatchStatic(EWorldEvent.OnInputMapChange);
	}

	public static bool CheckCurrentInputMapHasAction(string actionName)
	{
		if (!SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled)
		{
			InputActionMap inputActionMap = SingletonMono<InputManager>.p_instance.m_playerInput.actions.FindActionMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName);
			if (inputActionMap != null)
			{
				for (int i = 0; i < inputActionMap.actions.Count; i++)
				{
					if (inputActionMap.actions.get_Item(i).name.Equals(actionName))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static void EnableHighLevelControl(LuaTable enabledActions, string enabledActionMap)
	{
		s_tempList.Clear();
		enabledActions.ForEach((int k, string v) =>
		{
			s_tempList.Add(v);
		});
		EnableHighLevelControl(s_tempList, enabledActionMap);
		s_tempList.Clear();
	}

	public static void EnableHighLevelControlWithLimit(LuaTable enabledActions, string enabledActionMap, int inputLimit)
	{
		EnableHighLevelControl(enabledActions, enabledActionMap);
		if ((bool)SingletonMono<InputManager>.p_instance)
		{
			SingletonMono<InputManager>.p_instance.m_highLevelInputLimit = inputLimit;
			SingletonMono<InputManager>.p_instance.m_highLevelInputCount = 0;
			if (inputLimit == 0)
			{
				EnableHighLevelControl((IEnumerable<string>)null, (string)null);
			}
		}
	}

	public static void EnableHighLevelControl(IEnumerable<string> enabledActions, string enabledActionMap)
	{
		if (!SingletonMono<InputManager>.p_instance)
		{
			return;
		}
		PlayerInput playerInput = SingletonMono<InputManager>.p_instance.m_playerInput;
		if (!playerInput)
		{
			return;
		}
		string arg = ((enabledActions != null) ? string.Join(",", enabledActions) : string.Empty);
		InputLog("高权输入管控-开 actions:{0} actionMap:{1}", arg, enabledActionMap, InputLogType.Info);
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-6] HighLevelControl ON actions=[{0}] actionMap={1}\nstack={2}", arg, enabledActionMap, new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
		}
		playerInput.actions.Disable();
		SingletonMono<InputManager>.p_instance.m_highLevelActionList.Clear();
		SingletonMono<InputManager>.p_instance.m_highLevelInputLimit = -1;
		SingletonMono<InputManager>.p_instance.m_highLevelInputCount = 0;
		if (enabledActions != null)
		{
			foreach (string enabledAction in enabledActions)
			{
				InputAction inputAction = playerInput.actions.FindAction(enabledAction);
				if (inputAction != null)
				{
					SingletonMono<InputManager>.p_instance.m_highLevelActionList.Add(inputAction);
					inputAction.Enable();
				}
			}
		}
		if (!string.IsNullOrEmpty(enabledActionMap))
		{
			InputActionMap inputActionMap = playerInput.actions.FindActionMap(enabledActionMap);
			if (inputActionMap != null)
			{
				SingletonMono<InputManager>.p_instance.m_highLevelActionMap = inputActionMap;
				ResetBlockFrame();
				inputActionMap.Enable();
			}
		}
		SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled = true;
	}

	public static void DisableHighLevelControl()
	{
		if (!SingletonMono<InputManager>.p_instance || !SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled)
		{
			return;
		}
		PlayerInput playerInput = SingletonMono<InputManager>.p_instance.m_playerInput;
		if ((bool)playerInput)
		{
			InputLog("高权输入管控-关闭", InputLogType.Info);
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-7] HighLevelControl OFF currentMap={0}\nstack={1}", SingletonMono<InputManager>.p_instance.m_currentActionMapName, new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
			}
			SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled = false;
			SingletonMono<InputManager>.p_instance.m_highLevelInputLimit = -1;
			SingletonMono<InputManager>.p_instance.m_highLevelInputCount = 0;
			playerInput.actions.Disable();
			SingletonMono<InputManager>.p_instance.HandleUIActionEnabledChanging();
			OnUITriggerAxis(EInputAxisType.EMainMoveMent, Vector2.zero);
			if (!string.IsNullOrEmpty(SingletonMono<InputManager>.p_instance.m_currentActionMapName))
			{
				InputActionMap inputActionMap = SingletonMono<InputManager>.p_instance.m_playerInput.actions.FindActionMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName);
				ResetBlockFrame();
				inputActionMap?.Enable();
				SetGamepadUIInputMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName, isEnable: true);
			}
		}
	}

	public static bool TrySetPlayerInput(bool isActive)
	{
		bool flag = SingletonMono<InputManager>.p_instance.m_playerInput.inputIsActive != isActive;
		if (flag)
		{
			if (isActive)
			{
				ActivatePlayerInput();
				return flag;
			}
			DeactivatePlayerInput();
		}
		return flag;
	}

	public static void ActivatePlayerInput()
	{
		if (!SingletonMono<InputManager>.p_instance)
		{
			return;
		}
		PlayerInput playerInput = SingletonMono<InputManager>.p_instance.m_playerInput;
		if ((bool)playerInput && !playerInput.inputIsActive)
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-11] ActivatePlayerInput (was inactive)\nstack={0}", new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
			}
			playerInput.ActivateInput();
			SingletonMono<InputManager>.p_instance.HandleUIActionEnabledChanging();
		}
	}

	public static bool BlockKeyEventByInputField(EInputKeyType type)
	{
		GameObject currentSelectedGameObject = GamepadUtility.GetCurrentSelectedGameObject();
		if (currentSelectedGameObject == null)
		{
			return false;
		}
		if (!currentSelectedGameObject.TryGetComponent<InputField>(out var _) && !currentSelectedGameObject.TryGetComponent<TMP_InputField>(out var _))
		{
			return false;
		}
		if (m_InputFieldPassKeys.Contains(type) || (IsEnableGamePad && m_InputFieldGamepadPassKeys.Contains(type)))
		{
			return false;
		}
		return true;
	}

	public static bool BlockKeyEventByGamepadFocus(EInputKeyType type)
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_isEnableGamePad && SingletonMono<InputManager>.p_instance.IsGamepadFocus)
		{
			return !s_gamepadFocusPassKeyTypes.Contains(type);
		}
		return false;
	}

	public static bool BlockAxisEventByGamepadFocus(EInputAxisType type)
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_isEnableGamePad && SingletonMono<InputManager>.p_instance.IsGamepadFocus)
		{
			return !s_gamepadFocusPassAxisTypes.Contains(type);
		}
		return false;
	}

	public static void DeactivatePlayerInput()
	{
		EntityHandle battleFieldEntity = BattleManager.battleFieldEntity;
		if (battleFieldEntity != null && battleFieldEntity.GetEntity<BattleFieldEntity>().data.battleFieldState == EBattleFieldState.EnterState && EntityManager.ControllingHeroEntity.entity is HeroEntity heroEntity)
		{
			int curSkillId = heroEntity.data.skillSyncInfo.curSkillId;
			if (curSkillId > 0)
			{
				SkillProperty.Skill skill = heroEntity.data.skillProperty.GetSkill(curSkillId);
				if (skill != null && skill.config.GetSkillTag().Contains(2))
				{
					return;
				}
			}
		}
		if (!SingletonMono<InputManager>.p_instance)
		{
			return;
		}
		PlayerInput playerInput = SingletonMono<InputManager>.p_instance.m_playerInput;
		if (!playerInput || !playerInput.inputIsActive)
		{
			return;
		}
		if (InputDebugEnabled)
		{
			InputLog("[InputDebug-11] DeactivatePlayerInput (was active) currentMap={0}\nstack={1}", SingletonMono<InputManager>.p_instance.m_currentActionMapName, new StackTrace(1, fNeedFileInfo: false), InputLogType.Warning);
		}
		playerInput.actions.Disable();
		playerInput.DeactivateInput();
		if (SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled)
		{
			foreach (InputAction highLevelAction in SingletonMono<InputManager>.p_instance.m_highLevelActionList)
			{
				highLevelAction?.Enable();
			}
			ResetBlockFrame();
			SingletonMono<InputManager>.p_instance.m_highLevelActionMap?.Enable();
			return;
		}
		SingletonMono<InputManager>.p_instance.HandleUIActionEnabledChanging();
		if (!string.IsNullOrEmpty(SingletonMono<InputManager>.p_instance.m_currentActionMapName))
		{
			InputActionMap inputActionMap = playerInput.actions.FindActionMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName);
			ResetBlockFrame();
			inputActionMap?.Enable();
			SetGamepadUIInputMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName, isEnable: true);
		}
	}

	public static InputAction GetAction(string actionNameOrId)
	{
		if ((bool)SingletonMono<InputManager>.p_instance && (bool)SingletonMono<InputManager>.p_instance.m_playerInput)
		{
			return SingletonMono<InputManager>.p_instance.m_playerInput.actions.FindAction(actionNameOrId);
		}
		return null;
	}

	public static List<InputAction> GetActions(string actionName)
	{
		if ((bool)SingletonMono<InputManager>.p_instance && (bool)SingletonMono<InputManager>.p_instance.m_playerInput)
		{
			PlayerInput playerInput = SingletonMono<InputManager>.p_instance.m_playerInput;
			List<InputAction> list = new List<InputAction>();
			ReadOnlyArray<InputActionMap> actionMaps = playerInput.actions.actionMaps;
			if (string.IsNullOrEmpty(actionName) || actionMaps.Count == 0)
			{
				return list;
			}
			for (int i = 0; i < actionMaps.Count; i++)
			{
				InputAction inputAction = actionMaps.get_Item(i).FindAction(actionName);
				if (inputAction != null)
				{
					list.Add(inputAction);
				}
			}
			return list;
		}
		return null;
	}

	public static string GetActionName(InputAction action)
	{
		return GetActionBindings(action, includeAllSchemes: false);
	}

	private static string GetAllActionBindings(InputAction action)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ReadOnlyArray<InputBinding> bindings = action.bindings;
		for (int i = 0; i < bindings.Count; i++)
		{
			InputBinding inputBinding = bindings.get_Item(i);
			string value2;
			if (inputBinding.isComposite)
			{
				StringBuilder stringBuilder2 = new StringBuilder("Composite:");
				int j;
				for (j = i + 1; j < bindings.Count && bindings.get_Item(j).isPartOfComposite; j++)
				{
					InputBinding inputBinding2 = bindings.get_Item(j);
					string value = ((!string.IsNullOrEmpty(inputBinding2.effectivePath)) ? inputBinding2.effectivePath : inputBinding2.path);
					if (!string.IsNullOrEmpty(value))
					{
						if (stringBuilder2.Length > "Composite:".Length)
						{
							stringBuilder2.Append('+');
						}
						stringBuilder2.Append(value);
					}
				}
				i = j - 1;
				value2 = ((stringBuilder2.Length > "Composite:".Length) ? stringBuilder2.ToString() : string.Empty);
			}
			else
			{
				if (inputBinding.isPartOfComposite)
				{
					continue;
				}
				value2 = ((!string.IsNullOrEmpty(inputBinding.effectivePath)) ? inputBinding.effectivePath : inputBinding.path);
			}
			if (!string.IsNullOrEmpty(value2))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('|');
				}
				stringBuilder.Append(value2);
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetActionBindings(InputAction action, bool includeAllSchemes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int count = action.bindings.Count;
		if (SingletonMono<InputManager>.p_instance == null)
		{
			return stringBuilder.ToString();
		}
		for (int i = 0; i < count; i++)
		{
			InputBinding binding = action.bindings.get_Item(i);
			if (binding.isComposite)
			{
				continue;
			}
			if (!includeAllSchemes)
			{
				string currentControlScheme = CurrentControlScheme;
				if (!IsBindingMatchCurrentDevice(binding) || !binding.groups.Contains(currentControlScheme))
				{
					continue;
				}
			}
			string text = "";
			if (includeAllSchemes)
			{
				if (!string.IsNullOrEmpty(binding.effectivePath))
				{
					text = binding.effectivePath;
				}
				else if (!string.IsNullOrEmpty(binding.path))
				{
					text = binding.path;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				if (IsEnableGamePad)
				{
					InputBinding.DisplayStringOptions options = InputBinding.DisplayStringOptions.DontIncludeInteractions;
					text = binding.ToDisplayString(options, Gamepad.current);
				}
				else
				{
					InputBinding.DisplayStringOptions options2 = InputBinding.DisplayStringOptions.DontIncludeInteractions;
					text = action.GetBindingDisplayString(i, options2);
				}
			}
			if (text.StartsWith("Mutex ", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring("Mutex ".Length);
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("|");
			}
			stringBuilder.Append(text);
		}
		return stringBuilder.ToString();
	}

	public static string GetKeyDisplayName(InputAction action, int index)
	{
		string text = action.GetBindingDisplayString(index, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		if (text.StartsWith("Mutex "))
		{
			text = text.Substring(6);
		}
		if (text.StartsWith("Hold "))
		{
			text = text.Substring(5);
		}
		TDGuideIcon dataByKeyCode = TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetDataByKeyCode(text);
		if (dataByKeyCode != default(TDGuideIcon))
		{
			return dataByKeyCode.disName.value;
		}
		if (text.Length > 5)
		{
			text = text.Substring(0, 5);
		}
		return text;
	}

	public static string GetKeyDesc(InputAction action, int index)
	{
		string text = action.GetBindingDisplayString(index, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		if (text.StartsWith("Mutex "))
		{
			text = text.Substring(6);
		}
		if (text.StartsWith("Hold "))
		{
			text = text.Substring(5);
		}
		return text;
	}

	public static bool GetKeyCache(EInputKeyType key)
	{
		if ((bool)SingletonMono<InputManager>.p_instance && SingletonMono<InputManager>.p_instance.m_keyValueCache.TryGetValue((int)key, out var value))
		{
			return value;
		}
		return false;
	}

	public static string GetKeyEffectiveName(InputAction action, int index)
	{
		if (index < 0 || index >= action.bindings.Count)
		{
			return string.Empty;
		}
		return GetKeyEffectiveName(action.bindings.get_Item(index).effectivePath);
	}

	public static string GetKeyEffectiveName(string effectivePath)
	{
		if (string.IsNullOrEmpty(effectivePath))
		{
			return string.Empty;
		}
		int num = effectivePath.LastIndexOf('/');
		if (num >= 0 && num < effectivePath.Length - 1)
		{
			return effectivePath.Substring(num + 1);
		}
		int num2 = effectivePath.IndexOf('>');
		if (num2 >= 0 && num2 < effectivePath.Length - 1)
		{
			return effectivePath.Substring(num2 + 1);
		}
		return effectivePath;
	}

	public static string SaveAsJson()
	{
		return SingletonMono<InputManager>.p_instance.m_playerInput.actions.SaveBindingOverridesAsJson();
	}

	public static void ReadJson(string json)
	{
		if (!string.IsNullOrEmpty(json))
		{
			SingletonMono<InputManager>.p_instance.m_playerInput.actions.LoadBindingOverridesFromJson(json);
			MarkShortcutKeyDescCacheDirty();
		}
		else
		{
			SingletonMono<InputManager>.p_instance.m_playerInput.actions.RemoveAllBindingOverrides();
			MarkShortcutKeyDescCacheDirty();
		}
		MarkShortcutSignCacheDirty();
		RefreshAction2Key();
	}

	public static void ResetBindingOverrides(bool isGamepad)
	{
		InputBinding inputBinding = InputBinding.MaskByGroup(isGamepad ? "Gamepad" : "Keyboard&Mouse");
		foreach (InputAction action in SingletonMono<InputManager>.p_instance.m_playerInput.actions)
		{
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding binding = action.bindings.get_Item(i);
				if (!binding.hasOverrides || binding.isComposite || (!string.IsNullOrEmpty(binding.groups) && !inputBinding.Matches(binding)))
				{
					continue;
				}
				string text = InputControlPath.TryGetDeviceLayout(binding.path);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				bool num;
				if (!isGamepad)
				{
					if (InputSystem.IsFirstLayoutBasedOnSecond(text, "Keyboard"))
					{
						goto IL_00c1;
					}
					num = InputSystem.IsFirstLayoutBasedOnSecond(text, "Mouse");
				}
				else
				{
					num = InputSystem.IsFirstLayoutBasedOnSecond(text, "Gamepad");
				}
				if (!num)
				{
					continue;
				}
				goto IL_00c1;
				IL_00c1:
				action.RemoveBindingOverride(i);
			}
		}
		MarkShortcutKeyDescCacheDirty();
		MarkShortcutSignCacheDirty();
		RefreshAction2Key();
	}

	public static InputDevice GetCurrentDevice(bool includeVirtualMouse)
	{
		if ((bool)PlayerInput && PlayerInput.devices.Count > 0)
		{
			if (includeVirtualMouse)
			{
				return PlayerInput.devices.get_Item(0);
			}
			for (int i = 0; i < PlayerInput.devices.Count; i++)
			{
				InputDevice inputDevice = PlayerInput.devices.get_Item(i);
				if (inputDevice.layout != "VirtualMouse")
				{
					return inputDevice;
				}
			}
		}
		return null;
	}

	public static void RefreshAction2Key()
	{
		SingletonMono<InputManager>.p_instance.allAction2Keys.Clear();
		foreach (InputActionMap actionMap in SingletonMono<InputManager>.p_instance.m_playerInput.actions.actionMaps)
		{
			foreach (InputAction action in actionMap.actions)
			{
				string key = action.name;
				string allActionBindings = GetAllActionBindings(action);
				if (string.IsNullOrEmpty(allActionBindings))
				{
					continue;
				}
				string[] array = allActionBindings.Split('|');
				if (SingletonMono<InputManager>.p_instance.allAction2Keys.TryGetValue(key, out var value))
				{
					string[] array2 = array;
					foreach (string item in array2)
					{
						if (!value.Contains(item))
						{
							value.Add(item);
						}
					}
				}
				else
				{
					SingletonMono<InputManager>.p_instance.allAction2Keys.Add(key, new List<string>(array));
				}
			}
		}
	}

	public static void SetCameraFollowMouse(bool isFollow)
	{
		SetCameraFollowMouse(isFollow, MouseControlSource.Legacy, s_oLegacyMouseOwner);
	}

	public static MouseControlToken SetCameraFollowMouse(bool isFollow, MouseControlSource eSource, object oOwner)
	{
		return SingletonMono<InputManager>.p_instance.InputMode?.OnInputControlCamera(isFollow, eSource, oOwner);
	}

	public static void ChangeBattleKey(string name, string newKey, int index = 1)
	{
		GetAction(name).ApplyBindingOverride(index, "<Keyboard>/" + newKey);
		MarkShortcutKeyDescCacheDirty();
	}

	public static void StartRebind(InputAction action, int bindingIndex, Action<int, InputActionRebindingExtensions.RebindingOperation> callback)
	{
		if (action.bindings.get_Item(bindingIndex).isComposite)
		{
			int num = bindingIndex + 1;
			if (num < action.bindings.Count && action.bindings.get_Item(num).isPartOfComposite)
			{
				PerformInteractiveRebind(action, num, callback);
			}
		}
		else
		{
			PerformInteractiveRebind(action, bindingIndex, callback);
		}
	}

	public static string GetDisplayNameInControl(InputAction action, int index)
	{
		int count = action.controls.Count;
		if (count < 0 || count <= index)
		{
			return string.Empty;
		}
		return action.controls.get_Item(index).displayName;
	}

	private static void PerformInteractiveRebind(InputAction action, int bindingIndex, Action<int, InputActionRebindingExtensions.RebindingOperation> callback)
	{
		m_RebindOperation?.Cancel();
		m_RebindOperation = action.PerformInteractiveRebinding(bindingIndex).OnCancel((InputActionRebindingExtensions.RebindingOperation operation) =>
		{
			callback(-1, operation);
			CleanUp();
		}).OnComplete((InputActionRebindingExtensions.RebindingOperation operation) =>
		{
			MarkShortcutKeyDescCacheDirty();
			callback(bindingIndex, operation);
			CleanUp();
		});
		m_RebindOperation.Start();
		static void CleanUp()
		{
			m_RebindOperation?.Dispose();
			m_RebindOperation = null;
		}
	}

	public static void ExchangeKey(InputAction key1, InputAction key2, int key1Index, int key2Index)
	{
		string path = key1.controls.get_Item(key1Index).path;
		string path2 = key2.controls.get_Item(key2Index).path;
		key1.ApplyBindingOverride(key1Index, path2);
		MarkShortcutKeyDescCacheDirty();
		key2.ApplyBindingOverride(key2Index, path);
		MarkShortcutKeyDescCacheDirty();
	}

	public void OnControlsChanged()
	{
		controlsChangedDirty = true;
		MarkShortcutKeyDescCacheDirty();
	}

	public static void OnManualKeyEvent(EInputKeyType type, bool isPress)
	{
		if (!(null == SingletonMono<InputManager>.p_instance))
		{
			SingletonMono<InputManager>.p_instance.OnKeyEvent(type, isPress);
		}
	}

	private bool CanPassInput(EInputKeyType type)
	{
		if (leftInsertKeyListeners.Count == 0 && m_leftInsertConsumedKeys.Count == 0)
		{
			return true;
		}
		if (!GuideConst.InputKey2ActionMap.TryGetValue(type, out var value))
		{
			InputLog("输入KeyType{0} 没有在GuideConst中配置 导致无法检测 请联系开发刷新一下", type.ToString(), InputLogType.Error);
			return true;
		}
		if (!allAction2Keys.TryGetValue(GetBareActionName(value), out var value2))
		{
			InputLog("输入KeyType{0} 没有在allAction2Keys中出现 联系开发检查一下ReadJson逻辑是否有效", type.ToString(), InputLogType.Error);
			return true;
		}
		for (int num = leftInsertKeyListeners.Count - 1; num >= 0; num--)
		{
			LeftInsertKeyListener leftInsertKeyListener = leftInsertKeyListeners.get_Item(num);
			if (GuideConst.InputKey2ActionMap.TryGetValue(leftInsertKeyListener.type, out var value3) && allAction2Keys.TryGetValue(GetBareActionName(value3), out var value4))
			{
				foreach (string item in value4)
				{
					if (!IsBindingFromOtherInputMode(item) && !string.IsNullOrEmpty(item) && value2.Contains(item) && !AreLeftInsertTapHoldSeparate(value, value3, item) && (leftInsertKeyListener.canConsume == null || leftInsertKeyListener.canConsume()))
					{
						if (type == leftInsertKeyListener.type && IsEnableGamePad)
						{
							RecordConsumedLeftInsertKey(value3);
						}
						return type == leftInsertKeyListener.type;
					}
				}
			}
		}
		foreach (ConsumedLeftInsertKey leftInsertConsumedKey in m_leftInsertConsumedKeys)
		{
			if (!IsBindingFromOtherInputMode(leftInsertConsumedKey.key) && value2.Contains(leftInsertConsumedKey.key) && !AreLeftInsertTapHoldSeparate(GetLeftInsertInteraction(value, leftInsertConsumedKey.key), leftInsertConsumedKey.interaction))
			{
				return false;
			}
		}
		return true;
	}

	private void RecordConsumedLeftInsertKey(string actionName)
	{
		InputAction action = GetAction(actionName);
		if (!(action?.activeControl is ButtonControl buttonControl))
		{
			return;
		}
		int bindingIndexForControl = action.GetBindingIndexForControl(buttonControl);
		if (bindingIndexForControl < 0)
		{
			return;
		}
		InputBinding inputBinding = action.bindings.get_Item(bindingIndexForControl);
		if (inputBinding.isComposite || inputBinding.isPartOfComposite || string.IsNullOrEmpty(inputBinding.effectivePath) || IsBindingFromOtherInputMode(inputBinding.effectivePath))
		{
			return;
		}
		foreach (ConsumedLeftInsertKey leftInsertConsumedKey in m_leftInsertConsumedKeys)
		{
			if (leftInsertConsumedKey.button == buttonControl && leftInsertConsumedKey.key == inputBinding.effectivePath)
			{
				return;
			}
		}
		m_leftInsertConsumedKeys.Add(new ConsumedLeftInsertKey
		{
			key = inputBinding.effectivePath,
			button = buttonControl,
			interaction = GetLeftInsertInteraction(actionName, inputBinding.effectivePath)
		});
	}

	private void ClearReleasedLeftInsertKeys()
	{
		m_leftInsertConsumedKeys.RemoveAll((ConsumedLeftInsertKey input) => !input.button.device.added || !input.button.isPressed);
	}

	private bool AreLeftInsertTapHoldSeparate(string actionName, string leftActionName, string key)
	{
		return AreLeftInsertTapHoldSeparate(GetLeftInsertInteraction(actionName, key), GetLeftInsertInteraction(leftActionName, key));
	}

	private static bool AreLeftInsertTapHoldSeparate(LeftInsertInteraction input, LeftInsertInteraction owner)
	{
		if (input != LeftInsertInteraction.Tap || owner != LeftInsertInteraction.Hold)
		{
			if (input == LeftInsertInteraction.Hold)
			{
				return owner == LeftInsertInteraction.Tap;
			}
			return false;
		}
		return true;
	}

	private LeftInsertInteraction GetLeftInsertInteraction(string actionName, string key)
	{
		if (!m_playerInput || !m_playerInput.actions || key.StartsWith("Composite:", StringComparison.Ordinal))
		{
			return LeftInsertInteraction.Other;
		}
		LeftInsertInteraction leftInsertInteraction = LeftInsertInteraction.None;
		string bareActionName = GetBareActionName(actionName);
		foreach (InputActionMap actionMap in m_playerInput.actions.actionMaps)
		{
			InputAction inputAction = actionMap.FindAction(bareActionName);
			if (inputAction == null)
			{
				continue;
			}
			foreach (InputBinding binding in inputAction.bindings)
			{
				if (!binding.isComposite && !binding.isPartOfComposite && !(binding.effectivePath != key))
				{
					LeftInsertInteraction leftInsertInteraction2 = ParseLeftInsertInteraction(binding.effectiveInteractions) | ParseLeftInsertInteraction(inputAction.interactions);
					leftInsertInteraction |= ((leftInsertInteraction2 == LeftInsertInteraction.None) ? LeftInsertInteraction.Other : leftInsertInteraction2);
				}
			}
		}
		if (leftInsertInteraction != LeftInsertInteraction.None)
		{
			return leftInsertInteraction;
		}
		return LeftInsertInteraction.Other;
	}

	private static LeftInsertInteraction ParseLeftInsertInteraction(string interactions)
	{
		LeftInsertInteraction leftInsertInteraction = LeftInsertInteraction.None;
		if (string.IsNullOrEmpty(interactions))
		{
			return leftInsertInteraction;
		}
		foreach (NameAndParameters item in NameAndParameters.ParseMultiple(interactions))
		{
			if (string.Equals(item.name, "Tap", StringComparison.OrdinalIgnoreCase))
			{
				leftInsertInteraction |= LeftInsertInteraction.Tap;
			}
			else
			{
				leftInsertInteraction = ((!string.Equals(item.name, "Hold", StringComparison.OrdinalIgnoreCase)) ? (leftInsertInteraction | LeftInsertInteraction.Other) : (leftInsertInteraction | LeftInsertInteraction.Hold));
			}
		}
		return leftInsertInteraction;
	}

	private static string GetBareActionName(string actionName)
	{
		int num = actionName.IndexOf('/');
		if (num < 0)
		{
			return actionName;
		}
		return actionName.Substring(num + 1);
	}

	private static bool IsBindingFromOtherInputMode(string bindingPath)
	{
		if (string.IsNullOrEmpty(bindingPath))
		{
			return false;
		}
		if (bindingPath.StartsWith("Composite:", StringComparison.Ordinal))
		{
			bindingPath = bindingPath.Substring("Composite:".Length);
		}
		bool flag = bindingPath.get_Chars(0) == '<' && bindingPath.StartsWith("<Gamepad", StringComparison.OrdinalIgnoreCase);
		if (!IsEnableGamePad)
		{
			return flag;
		}
		return !flag;
	}

	private static bool IsInSwitchCD(EInputKeyType type)
	{
		if (s_CDCheckWhiteList.Contains(type))
		{
			return false;
		}
		return Time.time - SingletonMono<InputManager>.p_instance.m_CDTime < Time.deltaTime * 2f;
	}

	private static bool BlockedByGamepadCombKey(EInputKeyType type)
	{
		if (!IsEnableGamePad)
		{
			return false;
		}
		InputDevice currentDevice = GetCurrentDevice(includeVirtualMouse: false);
		float num = 0f;
		if (currentDevice != null && currentDevice is Gamepad gamepad)
		{
			num = gamepad.rightShoulder.ReadValue();
			if (num > 0.1f)
			{
				switch (type)
				{
				case EInputKeyType.EMainEvade:
				case EInputKeyType.EMainJump:
				case EInputKeyType.EMainSwitchHero3:
				case EInputKeyType.EMainAttack:
				case EInputKeyType.EMainCountermeasures:
				case EInputKeyType.EMainSkill:
				case EInputKeyType.EMainUltimateSkill:
				case EInputKeyType.EMainPetSkill:
				case EInputKeyType.EMainCrouch:
				case EInputKeyType.EMainFlyUp:
				case EInputKeyType.EMainFlyFall:
					return true;
				default:
					return false;
				}
			}
			return false;
		}
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		if (m_playerInput == null)
		{
			m_playerInput = GetComponent<PlayerInput>();
			if (!m_playerInput)
			{
				InputLog("[InputManager]: 找不到PlayerInput组件", InputLogType.Error);
			}
		}
	}

	private void Start()
	{
		if ((bool)m_playerInput)
		{
			m_playerInput.defaultActionMap = null;
			m_playerInput.currentActionMap = null;
			SetInputmap(EInputMapType.BlanketInputMap, enableUI: true);
			m_ForbidInputReasons.Clear();
			m_keyValueCache.Clear();
		}
		lastTimeCount = -1.0;
		gamePadStart = 0.0;
		MouseKeyboardStart = 0.0;
		m_connectedGamepadDeviceIds.Clear();
		gamePadModel = string.Empty;
		foreach (Gamepad item in Gamepad.all)
		{
			m_connectedGamepadDeviceIds.Add(item.deviceId);
			if (string.IsNullOrEmpty(gamePadModel))
			{
				RecordGamepadModel(item);
			}
		}
		if (m_playerInput != null)
		{
			RecordGamepadModel(m_playerInput.GetDevice<Gamepad>());
		}
		InputSystem.onDeviceChange += OnInputDeviceChange;
		m_anyButtonPressListener = InputSystem.onAnyButtonPress.Call(OnAnyButtonPress);
		InputSystem.onActionChange += OnInputActionChange;
		InputSystem.onAfterUpdate += ClearReleasedLeftInsertKeys;
		RuntimeConfigurationManager.OnRuntimeContextChanged += OnRuntimeGamepadPromptLayoutChanged;
		HandleControlSchemeChanging();
		ControllerInputRemapper.Initialize();
		InitializeShortcutKeyDescCache();
		RegisterSdkBlockInput();
	}

	protected override void OnDestroy()
	{
		UnregisterSdkBlockInput();
		InputSystem.onDeviceChange -= OnInputDeviceChange;
		m_anyButtonPressListener?.Dispose();
		m_anyButtonPressListener = null;
		InputSystem.onActionChange -= OnInputActionChange;
		InputSystem.onAfterUpdate -= ClearReleasedLeftInsertKeys;
		m_leftInsertConsumedKeys.Clear();
		RuntimeConfigurationManager.OnRuntimeContextChanged -= OnRuntimeGamepadPromptLayoutChanged;
		m_shortcutKeyDescCache.Clear();
		m_shortcutKeyDescLookup.Clear();
		MarkShortcutKeyDescCacheDirty();
		base.OnDestroy();
	}

	private void OnIOSDeviceChanged(InputDevice device, InputDeviceChange change)
	{
		if (device is DualShockGamepad)
		{
			m_isPSGamepadEntryDirty = true;
		}
	}

	private void RefreshPSGamepadEntries()
	{
		m_psGamepadEntryCount = 0;
		ReadOnlyArray<InputDevice> devices = InputSystem.devices;
		InputLog("[Touchpad] RefreshPSGamepadEntries: 系统设备总数={0}", devices.Count, InputLogType.Info);
		for (int i = 0; i < devices.Count; i++)
		{
			if (devices.get_Item(i) is DualShockGamepad { added: not false, touchpadButton: not null } dualShockGamepad && m_psGamepadEntryCount < 4)
			{
				m_psGamepadEntries[m_psGamepadEntryCount].device = dualShockGamepad;
				m_psGamepadEntries[m_psGamepadEntryCount].handle = 0L;
				InputLog("[Touchpad]   ✓ 条目[{0}]: layout={1}, product={2}, deviceId={3}", m_psGamepadEntryCount, dualShockGamepad.layout, dualShockGamepad.description.product, dualShockGamepad.deviceId, InputLogType.Info);
				m_psGamepadEntryCount++;
			}
		}
		InputLog("[Touchpad] RefreshPSGamepadEntries 完成: PS手柄数={0}", m_psGamepadEntryCount, InputLogType.Info);
		m_isPSGamepadEntryDirty = false;
	}

	private void PollAndInjectTouchpadEvent()
	{
		if (m_isPSGamepadEntryDirty)
		{
			RefreshPSGamepadEntries();
		}
		if (m_psGamepadEntryCount == 0)
		{
			return;
		}
		for (int i = 0; i < m_psGamepadEntryCount; i++)
		{
			if (m_psGamepadEntries[i].handle == 0L)
			{
				string product = m_psGamepadEntries[i].device.description.product;
				InputLog("[Touchpad] 开始获取 handle: product='{0}', entryIndex={1}", product, i, InputLogType.Info);
				break;
			}
		}
		for (int j = 0; j < m_psGamepadEntryCount; j++)
		{
			ref PSGamepadEntry reference = ref m_psGamepadEntries[j];
			if (reference.device == null || !reference.device.added)
			{
				InputLog("[Touchpad] 条目[{0}] 设备已断开，标记 dirty", j, InputLogType.Info);
				m_isPSGamepadEntryDirty = true;
				continue;
			}
			bool isPressed = reference.device.touchpadButton.isPressed;
			if (reference.device.touchpadButton.isPressed != isPressed)
			{
				InputSystem.QueueDeltaStateEvent(reference.device.touchpadButton, (byte)(isPressed ? 1u : 0u));
			}
		}
	}

	private void ReconcileStuckGamepadScheme()
	{
		if (!m_playerInput)
		{
			return;
		}
		if (m_playerInput.currentControlScheme != "Gamepad")
		{
			m_stuckGamepadRecoverAttempted = false;
		}
		else if (m_playerInput.GetDevice<Gamepad>() != null)
		{
			m_stuckGamepadRecoverAttempted = false;
		}
		else if (!m_stuckGamepadRecoverAttempted)
		{
			Gamepad gamepad = Gamepad.current;
			if (gamepad == null && Gamepad.all.Count > 0)
			{
				gamepad = Gamepad.all.get_Item(0);
			}
			if (gamepad != null && gamepad.added)
			{
				m_stuckGamepadRecoverAttempted = true;
				InputLog("[GamepadDevice] 手柄残留Gamepad方案但未配对，自动补配对恢复 deviceId={0}", gamepad.deviceId, InputLogType.Warning);
				InputUser.PerformPairingWithDevice(gamepad, m_playerInput.user);
				HandleControlSchemeChanging();
			}
		}
	}

	public void Update()
	{
		if (controlsChangedDirty)
		{
			controlsChangedDirty = false;
			HandleControlSchemeChanging();
		}
		ReconcileStuckGamepadScheme();
		UpdateVirtualMouse();
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null && InputCameraPOVActions != null)
		{
			InputCameraPOVActions(tactics.cinemachineCameraPrefab.transform.forward);
		}
	}

	public static void SetVirtualMouseClickGameObjects(GameObject go, bool isAdd)
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput != null)
		{
			if (isAdd)
			{
				SingletonMono<InputManager>.p_instance.m_virtualMouseInput.clickGameObjects.Add(go);
			}
			else
			{
				SingletonMono<InputManager>.p_instance.m_virtualMouseInput.clickGameObjects.Remove(go);
			}
		}
	}

	public static void SetVirtualMouseEnable(bool isEnable)
	{
		SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse = isEnable;
		if ((bool)SingletonMono<InputManager>.p_instance.m_virtualMouseInput)
		{
			SingletonMono<InputManager>.p_instance.m_virtualMouseInput.SetVirtualMouseEnable(isEnable);
			LSelectableAssistant.Enabled = !isEnable;
		}
	}

	public static void SetVirtualCursorVisible(bool isEnable)
	{
		if ((bool)SingletonMono<InputManager>.p_instance.m_virtualMouseInput)
		{
			bool flag = SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse & isEnable;
			SingletonMono<InputManager>.p_instance.m_virtualMouseInput.SetCursorVisible(flag);
			if (SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse)
			{
				LSelectableAssistant.Enabled = !flag;
			}
		}
	}

	public static void RefreshVirtualMouse()
	{
		if ((bool)SingletonMono<InputManager>.p_instance.m_virtualMouseInput)
		{
			SingletonMono<InputManager>.p_instance.m_virtualMouseInput.RefreshPosition();
		}
	}

	public static bool GetVirtualMouseButton(MouseButton mouseButton)
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput != null && SingletonMono<InputManager>.p_instance.m_isEnableGamePad && SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse)
		{
			return SingletonMono<InputManager>.p_instance.m_virtualMouseInput.GetVirtualMouseButton(mouseButton);
		}
		return false;
	}

	public static Vector3 GetVirtualMousePosition()
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput.virtualMouse != null && SingletonMono<InputManager>.p_instance.m_isEnableGamePad && SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse)
		{
			return SingletonMono<InputManager>.p_instance.m_virtualMouseInput.virtualMouse.position.value;
		}
		return Input.mousePosition;
	}

	public static void SetVirtualMousePosition(Vector2 newPosition, Vector2 deltaPosition = default(Vector2))
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput.virtualMouse != null && SingletonMono<InputManager>.p_instance.m_isEnableGamePad && SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse)
		{
			SingletonMono<InputManager>.p_instance.m_virtualMouseInput.MoveToNewPosition(newPosition, deltaPosition);
		}
	}

	public static void SetVirtualMouseAutoAttach(bool isEnabled)
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput != null && SingletonMono<InputManager>.p_instance.m_virtualMouseInput.virtualMouse != null)
		{
			SingletonMono<InputManager>.p_instance.m_virtualMouseInput.IsAutoAttachEnabled = isEnabled;
		}
	}

	public static bool IsSpecialGamepadKey(string key)
	{
		return GamepadAssetsConfigInstance.SpecialKeyImg.ContainsKey(key);
	}

	private static string GetGamepadPromptLayoutName()
	{
		if (!RuntimeConfigurationManager.IsCloudGame)
		{
			return GetCurrentDevice(includeVirtualMouse: false)?.layout;
		}
		return RuntimeConfigurationManager.GamepadPromptLayout switch
		{
			EGamepadPromptLayout.Xbox => "XInputControllerWindows", 
			EGamepadPromptLayout.PS4 => "DualShock4GamepadHID", 
			EGamepadPromptLayout.PS5 => "DualSenseGamepadHID", 
			EGamepadPromptLayout.Switch => "SwitchProControllerHID", 
			_ => GetCurrentDevice(includeVirtualMouse: false)?.layout, 
		};
	}

	public static bool IsPsStyleGamepadPrompt()
	{
		if (!RuntimeConfigurationManager.IsCloudGame)
		{
			return Gamepad.current is DualShockGamepad;
		}
		string gamepadPromptLayoutName = GetGamepadPromptLayoutName();
		if (!(gamepadPromptLayoutName == "DualShock4GamepadHID"))
		{
			return gamepadPromptLayoutName == "DualSenseGamepadHID";
		}
		return true;
	}

	public static string GetKeyImagePath(string key, bool useFilled = true)
	{
		if (TryGetKeyImagePath(key, out var res, useFilled))
		{
			return res;
		}
		return null;
	}

	public static bool TryGetKeyImagePath(string key, out string res, bool useFilled = true)
	{
		res = null;
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		string gamepadPromptLayoutName = GetGamepadPromptLayoutName();
		if (string.IsNullOrEmpty(gamepadPromptLayoutName) || !GamepadAssetsConfigInstance.AllBasicKeyImg.TryGetValue(gamepadPromptLayoutName, out var value) || !GamepadAssetsConfigInstance.ImgSrcDir.TryGetValue(gamepadPromptLayoutName, out var value2))
		{
			return false;
		}
		if (GamepadAssetsConfigInstance.KeyRedirect.TryGetValue(key, out var value3))
		{
			key = value3;
		}
		string text = value2 + "/" + (useFilled ? "filled_" : "line_");
		if (GamepadAssetsConfigInstance.SpecialKeyImg.TryGetValue(key, out var value4))
		{
			res = text + value4;
			return true;
		}
		if (value.TryGetValue(key, out var value5))
		{
			res = text + value5;
			return true;
		}
		return false;
	}

	public static string GetCurrentPadDisplayImagePath()
	{
		string gamepadPromptLayoutName = GetGamepadPromptLayoutName();
		if (string.IsNullOrEmpty(gamepadPromptLayoutName))
		{
			return null;
		}
		string arg = GamepadAssetsConfigInstance.DefaultLayoutVendor;
		if (GamepadAssetsConfigInstance.SpecificLayoutVendor.TryGetValue(gamepadPromptLayoutName, out var value))
		{
			arg = value;
		}
		return string.Format(GamepadAssetsConfigInstance.PadDisplayImage, arg);
	}

	private void OnRuntimeGamepadPromptLayoutChanged()
	{
		if (RuntimeConfigurationManager.IsCloudGame)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ControlSchemeChange);
		}
	}

	public static Vector2 GetRStickValue()
	{
		Vector2 result = new Vector2(0f, 0f);
		if (IsEnableGamePad)
		{
			if (m_CachedRStickAction == null)
			{
				m_CachedRStickAction = GetAction("Common_RStickMove");
			}
			if (m_CachedRStickAction != null)
			{
				return m_CachedRStickAction.ReadValue<Vector2>();
			}
		}
		return result;
	}

	public static bool IsBindingMatchCurrentDevice(InputBinding binding)
	{
		if (!IsEnableGamePad)
		{
			return true;
		}
		return InputControlPath.TryFindControl(GetCurrentDevice(includeVirtualMouse: false), binding.path) != null;
	}

	public static InputBinding? FindBindingForDevice(InputAction action, InputDevice device)
	{
		if (action == null || device == null)
		{
			return null;
		}
		for (int i = 0; i < action.bindings.Count; i++)
		{
			InputBinding value = action.bindings.get_Item(i);
			if (!value.isComposite && value.groups.Contains(PlayerInput.currentControlScheme) && InputControlPath.TryFindControl(device, value.path) != null)
			{
				return value;
			}
		}
		return null;
	}

	public static bool IfRequireKeyIsPressed(EInputKeyType keyType)
	{
		if (!IsEnableGamePad)
		{
			return true;
		}
		bool result = true;
		if (GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
		{
			result = IfRequireActionIsPressed(value);
		}
		return result;
	}

	public static bool IfRequireActionIsPressed(string actionName)
	{
		if (!IsEnableGamePad)
		{
			return true;
		}
		bool result = true;
		InputAction action = GetAction(actionName);
		if (action != null)
		{
			InputBinding? inputBinding = FindBindingForDevice(action, GetCurrentDevice(includeVirtualMouse: false));
			if (inputBinding.HasValue)
			{
				string interactions = inputBinding.Value.interactions;
				result = !s_pressTapRegex.IsMatch(interactions) && !s_pressTapRegex.IsMatch(action.interactions);
			}
		}
		return result;
	}

	public static List<InputBinding> GetBindingsForCurrentScheme(InputAction action)
	{
		if (PlayerInput == null)
		{
			return null;
		}
		if (action == null)
		{
			return null;
		}
		List<InputBinding> list = new List<InputBinding>();
		bool flag = false;
		for (int i = 0; i < action.bindings.Count; i++)
		{
			InputBinding inputBinding = action.bindings.get_Item(i);
			if (inputBinding.isComposite)
			{
				flag = true;
				list.Clear();
			}
			else if (flag)
			{
				if (inputBinding.isPartOfComposite && inputBinding.groups.Contains(PlayerInput.currentControlScheme) && IsBindingMatchCurrentDevice(inputBinding))
				{
					list.Add(inputBinding);
					continue;
				}
				flag = false;
				if (list.Count > 1)
				{
					break;
				}
			}
			else if (!inputBinding.isPartOfComposite && inputBinding.groups.Contains(PlayerInput.currentControlScheme) && IsBindingMatchCurrentDevice(inputBinding))
			{
				list.Add(inputBinding);
				break;
			}
		}
		return list;
	}

	public static void SetPadDeadZoneValue(float newMin)
	{
		InputSettings settings = InputSystem.settings;
		settings.defaultDeadzoneMin = newMin;
		InputSystem.settings = settings;
	}

	public static void ExchangeKeyForCurrentDevice(InputAction action1, InputAction action2)
	{
		if (action1 == null || action2 == null)
		{
			return;
		}
		List<InputBinding> bindingsForCurrentScheme = GetBindingsForCurrentScheme(action1);
		List<InputBinding> bindingsForCurrentScheme2 = GetBindingsForCurrentScheme(action2);
		if (bindingsForCurrentScheme == null || bindingsForCurrentScheme2 == null || bindingsForCurrentScheme.Count <= 0 || bindingsForCurrentScheme2.Count <= 0)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < action1.bindings.Count; i++)
		{
			if (action1.bindings.get_Item(i).id == bindingsForCurrentScheme.get_Item(0).id)
			{
				num = i;
				break;
			}
		}
		for (int j = 0; j < action2.bindings.Count; j++)
		{
			if (action2.bindings.get_Item(j).id == bindingsForCurrentScheme2.get_Item(0).id)
			{
				num2 = j;
				break;
			}
		}
		if (num >= 0 && num2 >= 0)
		{
			string effectivePath = bindingsForCurrentScheme.get_Item(0).effectivePath;
			string effectivePath2 = bindingsForCurrentScheme2.get_Item(0).effectivePath;
			action1.ApplyBindingOverride(num, effectivePath2);
			MarkShortcutKeyDescCacheDirty();
			action2.ApplyBindingOverride(num2, effectivePath);
			MarkShortcutKeyDescCacheDirty();
		}
	}

	public static void ExchangeKeyForAllMaps(InputAction action1, InputAction action2)
	{
		if (action1 != null && action2 != null)
		{
			List<InputBinding> bindingsForCurrentScheme = GetBindingsForCurrentScheme(action1);
			List<InputBinding> bindingsForCurrentScheme2 = GetBindingsForCurrentScheme(action2);
			if (bindingsForCurrentScheme != null && bindingsForCurrentScheme2 != null && bindingsForCurrentScheme.Count != 0 && bindingsForCurrentScheme2.Count != 0)
			{
				string effectivePath = bindingsForCurrentScheme.get_Item(0).effectivePath;
				string effectivePath2 = bindingsForCurrentScheme2.get_Item(0).effectivePath;
				ApplyBindingOverrideToActions(GetActions(action1.name), effectivePath2);
				ApplyBindingOverrideToActions(GetActions(action2.name), effectivePath);
			}
		}
	}

	public static void ApplyBindingOverrideToActions(List<InputAction> actions, string targetPath)
	{
		if (actions == null)
		{
			return;
		}
		foreach (InputAction action in actions)
		{
			List<InputBinding> bindingsForCurrentScheme = GetBindingsForCurrentScheme(action);
			if (bindingsForCurrentScheme == null || bindingsForCurrentScheme.Count == 0)
			{
				continue;
			}
			int num = -1;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (action.bindings.get_Item(i).id == bindingsForCurrentScheme.get_Item(0).id)
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				action.ApplyBindingOverride(num, targetPath);
				MarkShortcutKeyDescCacheDirty();
			}
		}
	}

	public static bool HasGamepadInputBinding(InputAction action)
	{
		if (action == null)
		{
			return false;
		}
		return action.bindings.IndexOf((InputBinding binding) => binding.effectivePath.Contains("Gamepad", StringComparison.OrdinalIgnoreCase)) != -1;
	}

	public static bool DoesGamepadInputBindingIsHold(InputAction action)
	{
		if (action == null)
		{
			return false;
		}
		InputBinding? inputBinding = FindBindingForDevice(action, GetCurrentDevice(includeVirtualMouse: false));
		if (inputBinding.HasValue)
		{
			return inputBinding.Value.interactions.Contains("Hold");
		}
		return false;
	}

	private void UpdateVirtualMouse()
	{
		if (m_virtualMouseInput == null || m_virtualMouseInput.virtualMouse == null || !m_virtualMouseInput.isEnabled || !m_virtualMouseInput.isShowCursor)
		{
			if (m_isVirtualMousePressed)
			{
				m_isVirtualMousePressed = false;
				m_isVirtualMouseDragging = false;
				m_virtualMousePressPos = Vector2.zero;
				m_virtualMousePressTime = 0f;
			}
			return;
		}
		bool virtualMouseButton = m_virtualMouseInput.GetVirtualMouseButton(MouseButton.Left);
		Vector2 value = m_virtualMouseInput.virtualMouse.position.value;
		if (!m_isVirtualMousePressed)
		{
			if (virtualMouseButton)
			{
				m_isVirtualMousePressed = virtualMouseButton;
				m_virtualMousePressPos = m_virtualMouseInput.virtualMouse.position.value;
				m_virtualMousePressTime = Time.unscaledTime;
			}
			return;
		}
		Vector2 vector = m_virtualMousePressPos - value;
		if (!virtualMouseButton)
		{
			if (m_isVirtualMouseDragging)
			{
				OnVirtualMouseDragEnd?.Invoke(m_virtualMousePressPos, value);
			}
			else if (Time.unscaledTime - m_virtualMousePressTime < 0.5f && vector.sqrMagnitude < 0.01f)
			{
				OnVirtualMouseClick?.Invoke(m_virtualMousePressPos);
			}
			m_isVirtualMousePressed = false;
			m_isVirtualMouseDragging = false;
			m_virtualMousePressPos = Vector2.zero;
			m_virtualMousePressTime = 0f;
		}
		else if (!m_isVirtualMouseDragging)
		{
			if (vector.sqrMagnitude > 0.01f)
			{
				m_isVirtualMouseDragging = true;
				OnVirtualMouseDragStart?.Invoke(m_virtualMousePressPos, value);
			}
		}
		else
		{
			OnVirtualMouseDrag?.Invoke(m_virtualMousePressPos, value);
		}
	}

	public Gamepad GetGamepad()
	{
		if (m_isEnableGamePad)
		{
			return m_playerInput.GetDevice<Gamepad>();
		}
		return null;
	}

	private bool IsInWhiteList(BufferKeyInput buffer)
	{
		if (buffer.isPress)
		{
			return s_whiteNamesDic.ContainsKey(buffer.type);
		}
		return false;
	}

	private static void LoadFrameDispatchRules()
	{
		s_keyDispatchRules.Clear();
		try
		{
			Dictionary<string, List<InputDispatchRuleConfigData>> dictionary = BuildAllInputDispatchRuleConfig("Assets/ResourcesAssets/Program/UIConfig/InputDispatchRules.json");
			if (dictionary != null)
			{
				foreach (KeyValuePair<string, List<InputDispatchRuleConfigData>> item in dictionary)
				{
					if (!Enum.TryParse<EInputMapType>(item.Key, out var result))
					{
						continue;
					}
					if (!s_keyDispatchRules.ContainsKey(result))
					{
						s_keyDispatchRules.Add(result, new Dictionary<EInputKeyType, InputDispatchRule>());
					}
					for (int i = 0; i < item.Value.Count; i++)
					{
						InputDispatchRuleConfigData inputDispatchRuleConfigData = item.Value.get_Item(i);
						if (inputDispatchRuleConfigData == null || !inputDispatchRuleConfigData.enable)
						{
							continue;
						}
						if (string.IsNullOrEmpty(inputDispatchRuleConfigData.keyName))
						{
							InputLog("[FrameDispatch] empty keyName in json item index={0}", i, InputLogType.Error);
							continue;
						}
						if (!Enum.TryParse<EInputKeyType>(inputDispatchRuleConfigData.keyName, out var result2))
						{
							InputLog("[FrameDispatch] invalid keyName in json: keyName={0}", inputDispatchRuleConfigData.keyName, InputLogType.Error);
							continue;
						}
						EInputDispatchGroup eInputDispatchGroup = (EInputDispatchGroup)inputDispatchRuleConfigData.group;
						EInputConflictPolicy policy = (EInputConflictPolicy)inputDispatchRuleConfigData.policy;
						int param = inputDispatchRuleConfigData.param;
						if (!Enum.IsDefined(typeof(EInputDispatchGroup), eInputDispatchGroup))
						{
							InputLog("[FrameDispatch] invalid group in json: keyName={0}, group={1}", inputDispatchRuleConfigData.keyName, inputDispatchRuleConfigData.group, InputLogType.Error);
							continue;
						}
						if (!Enum.IsDefined(typeof(EInputConflictPolicy), policy))
						{
							InputLog("[FrameDispatch] invalid policy in json: keyName={0}, policy={1}", inputDispatchRuleConfigData.keyName, inputDispatchRuleConfigData.policy, InputLogType.Error);
							continue;
						}
						if (inputDispatchRuleConfigData.keyType != 0 && inputDispatchRuleConfigData.keyType != (int)result2)
						{
							InputLog("[FrameDispatch] keyType mismatch in json: keyName={0}, parsedEnumValue={1}, jsonKeyType={2}", inputDispatchRuleConfigData.keyName, (int)result2, inputDispatchRuleConfigData.keyType, InputLogType.Warning);
						}
						if (s_keyDispatchRules.get_Item(result).ContainsKey(result2))
						{
							InputLog("[FrameDispatch] duplicate keyName/json rule: keyName={0}, oldGroup={1}, oldPolicy={2}, newGroup={3}, newPolicy={4}", inputDispatchRuleConfigData.keyName, s_keyDispatchRules.get_Item(result).get_Item(result2).group, s_keyDispatchRules.get_Item(result).get_Item(result2).policy, eInputDispatchGroup, policy, InputLogType.Warning);
						}
						s_keyDispatchRules.get_Item(result).set_Item(result2, new InputDispatchRule(eInputDispatchGroup, policy, param));
					}
				}
			}
			s_keyDispatchRulesLoaded = true;
		}
		catch (Exception arg)
		{
			s_keyDispatchRulesLoaded = false;
			InputLog("[FrameDispatch] LoadFrameDispatchRulesFromJson exception: {0}", arg, InputLogType.Error);
		}
	}

	public static void ReloadFrameDispatchRules()
	{
		if (!(SingletonMono<InputManager>.p_instance == null))
		{
			LoadFrameDispatchRules();
			if (InputDebugEnabled)
			{
				InputLog("[FrameDispatch] ReloadFrameDispatchRules", InputLogType.Info);
			}
		}
	}

	private static InputActionDispatchRuleTable GetConfigJson(string filePath)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(filePath, EAssetOperationModule.UI);
		if (!assetOperation.Success)
		{
			InputLog("[FrameDispatch] json file not found in Resources: {0}", filePath, InputLogType.Error);
			return null;
		}
		string text = assetOperation.GetAsset<TextAsset>().text;
		if (string.IsNullOrEmpty(text))
		{
			InputLog("[FrameDispatch] json file is empty: {0}", filePath, InputLogType.Warning);
			return null;
		}
		InputActionDispatchRuleTable inputActionDispatchRuleTable = JsonUtility.FromJson<InputActionDispatchRuleTable>(text);
		if (inputActionDispatchRuleTable == null)
		{
			InputLog("[FrameDispatch] parse json root failed: {0}", filePath, InputLogType.Error);
			return null;
		}
		assetOperation.Dispose();
		return inputActionDispatchRuleTable;
	}

	private static Dictionary<string, List<InputDispatchRuleConfigData>> BuildAllInputDispatchRuleConfig(string filePath)
	{
		Dictionary<string, List<InputDispatchRuleConfigData>> dictionary = new Dictionary<string, List<InputDispatchRuleConfigData>>();
		try
		{
			InputActionDispatchRuleTable configJson = GetConfigJson(filePath);
			if (configJson == null)
			{
				InputLog("[FrameDispatch] parse json root failed: {0}", filePath, InputLogType.Error);
				return dictionary;
			}
			if (configJson.maps == null || configJson.maps.Count == 0)
			{
				InputLog("[FrameDispatch] json maps is null or empty: {0}", filePath, InputLogType.Warning);
				return dictionary;
			}
			foreach (InputActionDispatchRuleMap map in configJson.maps)
			{
				if (map.rules == null || map.rules.Count == 0)
				{
					InputLog("[FrameDispatch] json rules is null or empty: {0}", filePath, InputLogType.Warning);
					return dictionary;
				}
				string mapName = map.mapName;
				dictionary.TryAdd(mapName, new List<InputDispatchRuleConfigData>());
				for (int i = 0; i < map.rules.Count; i++)
				{
					InputActionDispatchRule inputActionDispatchRule = map.rules.get_Item(i);
					if (inputActionDispatchRule == null)
					{
						continue;
					}
					if (string.IsNullOrEmpty(inputActionDispatchRule.keyName))
					{
						InputLog("[FrameDispatch] json rule keyName is null or empty, index={0}", i, InputLogType.Warning);
						continue;
					}
					if (Enum.TryParse<EInputKeyType>(inputActionDispatchRule.keyName, out var result))
					{
						if (inputActionDispatchRule.keyType != 0 && inputActionDispatchRule.keyType != (int)result && InputDebugEnabled)
						{
							InputLog("[FrameDispatch] json keyName/keyType mismatch: keyName={0}, parsed={1}, jsonKeyType={2}", inputActionDispatchRule.keyName, (int)result, inputActionDispatchRule.keyType, InputLogType.Warning);
						}
					}
					else
					{
						InputLog("[FrameDispatch] json keyName cannot parse to EInputKeyType: {0}", inputActionDispatchRule.keyName, InputLogType.Warning);
					}
					dictionary.get_Item(mapName).Add(new InputDispatchRuleConfigData
					{
						keyName = inputActionDispatchRule.keyName,
						keyType = inputActionDispatchRule.keyType,
						group = inputActionDispatchRule.group,
						policy = inputActionDispatchRule.policy,
						enable = inputActionDispatchRule.enable,
						param = inputActionDispatchRule.param
					});
				}
			}
			if (InputDebugEnabled)
			{
				InputLog("[FrameDispatch] BuildAllInputDispatchRuleConfig from json success, count={0}, path={1}", dictionary.Count, filePath, InputLogType.Info);
			}
		}
		catch (Exception arg)
		{
			InputLog("[FrameDispatch] BuildAllInputDispatchRuleConfig exception: {0}", arg, InputLogType.Error);
		}
		return dictionary;
	}

	private bool TryGetDispatchRule(EInputMapType mapType, EInputKeyType keyType, out InputDispatchRule rule)
	{
		if (!s_keyDispatchRulesLoaded)
		{
			LoadFrameDispatchRules();
		}
		if (keyType == EInputKeyType.EBack)
		{
			rule = new InputDispatchRule(EInputDispatchGroup.UI, EInputConflictPolicy.FirstOnly);
			return true;
		}
		if (s_keyDispatchRules.TryGetValue(mapType, out var value) && value.TryGetValue(keyType, out rule))
		{
			return true;
		}
		foreach (KeyValuePair<EInputMapType, Dictionary<EInputKeyType, InputDispatchRule>> s_keyDispatchRule in s_keyDispatchRules)
		{
			if (s_keyDispatchRule.Value.TryGetValue(keyType, out rule))
			{
				return true;
			}
		}
		rule = new InputDispatchRule(EInputDispatchGroup.None, EInputConflictPolicy.All);
		return false;
	}

	private bool ShouldUseFrameDispatch(EInputMapType mapType, EInputKeyType keyType)
	{
		TryGetDispatchRule(mapType, keyType, out var rule);
		if (rule.group != EInputDispatchGroup.UI)
		{
			return rule.group == EInputDispatchGroup.Control;
		}
		return true;
	}

	private void FrameDispatchOrInvokeKeyEvent(EInputMapType mapType, BufferKeyInput buffer)
	{
		if (ShouldUseFrameDispatch(mapType, buffer.type))
		{
			EnqueueFrameKeyEvent(mapType, buffer.type, buffer.isPress, buffer.isUIOperation, buffer.inputCallBack);
		}
		else
		{
			buffer.inputCallBack?.Invoke(buffer.type, buffer.isPress);
		}
	}

	private void EnqueueFrameKeyEvent(EInputMapType mapType, EInputKeyType keyType, bool isPress, bool isUIOperation, Action<EInputKeyType, bool> callback)
	{
		TryGetDispatchRule(mapType, keyType, out var rule);
		int num = m_frameKeyDispatchOrder++;
		m_pendingFrameKeyEvents.Add(new PendingKeyDispatchEvent
		{
			frame = Time.frameCount,
			order = num,
			keyType = keyType,
			isPress = isPress,
			isUIOperation = isUIOperation,
			callback = callback,
			group = rule.group,
			policy = rule.policy,
			param = rule.param
		});
		if (InputDebugEnabled)
		{
			InputLog("[FrameDispatch] enqueue key={0}, group={1}, policy={2}, param={3}, frame={4}, order={5}", keyType, rule.group, rule.policy, rule.param, Time.frameCount, num, InputLogType.Info);
		}
	}

	private bool FlushFrameKeyDispatch()
	{
		if (m_pendingFrameKeyEvents.Count == 0)
		{
			return false;
		}
		int currentFrame = Time.frameCount;
		List<PendingKeyDispatchEvent> list = new List<PendingKeyDispatchEvent>();
		List<PendingKeyDispatchEvent> list2 = new List<PendingKeyDispatchEvent>();
		for (int i = 0; i < m_pendingFrameKeyEvents.Count; i++)
		{
			PendingKeyDispatchEvent item = m_pendingFrameKeyEvents.get_Item(i);
			if (item.frame == currentFrame)
			{
				if (item.group == EInputDispatchGroup.UI)
				{
					list.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		bool flag = false;
		if (list.Count > 0)
		{
			if (list.Count == 1)
			{
				PendingKeyDispatchEvent pendingKeyDispatchEvent = list.get_Item(0);
				pendingKeyDispatchEvent.callback?.Invoke(pendingKeyDispatchEvent.keyType, pendingKeyDispatchEvent.isPress);
				flag |= !pendingKeyDispatchEvent.isUIOperation;
				if (InputDebugEnabled)
				{
					InputLog("[FrameDispatch] dispatch single UI key={0}, param={1}, order={2}", pendingKeyDispatchEvent.keyType, pendingKeyDispatchEvent.param, pendingKeyDispatchEvent.order, InputLogType.Info);
				}
			}
			else
			{
				Dictionary<int, List<PendingKeyDispatchEvent>> dictionary = new Dictionary<int, List<PendingKeyDispatchEvent>>();
				foreach (PendingKeyDispatchEvent item3 in list)
				{
					int order = item3.order;
					if (!dictionary.ContainsKey(order))
					{
						dictionary.set_Item(order, new List<PendingKeyDispatchEvent>());
					}
					dictionary.get_Item(order).Add(item3);
				}
				if (dictionary.Count == 1)
				{
					foreach (KeyValuePair<int, List<PendingKeyDispatchEvent>> item4 in dictionary)
					{
						foreach (PendingKeyDispatchEvent item5 in item4.Value)
						{
							item5.callback?.Invoke(item5.keyType, item5.isPress);
							flag |= !item5.isUIOperation;
							if (InputDebugEnabled)
							{
								InputLog("[FrameDispatch] dispatch UI param={0}, key={1}, order={2}", item5.param, item5.keyType, item5.order, InputLogType.Info);
							}
						}
					}
				}
				else
				{
					int num = -1;
					int num2 = int.MaxValue;
					foreach (KeyValuePair<int, List<PendingKeyDispatchEvent>> item6 in dictionary)
					{
						int num3 = item6.Value.Min((PendingKeyDispatchEvent e) => e.order);
						if (num3 < num2)
						{
							num2 = num3;
							num = item6.Key;
						}
					}
					if (num != -1 && dictionary.TryGetValue(num, out var value))
					{
						List<PendingKeyDispatchEvent> sameShortcutUIEvents = GetSameShortcutUIEvents(list, value);
						foreach (PendingKeyDispatchEvent item7 in sameShortcutUIEvents)
						{
							item7.callback?.Invoke(item7.keyType, item7.isPress);
							flag |= !item7.isUIOperation;
							if (InputDebugEnabled)
							{
								InputLog("[FrameDispatch] dispatch UI param={0}, key={1}, order={2}", item7.param, item7.keyType, item7.order, InputLogType.Info);
							}
						}
						if (InputDebugEnabled)
						{
							for (int num4 = 0; num4 < list.Count; num4++)
							{
								PendingKeyDispatchEvent item2 = list.get_Item(num4);
								if (!sameShortcutUIEvents.Contains(item2))
								{
									InputLog("[FrameDispatch] suppress UI key={0}, param={1}, order={2}", item2.keyType, item2.param, item2.order, InputLogType.Warning);
								}
							}
						}
					}
					else
					{
						if (InputDebugEnabled)
						{
							InputLog("[FrameDispatch] UI group selection failed, triggering all as fallback", InputLogType.Warning);
						}
						foreach (PendingKeyDispatchEvent item8 in list)
						{
							item8.callback?.Invoke(item8.keyType, item8.isPress);
							flag |= !item8.isUIOperation;
						}
					}
				}
			}
		}
		foreach (PendingKeyDispatchEvent item9 in list2)
		{
			item9.callback?.Invoke(item9.keyType, item9.isPress);
			if (InputDebugEnabled)
			{
				InputLog("[FrameDispatch] dispatch Control key={0}, order={1}", item9.keyType, item9.order, InputLogType.Info);
			}
		}
		m_pendingFrameKeyEvents.RemoveAll((PendingKeyDispatchEvent e) => e.frame == currentFrame);
		if (m_pendingFrameKeyEvents.Count == 0)
		{
			m_frameKeyDispatchOrder = 0;
		}
		return flag;
	}

	private List<PendingKeyDispatchEvent> GetSameShortcutUIEvents(List<PendingKeyDispatchEvent> uiEvents, List<PendingKeyDispatchEvent> earliestGroup)
	{
		List<PendingKeyDispatchEvent> list = new List<PendingKeyDispatchEvent>();
		EInputKeyType eInputKeyType = EInputKeyType.None;
		for (int i = 0; i < earliestGroup.Count; i++)
		{
			PendingKeyDispatchEvent item = earliestGroup.get_Item(i);
			list.Add(item);
			if (eInputKeyType == EInputKeyType.None)
			{
				eInputKeyType = GetBackCoexistTarget(item.keyType, item.isPress);
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int j = 0; j < earliestGroup.Count; j++)
		{
			HashSet<string> cachedShortcutSignatures = GetCachedShortcutSignatures(earliestGroup.get_Item(j).keyType);
			if (cachedShortcutSignatures == null)
			{
				continue;
			}
			foreach (string item3 in cachedShortcutSignatures)
			{
				hashSet.Add(item3);
			}
		}
		if (hashSet.Count == 0 && eInputKeyType == EInputKeyType.None)
		{
			return list;
		}
		for (int k = 0; k < uiEvents.Count; k++)
		{
			PendingKeyDispatchEvent item2 = uiEvents.get_Item(k);
			if (!list.Contains(item2))
			{
				if (eInputKeyType != EInputKeyType.None && item2.isPress && item2.keyType == eInputKeyType)
				{
					list.Add(item2);
				}
				else if (HasSameShortcut(item2.keyType, hashSet))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	private static EInputKeyType GetBackCoexistTarget(EInputKeyType keyType, bool isPress)
	{
		if (!isPress)
		{
			return EInputKeyType.None;
		}
		return keyType switch
		{
			EInputKeyType.EBack => EInputKeyType.EMainBack, 
			EInputKeyType.EMainBack => EInputKeyType.EBack, 
			_ => EInputKeyType.None, 
		};
	}

	private bool HasSameShortcut(EInputKeyType keyType, HashSet<string> targetShortcuts)
	{
		if (targetShortcuts == null || targetShortcuts.Count == 0)
		{
			return false;
		}
		HashSet<string> cachedShortcutSignatures = GetCachedShortcutSignatures(keyType);
		if (cachedShortcutSignatures == null || cachedShortcutSignatures.Count == 0)
		{
			return false;
		}
		foreach (string item in cachedShortcutSignatures)
		{
			if (targetShortcuts.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	private HashSet<string> GetCachedShortcutSignatures(EInputKeyType keyType)
	{
		RebuildShortcutSignCacheIfNeeded();
		if (!m_keyType2ShortcutSignCache.TryGetValue(keyType, out var value))
		{
			return null;
		}
		return value;
	}

	private void RebuildShortcutSignCacheIfNeeded()
	{
		string text = ((m_playerInput != null) ? (m_playerInput.currentControlScheme ?? string.Empty) : string.Empty);
		if (!m_shortcutCacheDirty && m_shortcutCacheScheme == text)
		{
			return;
		}
		m_keyType2ShortcutSignCache.Clear();
		m_shortcutCacheScheme = text;
		m_shortcutCacheDirty = false;
		if (m_playerInput == null || m_playerInput.actions == null)
		{
			return;
		}
		foreach (KeyValuePair<EInputKeyType, string> item in GuideConst.InputKey2ActionMap)
		{
			HashSet<string> hashSet = new HashSet<string>();
			AddKeyTypeShortcutSignatures(item.Key, hashSet);
			if (hashSet.Count > 0)
			{
				m_keyType2ShortcutSignCache.set_Item(item.Key, hashSet);
			}
		}
	}

	public static void MarkShortcutSignCacheDirty()
	{
		if (!(SingletonMono<InputManager>.p_instance == null))
		{
			SingletonMono<InputManager>.p_instance.m_shortcutCacheDirty = true;
			MarkShortcutKeyDescCacheDirty();
		}
	}

	private void AddKeyTypeShortcutSignatures(EInputKeyType keyType, HashSet<string> shortcuts)
	{
		if (shortcuts == null || m_playerInput == null || m_playerInput.actions == null || !GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
		{
			return;
		}
		InputAction inputAction = m_playerInput.actions.FindAction(value);
		if (inputAction == null)
		{
			return;
		}
		string currentControlScheme = m_playerInput.currentControlScheme;
		ReadOnlyArray<InputBinding> bindings = inputAction.bindings;
		for (int i = 0; i < bindings.Count; i++)
		{
			InputBinding inputBinding = bindings.get_Item(i);
			if (!IsBindingMatchControlScheme(inputBinding.groups, currentControlScheme))
			{
				continue;
			}
			if (inputBinding.isComposite)
			{
				List<string> list = new List<string>();
				for (int j = i + 1; j < bindings.Count && bindings.get_Item(j).isPartOfComposite; j++)
				{
					if (IsBindingMatchControlScheme(bindings.get_Item(j).groups, currentControlScheme))
					{
						string text = NormalizeBindingPath(bindings.get_Item(j).effectivePath);
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
				}
				if (list.Count > 0)
				{
					list.Sort(StringComparer.Ordinal);
					shortcuts.Add(string.Join("+", list));
				}
			}
			else if (!inputBinding.isPartOfComposite)
			{
				string text2 = NormalizeBindingPath(inputBinding.effectivePath);
				if (!string.IsNullOrEmpty(text2))
				{
					shortcuts.Add(text2);
				}
			}
		}
		ExpandDerivedButtonControlPaths(shortcuts);
	}

	private static void ExpandDerivedButtonControlPaths(HashSet<string> shortcuts)
	{
		if (shortcuts == null || shortcuts.Count == 0)
		{
			return;
		}
		string[] array = shortcuts.Where((string shortcut) => s_derivedButtonControlPaths.ContainsKey(shortcut)).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			string[] array2 = s_derivedButtonControlPaths.get_Item(array[num]);
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				shortcuts.Add(array2[num2]);
			}
		}
	}

	private static bool IsBindingMatchControlScheme(string bindingGroups, string currentScheme)
	{
		if (string.IsNullOrEmpty(currentScheme))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(bindingGroups))
		{
			return bindingGroups.Contains(currentScheme);
		}
		return true;
	}

	private static string NormalizeBindingPath(string effectivePath)
	{
		if (!string.IsNullOrEmpty(effectivePath))
		{
			return effectivePath.Trim().ToLowerInvariant();
		}
		return string.Empty;
	}

	private void ClearFrameKeyDispatch()
	{
		m_pendingFrameKeyEvents.Clear();
		m_frameKeyDispatchOrder = 0;
	}

	public static void AddUIInputEvent(UnityEvent2 unityEvent, bool isMutex)
	{
		if (SingletonMono<InputManager>.p_instance == null || !Lens.Gameplay.Modules.BigWorld.WorldProxy.GetInstance().AllModuleInited)
		{
			unityEvent.Invoke();
		}
		else if (unityEvent != null)
		{
			InputUICache.Add(new BufferUIInput(isMutex, unityEvent));
		}
		else
		{
			InputLog("UI点击事件回调传递为空，请检查具体位置", InputLogType.Error);
		}
	}

	public static void MarkShortcutKeyDescCacheDirty()
	{
		ShortcutKeyDescVersion++;
	}

	private void InitializeShortcutKeyDescCache()
	{
		m_shortcutKeyDescCache.Clear();
		m_shortcutKeyDescLookup.Clear();
		MarkShortcutKeyDescCacheDirty();
	}

	public static ShortcutKeyDescriptions GetShortcutKeyDescriptions(string actionNameOrId)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		if (inputManager == null || inputManager.m_playerInput == null)
		{
			return default;
		}
		int shortcutKeyDescVersion = ShortcutKeyDescVersion;
		InputActionAsset actions = inputManager.m_playerInput.actions;
		if (actionNameOrId != null && inputManager.m_shortcutKeyDescLookup.TryGetValue(actionNameOrId, out var value) && value.version == shortcutKeyDescVersion && (object)value.asset == actions)
		{
			return new ShortcutKeyDescriptions(value.cache);
		}
		InputAction action = GetAction(actionNameOrId);
		if (action == null)
		{
			return default;
		}
		if (!inputManager.m_shortcutKeyDescCache.TryGetValue(action, out var value2))
		{
			value2 = new ShortcutKeyDescCache(action);
			inputManager.m_shortcutKeyDescCache.Add(action, value2);
		}
		if (actionNameOrId != null)
		{
			inputManager.m_shortcutKeyDescLookup.set_Item(actionNameOrId, new ShortcutKeyDescLookup
			{
				asset = actions,
				cache = value2,
				version = shortcutKeyDescVersion
			});
		}
		return new ShortcutKeyDescriptions(value2);
	}

	private void InvalidateShortcutKeyDescriptions(object actionObject, InputActionChange change)
	{
		if (((uint)change <= 3u || change == InputActionChange.BoundControlsChanged) && !(m_playerInput == null))
		{
			InputActionAsset actions = m_playerInput.actions;
			if (actions != null && (actionObject == actions || (actionObject is InputActionMap inputActionMap && (object)inputActionMap.asset == actions) || (actionObject is InputAction { actionMap: var actionMap } && (object)actionMap?.asset == actions)))
			{
				MarkShortcutKeyDescCacheDirty();
			}
		}
	}

	public static void EnterBuildEditorFixedGamepadKey()
	{
		if (s_buildEditorFixedKeyActive)
		{
			return;
		}
		s_buildEditorFixedKeyActive = true;
		s_strippedGamepadOverrides.Clear();
		string[] array = s_buildEditorFixedActions;
		for (int i = 0; i < array.Length; i++)
		{
			List<InputAction> actions = GetActions(array[i]);
			if (actions == null)
			{
				continue;
			}
			foreach (InputAction item in actions)
			{
				for (int j = 0; j < item.bindings.Count; j++)
				{
					if (IsGamepadGroupBinding(item.bindings.get_Item(j)))
					{
						StripGamepadOverrideIfNeeded(item, j);
						StripConflictingGamepadOverrides(item, item.bindings.get_Item(j).path);
					}
				}
			}
		}
		if (s_strippedGamepadOverrides.Count > 0)
		{
			RefreshShortcutKeyCaches();
		}
	}

	public static void ExitBuildEditorFixedGamepadKey()
	{
		if (!s_buildEditorFixedKeyActive)
		{
			return;
		}
		s_buildEditorFixedKeyActive = false;
		if (s_strippedGamepadOverrides.Count == 0)
		{
			return;
		}
		foreach (StrippedGamepadOverride s_strippedGamepadOverride in s_strippedGamepadOverrides)
		{
			if (s_strippedGamepadOverride.action != null && s_strippedGamepadOverride.bindingIndex >= 0 && s_strippedGamepadOverride.bindingIndex < s_strippedGamepadOverride.action.bindings.Count)
			{
				s_strippedGamepadOverride.action.ApplyBindingOverride(s_strippedGamepadOverride.bindingIndex, s_strippedGamepadOverride.overridePath);
			}
		}
		s_strippedGamepadOverrides.Clear();
		RefreshShortcutKeyCaches();
	}

	private static void StripGamepadOverrideIfNeeded(InputAction action, int bindingIndex)
	{
		InputBinding inputBinding = action.bindings.get_Item(bindingIndex);
		if (!string.Equals(inputBinding.effectivePath, inputBinding.path, StringComparison.Ordinal))
		{
			s_strippedGamepadOverrides.Add(new StrippedGamepadOverride
			{
				action = action,
				bindingIndex = bindingIndex,
				overridePath = inputBinding.effectivePath
			});
			action.RemoveBindingOverride(bindingIndex);
		}
	}

	private static void StripConflictingGamepadOverrides(InputAction fixedAction, string fixedDefaultPath)
	{
		InputActionMap actionMap = fixedAction.actionMap;
		if (actionMap == null || string.IsNullOrEmpty(fixedDefaultPath))
		{
			return;
		}
		foreach (InputAction action in actionMap.actions)
		{
			if (action == fixedAction)
			{
				continue;
			}
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding binding = action.bindings.get_Item(i);
				if (IsGamepadGroupBinding(binding) && !string.Equals(binding.effectivePath, binding.path, StringComparison.Ordinal) && string.Equals(binding.effectivePath, fixedDefaultPath, StringComparison.OrdinalIgnoreCase))
				{
					StripGamepadOverrideIfNeeded(action, i);
				}
			}
		}
	}

	private static bool IsGamepadGroupBinding(InputBinding binding)
	{
		if (!binding.isPartOfComposite && !string.IsNullOrEmpty(binding.groups))
		{
			return binding.groups.Contains("Gamepad");
		}
		return false;
	}

	private static void RefreshShortcutKeyCaches()
	{
		MarkShortcutKeyDescCacheDirty();
		MarkShortcutSignCacheDirty();
		RefreshAction2Key();
	}

	private void OnNavigate(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.ENavigate, axis);
	}

	private void OnInteract(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EInteract, input.isPressed);
	}

	private void OnScrollWheel(InputValue input)
	{
		OnSingleAxisEvent(EInputSingleAxisType.ECommonInteractMouseScroll, input.Get<Vector2>().y);
	}

	private void OnUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EUp, input.isPressed);
	}

	private void OnDown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EDown, input.isPressed);
	}

	private void OnSubmit(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESubmit, input.isPressed);
	}

	private void OnCancel(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBack, input.isPressed);
	}

	private void OnMainMovement(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.EMainMoveMent, axis);
	}

	private void OnMainEvade(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainEvade, input.isPressed);
	}

	private void OnMainJump()
	{
		OnKeyEvent(EInputKeyType.EMainJump, isPress: true);
	}

	private void OnMainSwitchWalkMove(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSwitchWalkMove, input.isPressed);
	}

	private void OnMainInteraction(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainInteraction, input.isPressed);
	}

	private void OnMainSwitchHero1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSwitchHero1, input.isPressed);
	}

	private void OnMainSwitchHero2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSwitchHero2, input.isPressed);
	}

	private void OnMainSwitchHero3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSwitchHero3, input.isPressed);
	}

	private void OnMainSwitchHero4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSwitchHero4, input.isPressed);
	}

	private void OnMainNumber1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber1, input.isPressed);
	}

	private void OnMainNumber2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber2, input.isPressed);
	}

	private void OnMainNumber3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber3, input.isPressed);
	}

	private void OnMainNumber4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber4, input.isPressed);
	}

	private void OnMainNumber5(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber5, input.isPressed);
	}

	private void OnMainNumber6(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber6, input.isPressed);
	}

	private void OnMainNumber7(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber7, input.isPressed);
	}

	private void OnMainNumber8(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber8, input.isPressed);
	}

	private void OnMainNumber9(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumber9, input.isPressed);
	}

	private void OnMainNumberF1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumberF1, input.isPressed);
	}

	private void OnMainNumberF2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumberF2, input.isPressed);
	}

	private void OnMainNumberF3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumberF3, input.isPressed);
	}

	private void OnMainNumberF4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumberF4, input.isPressed);
	}

	private void OnMainNumberF5(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNumberF5, input.isPressed);
	}

	private void OnMainTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainTab, input.isPressed);
	}

	private void OnMainTilde(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainTilde, input.isPressed);
	}

	private void OnMainTildeNext(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainTildeNext, input.isPressed);
	}

	private void OnMainTildePrev(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainTildePrev, input.isPressed);
	}

	private void OnMainMountSlot1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainMountSlot1, input.isPressed);
	}

	private void OnMainMountSlot2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainMountSlot2, input.isPressed);
	}

	private void OnMainMountSlot3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainMountSlot3, input.isPressed);
	}

	private void OnMainMountSlot4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainMountSlot4, input.isPressed);
	}

	private void OnMainMountRoulette(InputValue input)
	{
		OnLongKeyEvent(EInputKeyType.EMainMountRoulette, input.isPressed);
	}

	private void OnMainCallMount(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainCallMount, isPress: true);
	}

	private void OnMainMountFly(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainMountFly, input.isPressed);
	}

	private void OnMainNowTask(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainNowTask, input.isPressed);
	}

	private void OnMainTalking(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainTalking, input.isPressed);
	}

	private void OnMainSocialRoulette(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSocialRoulette, input.isPressed);
	}

	private void OnMainMouseLock(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainMouseLock, input.isPressed);
	}

	private void OnMainMouseLockAlways(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainMouseLockAlways, input.isPressed);
	}

	private void OnMainAttack(InputValue input)
	{
		if (AppConfigManager.IsPcPlatformForUI || ((AppConfigManager.IsMobilePlatform || AppConfigManager.IsMobilePlatformForUI) && IsEnableGamePad))
		{
			OnKeyEvent(EInputKeyType.EMainAttack, input.isPressed);
		}
	}

	private void OnMainSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSkill, input.isPressed);
	}

	private void OnMainUltimateSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainUltimateSkill, input.isPressed);
	}

	private void OnMainPopperPartySkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPopperPartySkill, input.isPressed);
	}

	private void OnMainPetSkill(InputValue input)
	{
		if (IsEnableGamePad)
		{
			QuickItemManager quickItemMgr = AzurWorld.QuickItemMgr;
			if (quickItemMgr != null && quickItemMgr.isShowQuickItemBar)
			{
				return;
			}
		}
		if (!IsEnableGamePad && PuzzleManager.HaveCanTriggerPuzzle())
		{
			m_petSkillPressSuppressed = true;
			return;
		}
		m_petSkillPressSuppressed = false;
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			OnKeyEvent(EInputKeyType.EMainPetSkill, isPress: true);
		}
	}

	private void OnMainPetSkillWithoutBattle(InputValue input)
	{
		if (IsEnableGamePad)
		{
			QuickItemManager quickItemMgr = AzurWorld.QuickItemMgr;
			if (quickItemMgr != null && quickItemMgr.isShowQuickItemBar)
			{
				return;
			}
		}
		if (!IsEnableGamePad && PuzzleManager.HaveCanTriggerPuzzle())
		{
			m_petSkillPressSuppressed = true;
			return;
		}
		m_petSkillPressSuppressed = false;
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			OnKeyEvent(EInputKeyType.EMainPetSkillWithoutBattle, isPress: true);
		}
	}

	private void OnMainPetSkillRoulette(InputValue input)
	{
		if (input.isPressed)
		{
			m_petRouletteHoldPerformed = true;
		}
		else if (!m_petRouletteHoldPerformed)
		{
			if (m_petSkillPressSuppressed)
			{
				m_petSkillPressSuppressed = false;
				if (BattleManager.IsInBattle(EntityManager.MainPlayer))
				{
					OnKeyEvent(EInputKeyType.EMainPetSkill, isPress: true);
				}
				else
				{
					OnKeyEvent(EInputKeyType.EMainPetSkillWithoutBattle, isPress: true);
				}
			}
		}
		else
		{
			m_petRouletteHoldPerformed = false;
			m_petSkillPressSuppressed = false;
		}
		OnKeyEvent(EInputKeyType.EMainPetSkillRoulette, input.isPressed);
	}

	private void OnMainPetSkillRouletteHold(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetSkillRouletteHold, input.isPressed);
	}

	private void OnMainHideShowPet(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainHideShowPet, input.isPressed);
	}

	private void OnBattleGeneTipSwitch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBattleGeneTipSwitch, input.isPressed);
	}

	private void OnMainPetBreakSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetBreakSkill, input.isPressed);
	}

	private void OnMainMouseScroll(InputValue input)
	{
		OnSingleAxisEvent(EInputSingleAxisType.EMainMouseScroll, input.Get<Vector2>().y);
	}

	private void OnMainOpenBag(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenBag, input.isPressed);
	}

	private void OnMainOpenTeam(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenTeam, input.isPressed);
	}

	private void OnMainOpenMap(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenMap, input.isPressed);
	}

	private void OnMainOpenHero(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenHero, input.isPressed);
	}

	private void OnMainScanning(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainScanning, input.isPressed);
	}

	private void OnMainBack()
	{
		OnKeyEvent(EInputKeyType.EMainBack, isPress: true);
	}

	private void OnMainOpenHome(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenHome, input.isPressed);
	}

	private void OnMainOpenHomeBag(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenHomeBag, input.isPressed);
	}

	private void OnMainOpenTasks(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenTasks, input.isPressed);
	}

	private void OnMainOpenPet(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenPet, input.isPressed);
	}

	private void OnMainOneKeySwitch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOneKeySwitch, input.isPressed);
	}

	private void OnMainRestartGuide(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainRestartGuide, input.isPressed);
	}

	private void OnMainFlyUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainFlyUp, input.isPressed);
	}

	private void OnMainFlyFall(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainFlyFall, input.isPressed);
	}

	private void OnMainFlySprint(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainFlySprint, input.isPressed);
	}

	private void OnMainSwimSprint(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainSwimSprint, input.isPressed);
	}

	private void OnMainLockTarget(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainLockTarget, input.isPressed);
	}

	private void OnMainOpenActivity(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenActivity, input.isPressed);
	}

	private void OnMainTutorial(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainTutorial, input.isPressed);
	}

	private void OnMainOpenGameAct(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenGameAct, input.isPressed);
	}

	private void OnMainOpenEntrustTask(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenEntrustTask, input.isPressed);
	}

	private void OnMainOpenTutorial(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenTutorial, input.isPressed);
	}

	private void OnMainOpenNoviceTask(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenNoviceTask, input.isPressed);
	}

	private void OnMainTaskToMap(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ETaskToMap, input.isPressed);
	}

	private void OnMainPetGet(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetGet, input.isPressed);
	}

	private void OnMainPetCatalog(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatalog, input.isPressed);
	}

	private void OnMainJourneyShow(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainJourneyShow, input.isPressed);
	}

	private void OnMainLibraryBook(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainLibraryBook, input.isPressed);
	}

	private void OnMainAchievement(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainAchievement, input.isPressed);
	}

	private void OnMainCountermeasures(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainCountermeasures, input.isPressed);
	}

	private void OnMainShowRoulette(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainShowRoulette, input.isPressed);
	}

	private void OnMainShowRouletteEdit(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainShowRouletteEdit, input.isPressed);
	}

	private void OnMainHomeTechnology(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainHomeTechnology, input.isPressed);
	}

	private void OnMainOpenAchieve(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenAchieve, input.isPressed);
	}

	private void OnMainOpenBattlePass(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenBattlePass, input.isPressed);
	}

	private void OnMainOpenMall(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainOpenMall, input.isPressed);
	}

	private void OnMainQuickItemBar(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainQuickItemBar, input.isPressed);
	}

	private void OnMainQuickItemBarSubmit(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainQuickItemBarSubmit, input.isPressed);
	}

	private void OnMainQuickItemBarCancel(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainQuickItemBarCancel, input.isPressed);
	}

	private void OnFishingBack(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EFishingBack, input.isPressed);
	}

	private void OnFishingUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EFishingUp, input.isPressed);
	}

	private void OnFishingDown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EFishingDown, input.isPressed);
	}

	private void OnFishingLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EFishingLeft, input.isPressed);
	}

	private void OnFishingRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EFishingRight, input.isPressed);
	}

	private void OnFishingSprint(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EFishSprint, input.isPressed);
	}

	private void OnFishingOperate(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EFishOperate, input.isPressed);
	}

	private void OnHomePlayerRotate(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomePlayerEditRotate, input.isPressed);
	}

	private void OnHomePlayerRotateCCW(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomePlayerEditRotateCCW, input.isPressed);
	}

	private void OnHomePlayerContinue(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomePlayerContinue, input.isPressed);
	}

	private void OnHomePlayerLook(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomePlayerLook, input.isPressed);
	}

	private void OnHomePlayerBuilding(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomePlayerBuilding, input.isPressed);
	}

	private void OnHomeBuildingGarbage(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeBuildingGarbage, input.isPressed);
	}

	private void OnHomePlayerBag(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomePlayerBag, input.isPressed);
	}

	private void OnPageChatReturn(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageChatReturn, input.isPressed);
	}

	private void OnPageBigMapClose(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBigMapClose, input.isPressed);
	}

	private void OnPageBigMapInteract(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBigMapInteract, input.isPressed);
	}

	private void OnHomeCropMain(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeCropMain, input.isPressed);
	}

	private void OnHomeCropSub(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeCropSub, input.isPressed);
	}

	private void OnHomeCropShift(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeCropShift, input.isPressed);
	}

	private void OnTriggerPlayableInteraction(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ETriggerPlayableInteraction, input.isPressed);
	}

	private void OnExitPlayableInteraction(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EExitPlayableInteraction, input.isPressed);
	}

	private void OnTriggerPlayableInteractionAlter1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ETriggerPlayableInteractionAlter1, input.isPressed);
	}

	private void OnTriggerPlayableReset(InputValue input)
	{
		OnKeyEvent(EInputKeyType.TriggerPlayableReset, input.isPressed);
	}

	private void OnMainCollectToolChange(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainCollectToolChange, input.isPressed);
	}

	private void OnMainPetCatch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatch, input.isPressed);
	}

	private void OnMainPetStartCatch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetStartCatch, input.isPressed);
	}

	private void OnMainPetCatchLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchLeft, input.isPressed);
	}

	private void OnMainPetCatchRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchRight, input.isPressed);
	}

	private void OnMainPetCatchBall1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBall1, input.isPressed);
	}

	private void OnMainPetCatchBall2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBall2, input.isPressed);
	}

	private void OnMainPetCatchBall3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBall3, input.isPressed);
	}

	private void OnMainPetCatchBall4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBall4, input.isPressed);
	}

	private void OnMainPetCatchBall5(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBall5, input.isPressed);
	}

	private void OnMainPetCatchBall6(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBall6, input.isPressed);
	}

	private void OnMainPetCatchBallNext(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBallNext, input.isPressed);
	}

	private void OnMainPetCatchBallPrev(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchBallPrev, input.isPressed);
	}

	private void OnMainPetCatchUseBuffItem1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchUseBuffItem1, input.isPressed);
	}

	private void OnMainPetCatchUseBuffItem2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchUseBuffItem2, input.isPressed);
	}

	private void OnMainPetCatchUseBuffItem3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchUseBuffItem3, input.isPressed);
	}

	private void OnMainPetCatchUseBuffItem4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainPetCatchUseBuffItem4, input.isPressed);
	}

	private void OnCardsBar(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECardsBar, input.isPressed);
	}

	private void OnPageBagShift(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBagShift, input.isPressed);
	}

	private void OnChiyoPerformanceRotate(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.EChiyoPerformanceRotate, axis);
	}

	private void OnRotatePlateRotateLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERotatePlateRotateLeft, input.isPressed);
	}

	private void OnRotatePlateRotateRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERotatePlateRotateRight, input.isPressed);
	}

	private void OnRotatePlateChangeCircle(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERotatePlateChangeCircle, input.isPressed);
	}

	private void OnRotateJigsawPuzzle(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERotateJigsawPuzzle, input.isPressed);
	}

	private void OnClickJigsawPuzzle(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EClickJigsawPuzzle, input.isPressed);
	}

	private void OnArenaRotateCamera(InputValue input)
	{
		if (!SingletonMono<InputManager>.p_instance.m_isEnableGamePad || !SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse)
		{
			Vector2 axis = input.Get<Vector2>();
			OnAxisEvent(EInputAxisType.EArenaRotateCamera, axis);
		}
	}

	private void OnSettingChangeKey(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESettingChangeKey, input.isPressed);
	}

	private void OnSelectKiBo1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo1, input.isPressed);
	}

	private void OnSelectKiBo2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo2, input.isPressed);
	}

	private void OnSelectKiBo3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo3, input.isPressed);
	}

	private void OnSelectKiBo4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo4, input.isPressed);
	}

	private void OnSelectKiBo5(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo5, input.isPressed);
	}

	private void OnSelectKiBo6(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo6, input.isPressed);
	}

	private void OnSelectKiBo7(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo7, input.isPressed);
	}

	private void OnSelectKiBo8(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESelectKiBo8, input.isPressed);
	}

	private void OnConfirmKiBo(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EConfirmKiBo, input.isPressed);
	}

	private void OnCancelKiBo(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECancelKiBo, input.isPressed);
	}

	private void OnKiBoVersusCommonSkill1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EKiBoVersusCommonSkill1, input.isPressed);
	}

	private void OnKiBoVersusCommonSkill2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EKiBoVersusCommonSkill2, input.isPressed);
	}

	private void OnKiBoSkillInfoSwitch1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EKiBoSkillInfoSwitch1, input.isPressed);
	}

	private void OnKiBoSkillInfoSwitch2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EKiBoSkillInfoSwitch2, input.isPressed);
	}

	private void OnKiBoSkillInfoSwitch3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EKiBoSkillInfoSwitch3, input.isPressed);
	}

	private void OnKiBoSkillInfoSwitch4(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EKiBoSkillInfoSwitch4, input.isPressed);
	}

	private void OnConfirmKiBoSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EConfirmKiBoSkill, input.isPressed);
	}

	private void OnCancelKiBoSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECancelKiBoSkill, input.isPressed);
	}

	private void OnPetDuelStatistics(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPetDuelStatistics, input.isPressed);
	}

	private void OnKiBoDuelBack(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EKiBoDuelBack, input.isPressed);
	}

	private void OnSwitchBirdView(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESwitchBirdView, input.isPressed);
	}

	private void OnPopperPartyClickEsc(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPopperPartyClickEsc, input.isPressed);
	}

	private void OnPopperPartyClickEnter(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPopperPartyClickEnter, input.isPressed);
	}

	private void OnPopperPartyClickMouseLook(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPopperPartyClickMouseLook, input.isPressed);
	}

	private void OnNextBox(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ENextBox, input.isPressed);
	}

	private void OnLastBox(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ELastBox, input.isPressed);
	}

	private void OnSwitchSkillTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.SwitchSkillTip, input.isPressed);
	}

	private void OnSwitchPetTagTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.SwitchPetTagTip, input.isPressed);
	}

	private void OnSwitchSkillDetail(InputValue input)
	{
		OnKeyEvent(EInputKeyType.SwitchSkillDetail, input.isPressed);
	}

	private void OnNextPetBox(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ENextPetBox, input.isPressed);
	}

	private void OnLastPetBox(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ELastPetBox, input.isPressed);
	}

	private void OnLookPetBattleTagTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.LookPetBattleTagTip, input.isPressed);
	}

	private void OnLookBattleDuelTagTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.LookBattleDuelTagTip, input.isPressed);
	}

	private void OnLookPetSkillTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.LookPetSkillTip, input.isPressed);
	}

	private void OnSwitchPetSkillDetail(InputValue input)
	{
		OnKeyEvent(EInputKeyType.SwitchPetSkillDetail, input.isPressed);
	}

	private void OnMainLeftMsgKeyI(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ELeftMsgKeyI, input.isPressed);
	}

	private void OnMainLeftMsgKeyY(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EleftMsgKeyY, input.isPressed);
	}

	private void OnMainLeftMsgKeyN(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EleftMsgKeyN, input.isPressed);
	}

	private void OnMainLeftMsgKeyP(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EleftMsgKeyP, input.isPressed);
	}

	private void OnMainTopMsgKeyK(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ETopMsgKeyK, input.isPressed);
	}

	private void OnDialogSelectConfirm(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EDialogSelectConfirm, input.isPressed);
	}

	private void OnDialogSelectConfirmSpace(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EDialogSelectConfirmSpace, input.isPressed);
	}

	private void OnDialogConfirmKeyF(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EDialogConfirmKeyF, input.isPressed);
	}

	private void OnDailogConfirmMouseLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EDialogConfirmMouseLeft, input.isPressed);
	}

	private void OnInputFocus(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EInputField, input.isPressed);
	}

	private void OnShowPetSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EShowPetSkill, input.isPressed);
	}

	private void OnShowPetFactor(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EShowPetFactor, input.isPressed);
	}

	private void OnMultiChat(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMultiChat, input.isPressed);
	}

	private void OnMainProductQuick(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainProductQuick, input.isPressed);
	}

	private void OnPageHomeCenter(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCenter, input.isPressed);
	}

	private void OnHomeEnterPlowMode(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeEnterPlowMode, input.isPressed);
	}

	private void OnHomeEditorPlace(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeEditorPlace, input.isPressed);
	}

	private void OnHomeEditorReturn(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeEditorReturn, input.isPressed);
	}

	private void OnHomeEditorFarmlandEffectTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeEditorFarmlandEffectTip, input.isPressed);
	}

	private void OnPageHomeBagTilde(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeBagTilde, input.isPressed);
	}

	private void OnHomeEditorToggleAdsorb(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeEditorToggleAdsorb, input.isPressed);
	}

	private void OnPageHomeExchangeSellShift(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeExchangeSellShift, input.isPressed);
	}

	private void OnPageHomeExchangeSellCtrl(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeExchangeSellCtrl, input.isPressed);
	}

	private void OnCancelSwapSummon(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECancelSwapSummon, input.isPressed);
	}

	private void OnNestSwapSummon1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ENestSwapSummon1, input.isPressed);
	}

	private void OnNestSwapSummon2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ENestSwapSummon2, input.isPressed);
	}

	private void OnNestSwapSummon3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ENestSwapSummon3, input.isPressed);
	}

	private void OnCloseGuideInfoWindow()
	{
		OnKeyEvent(EInputKeyType.ECloseGuideInfoWindow, isPress: true);
	}

	private void OnShowPreviousGuideInfo()
	{
		OnKeyEvent(EInputKeyType.EShowPreviousGuideInfo, isPress: true);
	}

	private void OnShowNextGuideInfo()
	{
		OnKeyEvent(EInputKeyType.EShowNextGuideInfo, isPress: true);
	}

	private void OnMainOpenGacha()
	{
		OnKeyEvent(EInputKeyType.EMainOpenGacha, isPress: true);
	}

	private void OnMainMenuNumberF1()
	{
		OnKeyEvent(EInputKeyType.EMainMenuNumberF1, isPress: true);
	}

	private void OnMainMenuNumberF2()
	{
		OnKeyEvent(EInputKeyType.EMainMenuNumberF2, isPress: true);
	}

	private void OnMainMenuNumberF3()
	{
		OnKeyEvent(EInputKeyType.EMainMenuNumberF3, isPress: true);
	}

	private void OnMainMenuNumberF4()
	{
		OnKeyEvent(EInputKeyType.EMainMenuNumberF4, isPress: true);
	}

	private void OnMainMenuNumberF5()
	{
		OnKeyEvent(EInputKeyType.EMainMenuNumberF5, isPress: true);
	}

	private void OnMainMenuBagBtn()
	{
		OnKeyEvent(EInputKeyType.EMainMenuBagBtn, isPress: true);
	}

	private void OnMainMenuFormationBtn()
	{
		OnKeyEvent(EInputKeyType.EMainMenuFormationBtn, isPress: true);
	}

	private void OnMainMenuPetBtn()
	{
		OnKeyEvent(EInputKeyType.EMainMenuPetBtn, isPress: true);
	}

	private void OnMainMenuHeroBtn()
	{
		OnKeyEvent(EInputKeyType.EMainMenuHeroBtn, isPress: true);
	}

	private void OnSkyBattleMovement(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.EMainMoveMent, axis);
	}

	private void OnSkyBattleAttack(InputValue input)
	{
	}

	private void OnSkyBattleStoreAttack(InputValue input)
	{
	}

	private void OnSkyBattleRushSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageSkyBattleRushSkill, input.isPressed);
	}

	private void OnSkyBattleRollSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageSkyBattleRollSkill, input.isPressed);
	}

	private void OnRotateJadeRestoreRotateLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERotateJadeRestoreRotateLeft, input.isPressed);
	}

	private void OnRotateJadeRestoreRotateRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERotateJadeRestoreRotateRight, input.isPressed);
	}

	private void OnMidiShootLast(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMidiShootLast, input.isPressed);
	}

	private void OnMidiShootNext(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMidiShootNext, input.isPressed);
	}

	private void OnMidiShootAttack(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMidiShootAttack, input.isPressed);
	}

	private void OnMainCoolRunningSkill(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageCoolRunningSkill, input.isPressed);
	}

	private void OnChallengeReset(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EChallengeReset, input.isPressed);
	}

	private void OnMainKiboCatchShoot(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainKiboCatchShoot, input.isPressed);
	}

	private void OnMainKiboCatchAim(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainKiboCatchAim, input.isPressed);
	}

	private void OnRealTimePetCatchSwitchLensPrev(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERealTimePetCatchSwitchLensPrev, input.isPressed);
	}

	private void OnRealTimePetCatchSwitchLensNext(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERealTimePetCatchSwitchLensNext, input.isPressed);
	}

	private void OnRealTimePetCatchUseLens(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ERealTimePetCatchUseLens, input.isPressed);
	}

	private void OnRealTimeCatchBack()
	{
		OnKeyEvent(EInputKeyType.ERealTimeCatchBack, isPress: true);
	}

	private void OnMusicGameKeyInputLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMusicGameKeyInputLeft, input.isPressed);
	}

	private void OnMusicGameKeyInputRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMusicGameKeyInputRight, input.isPressed);
	}

	private void OnMainSwitchLockTarget(InputValue input)
	{
		Vector2 vector = input.Get<Vector2>();
		float num = Mathf.Abs(vector.x);
		if (num <= 0.2f)
		{
			m_switchLockTargetDirection = 0;
		}
		else if (!(num < 0.5f))
		{
			int num2 = ((vector.x > 0f) ? 1 : (-1));
			if (m_switchLockTargetDirection != num2)
			{
				m_switchLockTargetDirection = num2;
				OnSingleAxisEvent(EInputSingleAxisType.EMainSwitchLockTarget, vector.x);
			}
		}
	}

	private void OnPageGachaGiftLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageGachaGiftLeft, input.isPressed);
	}

	private void OnPageGachaGiftRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageGachaGiftRight, input.isPressed);
	}

	private void OnMainAutoBattle(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainAutoBattle, input.isPressed);
	}

	private void OnMainAutoBattleSetting(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainAutoBattleSetting, input.isPressed);
	}

	private void OnSkillCancel(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ESkillCancel, input.isPressed);
	}

	public static bool TryGetActionName(EInputKeyType keyType, out string actionName)
	{
		return InputKey2ActionMap.TryGetValue(keyType, out actionName);
	}

	public static bool TryGetActionName(EInputAxisType keyType, out string actionName)
	{
		return InputAxisKey2ActionMap.TryGetValue(keyType, out actionName);
	}

	public static bool TryGetActionName(EInputSingleAxisType keyType, out string actionName)
	{
		return InputSingleAxisKey2ActionMap.TryGetValue(keyType, out actionName);
	}

	public static bool TryGetKeyType(string actionName, out EInputKeyType keyType)
	{
		keyType = EInputKeyType.None;
		if (!string.IsNullOrEmpty(actionName))
		{
			return Action2InputKeyMap.TryGetValue(actionName, out keyType);
		}
		return false;
	}

	public static bool TryGetAxisType(string actionName, out EInputAxisType keyType)
	{
		keyType = EInputAxisType.None;
		if (!string.IsNullOrEmpty(actionName))
		{
			return Action2InputAxisMap.TryGetValue(actionName, out keyType);
		}
		return false;
	}

	public static bool TryGetSingleAxisType(string actionName, out EInputSingleAxisType keyType)
	{
		keyType = EInputSingleAxisType.None;
		if (!string.IsNullOrEmpty(actionName))
		{
			return Action2InputSingleAxisMap.TryGetValue(actionName, out keyType);
		}
		return false;
	}

	private static bool TryGetCurrentConsoleGamepad(out Gamepad gamepad)
	{
		gamepad = null;
		if (!IsEnableGamePad)
		{
			return false;
		}
		if (GetCurrentDevice(includeVirtualMouse: false) is Gamepad gamepad2)
		{
			gamepad = gamepad2;
			return true;
		}
		return false;
	}

	private static bool IsDualSenseGamepad(Gamepad gamepad)
	{
		if (gamepad == null)
		{
			return false;
		}
		if (gamepad is DualSenseGamepadHID)
		{
			return true;
		}
		string source = gamepad.layout ?? string.Empty;
		string source2 = gamepad.description.product ?? string.Empty;
		if (!ContainsIgnoreCase(source, "DualSense"))
		{
			return ContainsIgnoreCase(source2, "DualSense");
		}
		return true;
	}

	private static bool TryResolveConsoleGamepadDeviceType(Gamepad gamepad, out EInputDeviceType deviceType)
	{
		deviceType = EInputDeviceType.PS4;
		if (gamepad == null)
		{
			return false;
		}
		if (IsDualSenseGamepad(gamepad))
		{
			deviceType = EInputDeviceType.PS5;
			return true;
		}
		if (gamepad is DualShockGamepad)
		{
			deviceType = EInputDeviceType.PS4;
			return true;
		}
		string source = gamepad.layout ?? string.Empty;
		string source2 = gamepad.description.product ?? string.Empty;
		string source3 = gamepad.description.manufacturer ?? string.Empty;
		if (ContainsIgnoreCase(source, "DualShock") || ContainsIgnoreCase(source2, "DualShock") || ContainsIgnoreCase(source, "PS4") || ContainsIgnoreCase(source2, "PS4"))
		{
			deviceType = EInputDeviceType.PS4;
			return true;
		}
		if (ContainsIgnoreCase(source, "Switch") || ContainsIgnoreCase(source2, "Switch") || ContainsIgnoreCase(source, "Nintendo") || ContainsIgnoreCase(source3, "Nintendo"))
		{
			deviceType = EInputDeviceType.Switch;
			return true;
		}
		if (ContainsIgnoreCase(source, "XInput") || ContainsIgnoreCase(source, "Xbox") || ContainsIgnoreCase(source2, "Xbox") || ContainsIgnoreCase(source3, "Microsoft"))
		{
			deviceType = EInputDeviceType.XBox;
			return true;
		}
		return false;
	}

	private static bool ContainsIgnoreCase(string source, string value)
	{
		if (!string.IsNullOrEmpty(source))
		{
			return source.Contains(value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool IsCurrentInputDevice(EInputDeviceType deviceType)
	{
		if (deviceType == EInputDeviceType.KeyBoard)
		{
			return !IsEnableGamePad;
		}
		if (!TryGetCurrentConsoleGamepad(out var gamepad))
		{
			return false;
		}
		if (TryResolveConsoleGamepadDeviceType(gamepad, out var deviceType2))
		{
			return deviceType2 == deviceType;
		}
		return false;
	}

	public static void ForbidInputActionsByGroup(bool forbid, int groupId)
	{
		if (forbid)
		{
			if (m_InputKetLimit == null)
			{
				m_InputKetLimit = new Dictionary<EInputKeyType, string>();
			}
			List<string> actionKeysByGrounpId = TDDungeonInputLimitSetTable.GetActionKeysByGrounpId(groupId);
			if (actionKeysByGrounpId == null)
			{
				InputLog("未找到需要屏蔽的输入组 group: {0}", groupId, InputLogType.Error);
				return;
			}
			foreach (string item in actionKeysByGrounpId)
			{
				m_InputKetLimit.TryAdd(GuideConst.Action2InputKeyMap.get_Item(item), null);
			}
			m_hasDungeonInputLimit = true;
		}
		else
		{
			m_hasDungeonInputLimit = false;
			m_InputKetLimit?.Clear();
		}
	}

	public static void ForbidInputActionsById(bool forbid, string noticeKey = null, params int[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		if (forbid)
		{
			if (m_InputKetLimit == null)
			{
				m_InputKetLimit = new Dictionary<EInputKeyType, string>();
			}
			int[] array = ids;
			for (int i = 0; i < array.Length; i++)
			{
				if (TryGetInputKeyById(array[i], out var inputKey))
				{
					m_InputKetLimit.TryAdd(inputKey, noticeKey);
				}
			}
			m_hasDungeonInputLimit = true;
		}
		else if (m_InputKetLimit != null)
		{
			int[] array = ids;
			for (int i = 0; i < array.Length; i++)
			{
				if (TryGetInputKeyById(array[i], out var inputKey2))
				{
					m_InputKetLimit.Remove(inputKey2);
				}
			}
			m_hasDungeonInputLimit = m_InputKetLimit.Count > 0;
		}
		else
		{
			m_hasDungeonInputLimit = false;
		}
	}

	private static bool TryGetInputKeyById(int id, out EInputKeyType inputKey)
	{
		inputKey = EInputKeyType.None;
		string actionKeyById = TDDungeonInputLimitSetTable.GetActionKeyById(id);
		if (string.IsNullOrEmpty(actionKeyById))
		{
			InputLog("未找到需要屏蔽的输入 id: {0}", id, InputLogType.Error);
			return false;
		}
		if (!GuideConst.Action2InputKeyMap.TryGetValue(actionKeyById, out inputKey))
		{
			InputLog("未找到action对应的输入 action: {0}, id: {1}", actionKeyById, id, InputLogType.Error);
			return false;
		}
		return true;
	}

	public static bool IsSwitchHeroInFobid(int pos)
	{
		return pos switch
		{
			0 => IsInDungeonFlowLimit(EInputKeyType.EMainSwitchHero1), 
			1 => IsInDungeonFlowLimit(EInputKeyType.EMainSwitchHero2), 
			2 => IsInDungeonFlowLimit(EInputKeyType.EMainSwitchHero3), 
			_ => false, 
		};
	}

	private static bool IsInDungeonFlowLimit(EInputKeyType type)
	{
		if (!m_hasDungeonInputLimit)
		{
			return false;
		}
		if (!m_InputKetLimit.TryGetValue(type, out var value))
		{
			return false;
		}
		string noticeByActionKey = TDDungeonInputLimitSetTable.GetNoticeByActionKey(GuideConst.InputKey2ActionMap.get_Item(type));
		if (string.IsNullOrEmpty(value))
		{
			value = noticeByActionKey;
		}
		string value2 = TDWordsTable.GetValue(value);
		if (string.IsNullOrEmpty(value2) && value != noticeByActionKey)
		{
			value2 = TDWordsTable.GetValue(noticeByActionKey);
		}
		AzurWorld.FlymsgManager.ShowNormalMsg(value2);
		return true;
	}

	private static InputActionMap GetOrCacheGamepadUIMap()
	{
		if (!(SingletonMono<InputManager>.p_instance?.m_playerInput))
		{
			return null;
		}
		InputActionAsset actions = SingletonMono<InputManager>.p_instance.m_playerInput.actions;
		if (actions == null)
		{
			return null;
		}
		InputActionMap inputActionMap = s_gamepadUIMap;
		if (inputActionMap == null || inputActionMap.asset == null || (object)inputActionMap.asset != actions || s_gamepadUIActionsByPrefix == null)
		{
			inputActionMap = (s_gamepadUIMap = actions.FindActionMap("GamepadUI"));
			if (inputActionMap != null)
			{
				BuildGamepadUIActionDictionary(inputActionMap);
			}
		}
		return inputActionMap;
	}

	public static void ClearGamepadUICache()
	{
		if (s_gamepadUIMap != null || s_gamepadUIActionsByPrefix != null)
		{
			s_gamepadUIMap = null;
			s_gamepadUIActionsByPrefix = null;
			InputLog("GamepadUI ActionMap缓存已清空", InputLogType.Info);
		}
	}

	public static void SetForbidGamepadUI(bool isForbid)
	{
		if (SingletonMono<InputManager>.p_instance == null)
		{
			InputLog("手柄输入p_instance为空 isForbid:{0}", isForbid.ToString(), InputLogType.Error);
			return;
		}
		if (s_isGamepadUIForbid == isForbid)
		{
			InputLog("手柄输入 s_isGamepadUIForbid:{0} isForbid:{1}", s_isGamepadUIForbid.ToString(), isForbid.ToString(), InputLogType.Error);
			return;
		}
		s_isGamepadUIForbid = isForbid;
		InputActionMap orCacheGamepadUIMap = GetOrCacheGamepadUIMap();
		if (orCacheGamepadUIMap == null)
		{
			InputLog("手柄输入gamepadMap为空 isForbid:{0}", isForbid.ToString(), InputLogType.Error);
			return;
		}
		InputLog("手柄输入isForbid:{0}", isForbid.ToString(), InputLogType.Info);
		if (isForbid)
		{
			if (orCacheGamepadUIMap.enabled)
			{
				orCacheGamepadUIMap.Disable();
			}
			s_virtualMouseEnabledBeforeForbid = SingletonMono<InputManager>.p_instance.m_isEnableVirtualMouse;
			SetVirtualCursorVisible(isEnable: false);
			if (s_virtualMouseEnabledBeforeForbid)
			{
				SetVirtualMouseEnable(isEnable: false);
			}
			return;
		}
		if (!orCacheGamepadUIMap.enabled)
		{
			orCacheGamepadUIMap.Enable();
		}
		string currentInputMapName = GetCurrentInputMapName();
		if (!string.IsNullOrEmpty(currentInputMapName))
		{
			SetGamepadUIInputMap(currentInputMapName, isEnable: true);
		}
		if (s_virtualMouseEnabledBeforeForbid)
		{
			SetVirtualMouseEnable(isEnable: true);
		}
	}

	private void RegisterSdkBlockInput()
	{
		MJSDKManager.AddListener(EMJSDKType.BlockInput, OnSdkBlockInput);
		if (MJSDKManager.IsBlockInput && !s_isGamepadUIForbid)
		{
			SetForbidGamepadUI(isForbid: true);
		}
	}

	private void UnregisterSdkBlockInput()
	{
		MJSDKManager.RemoveListener(EMJSDKType.BlockInput, OnSdkBlockInput);
	}

	private void OnSdkBlockInput(MJSDKData data)
	{
		if (data is MJSDKBlockInputData mJSDKBlockInputData)
		{
			SetForbidGamepadUI(mJSDKBlockInputData.Block);
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (Application.isPlaying)
		{
			OnMouseControlFocusChanged(hasFocus);
		}
	}

	public static void SetGamepadUIInputMap(string inputMapName, bool isEnable)
	{
		if (!SingletonMono<InputManager>.p_instance.m_playerInput || SingletonMono<InputManager>.p_instance.m_highLevelControlEnabled || (isEnable && s_isGamepadUIForbid) || GetOrCacheGamepadUIMap() == null)
		{
			return;
		}
		EnableActionsByPrefix("Common_");
		EnableActionsByPrefix("GamepadUI_");
		string key = $"{inputMapName}_";
		if (!s_gamepadUIActionsByPrefix.TryGetValue(key, out var value))
		{
			return;
		}
		if (isEnable)
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i).Enable();
			}
		}
		else
		{
			for (int j = 0; j < value.Count; j++)
			{
				value.get_Item(j).Disable();
			}
		}
	}

	private static void BuildGamepadUIActionDictionary(InputActionMap gamepadMap)
	{
		Dictionary<string, List<InputAction>> dictionary = new Dictionary<string, List<InputAction>>(StringComparer.OrdinalIgnoreCase);
		ReadOnlyArray<InputAction> actions = gamepadMap.actions;
		int count = actions.Count;
		for (int i = 0; i < count; i++)
		{
			InputAction inputAction = actions.get_Item(i);
			ReadOnlySpan<char> readOnlySpan = inputAction.name;
			int num = readOnlySpan.IndexOf('_');
			if (num >= 0)
			{
				ReadOnlySpan<char> readOnlySpan2 = readOnlySpan;
				string key = readOnlySpan2.Slice(0, num + 1).ToString();
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new List<InputAction>();
					dictionary.set_Item(key, value);
				}
				value.Add(inputAction);
			}
		}
		s_gamepadUIActionsByPrefix = dictionary;
	}

	private static void EnableActionsByPrefix(string prefix)
	{
		if (!s_gamepadUIActionsByPrefix.TryGetValue(prefix, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			InputAction inputAction = value.get_Item(i);
			if (!inputAction.enabled)
			{
				inputAction.Enable();
			}
		}
	}

	public static void InitializeVirtualCursor()
	{
		if (SingletonMono<InputManager>.p_instance.m_virtualMouseInput == null)
		{
			Transform transform = GameObject.Find("[UI Root]").transform.Find("VirtualCursor");
			if (transform != null)
			{
				UnityEngine.Object.DontDestroyOnLoad(transform.gameObject);
				SingletonMono<InputManager>.p_instance.m_virtualMouseInput = transform.GetComponent<VirtualMouseInput>();
				transform.gameObject.layer = LayerMask.NameToLayer("UI_TopLayer");
			}
		}
		SetupVirtualCursorClickListener();
	}

	private static void SetupVirtualCursorClickListener()
	{
		if (!(SingletonMono<InputManager>.p_instance?.m_virtualMouseInput == null) && !s_virtualCursorClickListenerRegistered)
		{
			InputAction action = SingletonMono<InputManager>.p_instance.m_virtualMouseInput.leftButtonAction.action;
			if (action != null)
			{
				action.started += OnVirtualCursorLeftButtonStarted;
				s_virtualCursorClickListenerRegistered = true;
			}
		}
	}

	private static void OnVirtualCursorLeftButtonStarted(InputAction.CallbackContext context)
	{
		if (!context.control.IsPressed() || !IsEnableGamePad || !IsEnableVirtualMouse || SingletonMono<InputManager>.p_instance?.m_virtualMouseInput?.virtualMouse == null)
		{
			return;
		}
		Vector2 vector = SingletonMono<InputManager>.p_instance.m_virtualMouseInput.virtualMouse.position.ReadValue();
		if (!ScreenTouch.IsScreenPositionOverUI(vector))
		{
			if (s_virtualCursorClickGesture == null)
			{
				s_virtualCursorClickGesture = new Gesture();
			}
			s_virtualCursorClickGesture.fingerId = -1;
			s_virtualCursorClickGesture.position = vector;
			s_virtualCursorClickGesture.startPosition = vector;
			s_virtualCursorClickGesture.eventType = ETouchEvent.On_Click;
			s_virtualCursorClickGesture.isOverUI = false;
			On_VirtualCursorClick?.Invoke(s_virtualCursorClickGesture);
		}
	}

	private void OnCommon_PrevTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonPrevTab, input.isPressed);
	}

	private void OnCommon_NextTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonNextTab, input.isPressed);
	}

	private void OnCommon_Confirm(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonConfirm, input.isPressed);
	}

	private void OnCommon_Cancel(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonCancel, input.isPressed);
	}

	private void OnCommon_ShowItemDetail(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonShowItemDetail, input.isPressed);
	}

	private void OnCommon_Search(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonSearch, input.isPressed);
	}

	private void OnCommon_LStickMove(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.ECommonLStickMove, axis);
	}

	private void OnCommon_ScrollText(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.ECommonScrollText, axis);
	}

	private void OnCommon_RStickMove(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.ECommonRStickMove, axis);
	}

	private void OnPageBag_UseItem(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBagUseItem, input.isPressed);
	}

	private void OnPageMainMenu_NavLeftTop(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuNavLeftTop, input.isPressed);
	}

	private void OnPageMainMenu_NavRightTop(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuNavRightTop, input.isPressed);
	}

	private void OnPageMainMenu_Change(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuChange, input.isPressed);
	}

	private void OnPageMainMenu_Eyes(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuEyes, input.isPressed);
	}

	private void OnPageMainMenu_Shop(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuShop, input.isPressed);
	}

	private void OnPageMainMenu_Adventure(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuAdventure, input.isPressed);
	}

	private void OnPageMainMenu_Banner(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuBanner, input.isPressed);
	}

	private void OnPageMainMenu_ExitGame(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMainMenuExitGame, input.isPressed);
	}

	private void OnBigMapInput_ZoomIn(InputValue input)
	{
		OnSingleAxisEvent(EInputSingleAxisType.EBigMapInputZoomIn, input.Get<float>());
	}

	private void OnBigMapInput_ZoomOut(InputValue input)
	{
		OnSingleAxisEvent(EInputSingleAxisType.EBigMapInputZoomOut, input.Get<float>());
	}

	private void OnGamepadUI_R2_Axis(InputValue input)
	{
		OnSingleAxisEvent(EInputSingleAxisType.EGamepadUI_R2_Axis, input.Get<float>());
	}

	private void OnGamepadUI_L2_Axis(InputValue input)
	{
		OnSingleAxisEvent(EInputSingleAxisType.EGamepadUI_L2_Axis, input.Get<float>());
	}

	private void OnModuleLogin_ShowAgeNotice(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleLogin_ShowAgeNotice, input.isPressed);
	}

	private void OnPagePlayerEditInput_RotateCCW(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomePlayerEditRotateCCW, input.isPressed);
	}

	private void OnPageHomeCropEditor_ToggleAdsorb(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeEditorToggleAdsorb, input.isPressed);
	}

	private void OnUI_ItemBarPrevPage(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EItemBarPrevPage, input.isPressed);
	}

	private void OnUI_ItemBarNextPage(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EItemBarNextPage, input.isPressed);
	}

	private void OnUI_ItemBarPrevItem(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EItemBarPrevItem, input.isPressed);
	}

	private void OnUI_ItemBarNextItem(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EItemBarNextItem, input.isPressed);
	}

	private void OnBigMapInput_Explore(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBigMapInputExplore, input.isPressed);
	}

	private void OnBigMapInput_WorldMap(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBigMapInputWorldMap, input.isPressed);
	}

	private void OnBigMapInput_MapLevel(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBigMapInputMapLevel, input.isPressed);
	}

	private void OnBigMapInput_ReturnToPlayer(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBigMapInputReturnToPlayer, input.isPressed);
	}

	private void OnBigMapInput_Filter(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBigMapInputFilter, input.isPressed);
	}

	private void OnBigMapInput_Collection(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBigMapInputCollection, input.isPressed);
	}

	private void OnBigMapInput_CancelCollection(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EBigMapInputCancelCollection, input.isPressed);
	}

	private void OnModuleMapCommonInfo_Teleport(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleMapCommonInfoTeleport, input.isPressed);
	}

	private void OnModuleMapCommonInfo_Trace(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleMapCommonInfoTrace, input.isPressed);
	}

	private void OnPageChallengeMain_Restart(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageChallengeMainRestart, input.isPressed);
	}

	private void OnMainInput_LeaveHome(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainInput_LeaveHome, input.isPressed);
	}

	private void OnPageBattlePetCatch_LongPressQuit(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBattlePetCatchLongPressQuit, input.isPressed);
	}

	private void OnPageBattlePetCatch_PrevCard(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBattlePetCatchPrevCard, input.isPressed);
	}

	private void OnPageBattlePetCatch_NextCard(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBattlePetCatchNextCard, input.isPressed);
	}

	private void OnPageBattlePetCatch_PrevCardTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBattlePetCatchPrevCardTab, input.isPressed);
	}

	private void OnPageBattlePetCatch_NextCardTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageBattlePetCatchNextCardTab, input.isPressed);
	}

	private void OnPageMOD_SelectLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPlayerCreationSelectLeft, input.isPressed);
	}

	private void OnPageMOD_SelectRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPlayerCreationSelectRight, input.isPressed);
	}

	private void OnPageMOD_RandomName(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPlayerCreationRandomName, input.isPressed);
	}

	private void OnPageMOD_EnterName(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPlayerCreationEnterName, input.isPressed);
	}

	private void OnPageMOD_Return(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPlayerCreationReturn, input.isPressed);
	}

	private void OnPageMOD_Confirm(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPlayerCreationConfirm, input.isPressed);
	}

	private void OnMainInput_FocusTaskHUD(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainInputFocusTaskHUD, input.isPressed);
	}

	private void OnPageDialogue_HideUI(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageDialogueHideUI, input.isPressed);
	}

	private void OnPageDialogue_Review(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageDialogueReview, input.isPressed);
	}

	private void OnPageDialogue_AutoPlay(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageDialogueAutoPlay, input.isPressed);
	}

	private void OnPageDialogue_Skip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageDialogueSkip, input.isPressed);
	}

	private void OnPageDialogue_SwitchSpeed(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageDialogueSwitchSpeed, input.isPressed);
	}

	private void OnCommon_InteractConfirm(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonInteractConfirm, input.isPressed);
	}

	private void OnPageDialogue_Continue(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageDialogueContinue, input.isPressed);
	}

	private void OnPageCommonTip_ToggleShowOption(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageCommonTipToggleShowOption, input.isPressed);
	}

	private void OnCommon_InteractUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonInteractUp, input.isPressed);
	}

	private void OnCommon_InteractDown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonInteractDown, input.isPressed);
	}

	private void OnPageCommonTip_ShowItemDetail(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageCommonTipShowItemDetail, input.isPressed);
	}

	private void OnPageWildCollectionBuildingInfo_Unlock(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWildCollectionBuildingInfoUnlock, input.isPressed);
	}

	private void OnPageWildCollectionBuildingInfo_NavCost(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWildCollectionBuildingInfoNavCost, input.isPressed);
	}

	private void OnPageWildCollectionBuildingInfo_ToggleTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWildCollectionBuildingInfoToggleTip, input.isPressed);
	}

	private void OnUI_QuickProductStart(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EQuickProductStart, input.isPressed);
	}

	private void OnUI_QuickProductMaterialList(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EQuickProductMaterialList, input.isPressed);
	}

	private void OnUI_QuickProductAddWishlist(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EQuickProductAddWishlist, input.isPressed);
	}

	private void OnUI_QuickProductOpenWishlist(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EQuickProductOpenWishlist, input.isPressed);
	}

	private void OnUI_PageProductFocusProductQueue(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageProductFocusProductQueue, input.isPressed);
	}

	private void OnUI_PageProductKiboManage(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageProductKiboManage, input.isPressed);
	}

	private void OnUI_ModuleStationInfoKiboAdd(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleStationInfoKiboAdd, input.isPressed);
	}

	private void OnUI_ModuleStationInfoKiboSwitch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleStationInfoKiboSwitch, input.isPressed);
	}

	private void OnUI_ModuleSelectNumDec(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleSelectNumDec, input.isPressed);
	}

	private void OnUI_ModuleSelectNumInc(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleSelectNumInc, input.isPressed);
	}

	private void OnUI_ModuleSelectNumMin(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleSelectNumMin, input.isPressed);
	}

	private void OnUI_ModuleSelectNumMax(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleSelectNumMax, input.isPressed);
	}

	private void OnMainInput_ControllerQuickRoulette(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EMainInputControllerQuickRoulette, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_ButtonEast(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteButtonEast, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_ButtonSouth(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteButtonSouth, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_ButtonWest(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteButtonWest, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_ButtonNorth(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteButtonNorth, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_DpadRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteDpadRight, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_DpadDown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteDpadDown, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_DpadLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteDpadLeft, input.isPressed);
	}

	private void OnPageControllerQuickRoulette_DpadUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerQuickRouletteDpadUp, input.isPressed);
	}

	private void OnPageControllerRouletteSwitcher_Switch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerRouletteSwitcherSwitch, input.isPressed);
	}

	private void OnPageControllerRouletteSwitcher_Edit(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerRouletteSwitcherEdit, input.isPressed);
	}

	private void OnPageControllerRouletteSwitcher_Leave(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageControllerRouletteSwitcherLeave, input.isPressed);
	}

	private void OnPageSocialEditRoulette_UnloadAll(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageSocialEditRouletteUnloadAll, input.isPressed);
	}

	private void OnPageSocialEditRoulette_PrevTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageSocialEditRoulettePrevTab, input.isPressed);
	}

	private void OnPageSocialEditRoulette_NextTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageSocialEditRouletteNextTab, input.isPressed);
	}

	private void OnPageMountEditRoulette_NavFilterBar(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMountEditRouletteNavFilterBar, input.isPressed);
	}

	private void OnPageMountEditRoulette_PrevTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMountEditRoulettePrevTab, input.isPressed);
	}

	private void OnPageMountEditRoulette_NextTab(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMountEditRouletteNextTab, input.isPressed);
	}

	private void OnPageHomeCenterNew_OnClickGet(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCenterNewOnClickGet, input.isPressed);
	}

	private void OnPageHomeCenterNew_OpenManage(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCenterNewOpenManage, input.isPressed);
	}

	private void OnPageHomeRanchNew_OpenPastureManager(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeRanchNewOpenPastureManager, input.isPressed);
	}

	private void OnPageHomeRanchNew_OneClickGet(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeRanchNewOneClickGet, input.isPressed);
	}

	private void OnPageHomeRanchNew_LevelUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeRanchNewLevelUp, input.isPressed);
	}

	private void OnPageHomeRanchNew_StationKibo(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeRanchNewStationKibo, input.isPressed);
	}

	private void OnPageHomeRanchNew_SwitchKibo(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeRanchNewSwitchKibo, input.isPressed);
	}

	private void OnPageStation_Dispatch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageStationDispatch, input.isPressed);
	}

	private void OnPageStation_ToggleCancelHomeDispatch(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageStationToggleCancelHomeDispatch, input.isPressed);
	}

	private void OnPageStation_ShowTips(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageStationShowTips, input.isPressed);
	}

	private void OnPageStation_OpenManage(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageStationOpenManage, input.isPressed);
	}

	private void OnPageHomePastureManage_PrevArea(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomePastureManagePrevArea, input.isPressed);
	}

	private void OnPageHomePastureManage_NextArea(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomePastureManageNextArea, input.isPressed);
	}

	private void OnPageHomePastureManage_NavRewardArea(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomePastureManageNavRewardArea, input.isPressed);
	}

	private void OnPageHomeLaborManage_Filter(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeLaborManageFilter, input.isPressed);
	}

	private void OnPageMultiplySortFilter_Reset(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMultiplySortFilterReset, input.isPressed);
	}

	private void OnPageMultiplySortFilter_Confirm(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageMultiplySortFilterConfirm, input.isPressed);
	}

	private void OnCommon_TopBarReturnMain(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonTopBarReturnMain, input.isPressed);
	}

	private void OnCommon_TopBarHelp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.ECommonTopBarHelp, input.isPressed);
	}

	private void OnMainInput_QuickItemBarExit(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EQuickItemBarExit, input.isPressed);
	}

	private void OnMainInput_QuickItemBarOpenBag(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EQuickItemBarOpenBag, input.isPressed);
	}

	private void OnPageHomeBag_Place(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeBagPlace, input.isPressed);
	}

	private void OnPageHomeBag_SwitchArea(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeBagSwitchArea, input.isPressed);
	}

	private void OnPageHomeCropBox_OpenNumTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxOpenNumTip, input.isPressed);
	}

	private void OnPageHomeCropBox_CloseNumTip(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxCloseNumTip, input.isPressed);
	}

	private void OnPageHomeCropBox_SwitchArea(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxSwitchArea, input.isPressed);
	}

	private void OnPageHomeCropBox_AddAll(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxAddAll, input.isPressed);
	}

	private void OnPageHomeCropBox_ChooseSeedPriority(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxChooseSeedPriority, input.isPressed);
	}

	private void OnPageHomeCropBox_Execute(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxExecute, input.isPressed);
	}

	private void OnPageHomeCropBox_QuickSave(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxQuickSave, input.isPressed);
	}

	private void OnPageHomeCropBox_QuickSaveHalf(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageHomeCropBoxQuickSaveHalf, input.isPressed);
	}

	private void OnModuleMapPointPanel_DeleteMode(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleMapPointPanelDeleteMode, input.isPressed);
	}

	private void OnModuleMapPointPanel_CreateTrace(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleMapPointPanelCreateTrace, input.isPressed);
	}

	private void OnModuleMapPointPanel_DeleteConfirm(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleMapPointPanelDeleteConfirm, input.isPressed);
	}

	private void OnModuleMapPointPanel_Dropdown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleMapPointPanelDropdown, input.isPressed);
	}

	private void OnPageWishAddDetail_ShowItemDetail(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWishAddDetailShowItemDetail, input.isPressed);
	}

	private void OnPageWishlist_Remove(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWishlistRemove, input.isPressed);
	}

	private void OnPageWishlist_Tomake(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWishlistTomake, input.isPressed);
	}

	private void OnPageWishlist_ToggleFold(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWishlistToggleFold, input.isPressed);
	}

	private void OnPageWishlist_ToggleMaterial(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWishlistToggleMaterial, input.isPressed);
	}

	private void OnPageWorldMapLv_CurrentLevel(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageWorldMapLvCurrentLevel, input.isPressed);
	}

	private void OnMainInput_HomeBeltOpenBag(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EHomeBeltPlatformOpenBag, input.isPressed);
	}

	private void OnPageCommonRewardsTip_CheckRewards(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPageCommonRewardsTipCheckRewards, input.isPressed);
	}

	private void OnModuleSelectPet_Training(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleSelectPetTraining, input.isPressed);
	}

	private void OnModuleSelectPet_ShowProperty(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleSelectPetShowProperty, input.isPressed);
	}

	private void OnModuleSelectPet_FocusProperty(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModuleSelectPetFocusProperty, input.isPressed);
	}

	private void OnModulePetSkillTips_TogglePropertyDetail(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModulePetSkillTipsTogglePropertyDetail, input.isPressed);
	}

	private void OnPagePetBox_Lock(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePetBoxLockItem, input.isPressed);
	}

	private void OnPagePetBox_Rename(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePetBoxRenameItem, input.isPressed);
	}

	private void OnPagePetBox_FocusOnPetInfo(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePetBoxFocusOnPetInfo, input.isPressed);
	}

	private void OnPagePetBox_FocusOnFilters(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePetBoxFocusOnFilters, input.isPressed);
	}

	private void OnModulePetRelease_ClearSelect(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModulePetReleaseClearSelect, input.isPressed);
	}

	private void OnModulePetRelease_ConfirmRelease(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EModulePetReleaseConfirmRelease, input.isPressed);
	}

	private void OnPagePetReleaseConfirm_FocusOnPetList(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePetReleaseConfirmFocusOnPetList, input.isPressed);
	}

	private void OnPagePetReleaseConfirm_FocusOnRewardList(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePetReleaseConfirmFocusOnRewardList, input.isPressed);
	}

	private void OnGamepadUI_West(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Square, input.isPressed);
	}

	private void OnGamepadUI_West_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Square_Long, input.isPressed);
	}

	private void OnGamepadUI_West_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Square_Down, input.isPressed);
	}

	private void OnGamepadUI_West_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Square_Up, input.isPressed);
	}

	private void OnGamepadUI_South(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Cross, input.isPressed);
	}

	private void OnGamepadUI_South_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Cross_Long, input.isPressed);
	}

	private void OnGamepadUI_South_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Cross_Down, input.isPressed);
	}

	private void OnGamepadUI_South_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Cross_Up, input.isPressed);
	}

	private void OnGamepadUI_North(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Triangle, input.isPressed);
	}

	private void OnGamepadUI_North_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Triangle_Long, input.isPressed);
	}

	private void OnGamepadUI_North_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Triangle_Down, input.isPressed);
	}

	private void OnGamepadUI_North_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Triangle_Up, input.isPressed);
	}

	private void OnGamepadUI_East(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Circle, input.isPressed);
	}

	private void OnGamepadUI_East_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Circle_Long, input.isPressed);
	}

	private void OnGamepadUI_East_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Circle_Down, input.isPressed);
	}

	private void OnGamepadUI_East_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Circle_Up, input.isPressed);
	}

	private void OnGamepadUI_L1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L1, input.isPressed);
	}

	private void OnGamepadUI_L1_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L1_Long, input.isPressed);
	}

	private void OnGamepadUI_L1_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L1_Down, input.isPressed);
	}

	private void OnGamepadUI_L1_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L1_Up, input.isPressed);
	}

	private void OnGamepadUI_L2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L2, input.isPressed);
	}

	private void OnGamepadUI_L2_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L2_Long, input.isPressed);
	}

	private void OnGamepadUI_L2_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L2_Down, input.isPressed);
	}

	private void OnGamepadUI_L2_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L2_Up, input.isPressed);
	}

	private void OnGamepadUI_L3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L3, input.isPressed);
	}

	private void OnGamepadUI_L3_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L3_Long, input.isPressed);
	}

	private void OnGamepadUI_L3_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L3_Down, input.isPressed);
	}

	private void OnGamepadUI_L3_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_L3_Up, input.isPressed);
	}

	private void OnGamepadUI_R1(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R1, input.isPressed);
	}

	private void OnGamepadUI_R1_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R1_Long, input.isPressed);
	}

	private void OnGamepadUI_R1_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R1_Down, input.isPressed);
	}

	private void OnGamepadUI_R1_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R1_Up, input.isPressed);
	}

	private void OnGamepadUI_R2(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R2, input.isPressed);
	}

	private void OnGamepadUI_R2_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R2_Long, input.isPressed);
	}

	private void OnGamepadUI_R2_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R2_Down, input.isPressed);
	}

	private void OnGamepadUI_R2_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R2_Up, input.isPressed);
	}

	private void OnGamepadUI_R3(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R3, input.isPressed);
	}

	private void OnGamepadUI_R3_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R3_Long, input.isPressed);
	}

	private void OnGamepadUI_R3_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R3_Down, input.isPressed);
	}

	private void OnGamepadUI_R3_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_R3_Up, input.isPressed);
	}

	private void OnGamepadUI_Option(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Option, input.isPressed);
	}

	private void OnGamepadUI_Option_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Option_Long, input.isPressed);
	}

	private void OnGamepadUI_Option_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Option_Down, input.isPressed);
	}

	private void OnGamepadUI_Option_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_Option_Up, input.isPressed);
	}

	private void OnGamepadUI_Select(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_TouchPad, input.isPressed);
	}

	private void OnGamepadUI_Select_Long(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_TouchPad_Long, input.isPressed);
	}

	private void OnGamepadUI_Select_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_TouchPad_Down, input.isPressed);
	}

	private void OnGamepadUI_Select_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_TouchPad_Up, input.isPressed);
	}

	private void OnGamepadUI_NavigateUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateUp, input.isPressed);
	}

	private void OnGamepadUI_NavigateUp_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateUp_Down, input.isPressed);
	}

	private void OnGamepadUI_NavigateUp_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateUp_Up, input.isPressed);
	}

	private void OnGamepadUI_NavigateDown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateDown, input.isPressed);
	}

	private void OnGamepadUI_NavigateDown_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateDown_Down, input.isPressed);
	}

	private void OnGamepadUI_NavigateDown_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateDown_Up, input.isPressed);
	}

	private void OnGamepadUI_NavigateLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateLeft, input.isPressed);
	}

	private void OnGamepadUI_NavigateLeft_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateLeft_Down, input.isPressed);
	}

	private void OnGamepadUI_NavigateLeft_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateLeft_Up, input.isPressed);
	}

	private void OnGamepadUI_NavigateRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateRight, input.isPressed);
	}

	private void OnGamepadUI_NavigateRight_Down(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateRight_Down, input.isPressed);
	}

	private void OnGamepadUI_NavigateRight_Up(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_NavigateRight_Up, input.isPressed);
	}

	private void OnGamepadUI_DpadUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_DpadUp, input.isPressed);
	}

	private void OnGamepadUI_DpadDown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_DpadDown, input.isPressed);
	}

	private void OnGamepadUI_DpadLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_DpadLeft, input.isPressed);
	}

	private void OnGamepadUI_DpadRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_DpadRight, input.isPressed);
	}

	private void OnGamepadUI_LStickUp(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_LStickUp, input.isPressed);
	}

	private void OnGamepadUI_LStickDown(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_LStickDown, input.isPressed);
	}

	private void OnGamepadUI_LStickLeft(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_LStickLeft, input.isPressed);
	}

	private void OnGamepadUI_LStickRight(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EGamepadUI_LStickRight, input.isPressed);
	}

	private void OnGamepadUI_Navigate(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.EGamepadUI_Navigate, axis);
	}

	private void OnPagePhotoEdit_Zoom(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.EPagePhotoEditZoom, axis);
	}

	private void OnPagePhotoEdit_Move(InputValue input)
	{
		Vector2 axis = input.Get<Vector2>();
		OnAxisEvent(EInputAxisType.EPagePhotoEditMove, axis);
	}

	private void OnPagePhoto_Capture(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePhotoCapture, input.isPressed);
	}

	private void OnPagePhoto_SwitchMode(InputValue input)
	{
		OnKeyEvent(EInputKeyType.EPagePhotoSwitchMode, input.isPressed);
	}

	public static void SetLStickNavigationEnable(bool enable)
	{
		InputAction action = GetAction("Navigate");
		if (action != null)
		{
			if (enable)
			{
				action.RemoveBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/up"
				});
				action.RemoveBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/down"
				});
				action.RemoveBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/left"
				});
				action.RemoveBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/right"
				});
			}
			else
			{
				action.ApplyBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/up",
					overridePath = ""
				});
				action.ApplyBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/down",
					overridePath = ""
				});
				action.ApplyBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/left",
					overridePath = ""
				});
				action.ApplyBindingOverride(new InputBinding
				{
					groups = "Gamepad",
					path = "<Gamepad>/leftStick/right",
					overridePath = ""
				});
			}
		}
	}

	internal static void ReleaseTemporaryGMMouse()
	{
		ReleaseMouseControl(MouseControlSource.GM, s_oTemporaryGMMouseOwner);
	}

	public PlayerInput GetPlayerInput()
	{
		return m_playerInput;
	}

	public List<string> GetMaps()
	{
		return m_inputMapName.Values.ToList();
	}

	public string GetClickFullGameObjectPath()
	{
		return clickGameObjectPath;
	}

	public void SetFullGameObjectPath(GameObject obj)
	{
		if (obj == null)
		{
			clickGameObjectPath = "GameObject is null";
			return;
		}
		string text = obj.name;
		Transform parent = obj.transform.parent;
		while (parent != null)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		clickGameObjectPath = text;
	}

	public static void InputLog(string format, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	public static void InputLog<T1>(string format, T1 arg1, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format, arg1));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, arg1, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	public static void InputLog<T1, T2>(string format, T1 arg1, T2 arg2, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format, arg1, arg2));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, arg1, arg2, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	public static void InputLog<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format, arg1, arg2, arg3));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, arg1, arg2, arg3, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	public static void InputLog<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format, arg1, arg2, arg3, arg4));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, arg1, arg2, arg3, arg4, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	public static void InputLog<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format, arg1, arg2, arg3, arg4, arg5));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, arg1, arg2, arg3, arg4, arg5, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	public static void InputLog<T1, T2, T3, T4, T5, T6>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format, arg1, arg2, arg3, arg4, arg5, arg6));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, arg1, arg2, arg3, arg4, arg5, arg6, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	public static void InputLog<T1, T2, T3, T4, T5, T6, T7>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, InputLogType inputLogType)
	{
		if (NewLogRuntime.ShouldLog(ELogLevel.Debug, ELogModule.Input))
		{
			CheckMaxLogLines();
			inputLog.AppendLine(string.Format(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7));
			switch (inputLogType)
			{
			case InputLogType.Error:
				MJLog.LogError(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, ELogModule.Input);
				break;
			case InputLogType.Info:
			case InputLogType.Warning:
				break;
			}
		}
	}

	private static void CheckMaxLogLines()
	{
		string[] array = inputLog.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length >= MaxLines)
		{
			inputLog.Clear();
			for (int i = 1; i < array.Length; i++)
			{
				inputLog.AppendLine(array[i]);
			}
		}
	}

	public static string GetAllLogLines()
	{
		return inputLog.ToString();
	}

	public void ForceCallMouse()
	{
	}

	public static string GetLastMouseCallFalseStackTrack()
	{
		return mouseFalseDebugStr;
	}

	public static void UpdateLastMouseCallFalseStackTrace()
	{
		mouseFalseDebugStr = new StackTrace(fNeedFileInfo: true).ToString();
	}

	public static void UpdateGamePadUsingTime()
	{
		if (!(SingletonMono<InputManager>.p_instance == null) && AzurWorld.StatisticPointMgr != null)
		{
			double num = 0.0;
			double num2 = 0.0 + SingletonMono<InputManager>.p_instance.gamePadTime;
			num += SingletonMono<InputManager>.p_instance.MouseKeyboardTime;
			SingletonMono<InputManager>.p_instance.gamePadTime = 0.0;
			SingletonMono<InputManager>.p_instance.MouseKeyboardTime = 0.0;
			string text = SingletonMono<InputManager>.p_instance.gamePadModel;
			int num3 = (int)num2;
			int num4 = (int)num;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EGamepadDuration, VarList.Get() > text > num3 > num4);
		}
	}

	public static void UpdateGamePadUsingSwitch(int type, string key = "")
	{
		if (SingletonMono<InputManager>.p_instance == null || AzurWorld.StatisticPointMgr == null)
		{
			return;
		}
		string text = SingletonMono<InputManager>.p_instance.gamePadModel;
		List<Page> list = (UIManager.HasGroup(EUIGroup.Freedom) ? UIManager.GetAllPages(EUIGroup.Freedom) : null);
		List<Page> list2 = (UIManager.HasGroup(EUIGroup.Stack) ? UIManager.GetAllPages(EUIGroup.Stack) : null);
		string text2;
		using (Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder())
		{
			utf16ValueStringBuilder.Append('[');
			bool flag = false;
			if (list != null)
			{
				foreach (Page item in list)
				{
					if (flag)
					{
						utf16ValueStringBuilder.Append(',');
					}
					utf16ValueStringBuilder.Append('"');
					utf16ValueStringBuilder.Append(item.name);
					utf16ValueStringBuilder.Append('"');
					flag = true;
				}
			}
			if (list2 != null)
			{
				foreach (Page item2 in list2)
				{
					if (flag)
					{
						utf16ValueStringBuilder.Append(',');
					}
					utf16ValueStringBuilder.Append('"');
					utf16ValueStringBuilder.Append(item2.name);
					utf16ValueStringBuilder.Append('"');
					flag = true;
				}
			}
			utf16ValueStringBuilder.Append(']');
			text2 = utf16ValueStringBuilder.ToString();
		}
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EGamepadConnect, VarList.Get() > type > text > key > text2 > AzurWorld.Instance.CurWorldId);
	}

	public static MouseControlToken AcquireMouseControl(MouseControlSource eSource, object oOwner, bool bShowMouse = true)
	{
		if (SingletonMono<InputManager>.p_instance == null)
		{
			return null;
		}
		MouseControlToken result = SingletonMono<InputManager>.p_instance.m_mouseControl.Acquire(eSource, oOwner, bShowMouse);
		SingletonMono<InputManager>.p_instance.ApplyMouseControl(bForceApply: false);
		return result;
	}

	public static void ReleaseMouseControl(MouseControlToken oRequest)
	{
		if (oRequest != null && oRequest.m_controller.Release(oRequest) && SingletonMono<InputManager>.p_instance != null && oRequest.m_controller == SingletonMono<InputManager>.p_instance.m_mouseControl)
		{
			SingletonMono<InputManager>.p_instance.ApplyMouseControl(bForceApply: false);
		}
	}

	public static void ReleaseMouseControl(MouseControlSource eSource, object oOwner)
	{
		if (SingletonMono<InputManager>.p_instance != null && SingletonMono<InputManager>.p_instance.m_mouseControl.Release(eSource, oOwner))
		{
			SingletonMono<InputManager>.p_instance.ApplyMouseControl(bForceApply: false);
		}
	}

	internal static MouseControlToken SetPlatformMouseControl(MouseControlSource eSource, object oOwner, bool bShowMouse)
	{
		if (SingletonMono<InputManager>.p_instance == null)
		{
			return null;
		}
		MouseControlController mouseControl = SingletonMono<InputManager>.p_instance.m_mouseControl;
		if (eSource != MouseControlSource.Legacy)
		{
			mouseControl.Release(MouseControlSource.Legacy, s_oLegacyMouseOwner);
		}
		MouseControlToken result = null;
		if (bShowMouse)
		{
			result = mouseControl.Acquire(eSource, oOwner, bShowMouse: true);
		}
		else
		{
			mouseControl.Release(eSource, oOwner);
		}
		SingletonMono<InputManager>.p_instance.ApplyMouseControl(bForceApply: false);
		return result;
	}

	internal static void RefreshMouseControl()
	{
		if (SingletonMono<InputManager>.p_instance != null)
		{
			SingletonMono<InputManager>.p_instance.ApplyMouseControl(bForceApply: true);
		}
	}

	private void ApplyMouseControl(bool bForceApply)
	{
		if (m_bApplyingMouseControl)
		{
			return;
		}
		m_bApplyingMouseControl = true;
		try
		{
			IInputMode inputMode = m_inputMode;
			bool flag = !m_bMouseHasFocus || m_mouseControl.bShowMouse;
			if (inputMode != null && (bForceApply || !m_bHasAppliedMouseControl || flag != m_bLastShowMouse || CameraManager.showCursor != flag))
			{
				inputMode.OnInputControlMouse(flag);
				m_bLastShowMouse = flag;
				m_bHasAppliedMouseControl = true;
			}
		}
		finally
		{
			m_bApplyingMouseControl = false;
		}
	}

	private void OnMouseControlFocusChanged(bool bHasFocus)
	{
		m_bMouseHasFocus = bHasFocus;
		ApplyMouseControl(bForceApply: true);
	}

	private static void ResetBlockFrame()
	{
		List<EInputKeyType> list = oneFrameBlock.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			oneFrameBlock.set_Item(list.get_Item(i), Time.unscaledTime);
		}
	}

	private static bool HandleKeyBlockFrame(EInputKeyType key)
	{
		if (oneFrameBlock.ContainsKey(key))
		{
			return Time.unscaledTime - oneFrameBlock.get_Item(key) <= 0.5f;
		}
		return false;
	}

	private void BeginSuppressMapSwitchRelease(InputActionMap oldMap, InputActionMap newMap)
	{
		m_mapSwitchSuppressReleaseKeys.Clear();
		if (oldMap != null && newMap != null)
		{
			for (int i = 0; i < oldMap.actions.Count; i++)
			{
				InputAction inputAction = oldMap.actions.get_Item(i);
				if (inputAction.IsPressed() && newMap.FindAction(inputAction.name) != null && GuideConst.Action2InputKeyMap.TryGetValue(inputAction.name, out var value))
				{
					m_mapSwitchSuppressReleaseKeys.Add(value);
				}
			}
		}
		m_suppressingMapSwitchRelease = true;
	}

	private void EndSuppressMapSwitchRelease()
	{
		m_suppressingMapSwitchRelease = false;
		m_mapSwitchSuppressReleaseKeys.Clear();
	}

	private bool ShouldSuppressMapSwitchRelease(EInputKeyType type, bool isPress)
	{
		if (m_suppressingMapSwitchRelease && !isPress)
		{
			return m_mapSwitchSuppressReleaseKeys.Contains(type);
		}
		return false;
	}

	public static void ClearPlayerMoveAxisInput()
	{
		ClearPlayerMoveAxisInput(armFocusGuard: false);
	}

	public static void ClearPlayerMoveAxisInputForFocusLoss()
	{
		ClearPlayerMoveAxisInput(armFocusGuard: true);
	}

	private static void ClearPlayerMoveAxisInput(bool armFocusGuard)
	{
		if (SingletonMono<InputManager>.p_instance == null)
		{
			return;
		}
		int num = 0;
		_ = Vector2.zero;
		for (int i = 0; i < InputAxisCache.Count; i++)
		{
			if (InputAxisCache.get_Item(i).type == EInputAxisType.EMainMoveMent)
			{
				num++;
				if (InputAxisCache.get_Item(i).axis != Vector2.zero)
				{
					InputAxisCache.get_Item(i);
				}
			}
		}
		if (armFocusGuard && IsPlayerMoveFocusGuardSupported)
		{
			s_playerMoveFocusGuardActive = true;
			s_playerMoveFocusGuardEpoch++;
			s_playerMoveFocusGuardRefocusedFrame = -1;
			s_playerMoveFocusGuardMapChangedFrame = Time.frameCount;
			s_playerMoveFocusGuardSuppressedCount = 0;
			s_playerMoveFocusGuardPhysicalPassCount = 0;
			s_playerMoveFocusGuardLastLogFrame = -1;
			s_playerMoveFocusGuardLastSuppressedAxis = Vector2.zero;
			s_playerMoveFocusGuardReleaseNotBeforeTime = float.PositiveInfinity;
		}
		RemovePendingAxisInput(EInputAxisType.EMainMoveMent);
		DispatchAxisNow(EInputAxisType.EMainMoveMent, Vector2.zero);
	}

	public static void NotifyPlayerMoveInputRefocused()
	{
		if (!(SingletonMono<InputManager>.p_instance == null) && IsPlayerMoveFocusGuardSupported)
		{
			if (!s_playerMoveFocusGuardActive)
			{
				s_playerMoveFocusGuardActive = true;
				s_playerMoveFocusGuardEpoch++;
				s_playerMoveFocusGuardSuppressedCount = 0;
				s_playerMoveFocusGuardPhysicalPassCount = 0;
				s_playerMoveFocusGuardLastLogFrame = -1;
				s_playerMoveFocusGuardLastSuppressedAxis = Vector2.zero;
			}
			s_playerMoveFocusGuardRefocusedFrame = Time.frameCount;
			s_playerMoveFocusGuardMapChangedFrame = Time.frameCount;
			ResetPlayerMoveFocusGuardSettleTime();
		}
	}

	private static void NotifyPlayerMoveInputMapChanged(string previousMap, string nextMap)
	{
		if (s_playerMoveFocusGuardActive)
		{
			s_playerMoveFocusGuardMapChangedFrame = Time.frameCount;
			if (Application.isFocused && s_playerMoveFocusGuardRefocusedFrame >= 0)
			{
				ResetPlayerMoveFocusGuardSettleTime();
			}
		}
	}

	private static bool ShouldSuppressPlayerMoveAxis(EInputAxisType type, Vector2 axis, string sourceMap)
	{
		if (!s_playerMoveFocusGuardActive || type != EInputAxisType.EMainMoveMent || axis.sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		if (IsPlayerMoveAxisBackedByPhysicalInput(axis, out var _, out var _))
		{
			s_playerMoveFocusGuardPhysicalPassCount++;
			_ = s_playerMoveFocusGuardPhysicalPassCount;
			_ = 5;
			return false;
		}
		s_playerMoveFocusGuardSuppressedCount++;
		ResetPlayerMoveFocusGuardSettleTime();
		if (s_playerMoveFocusGuardSuppressedCount <= 5 || axis != s_playerMoveFocusGuardLastSuppressedAxis || Time.frameCount - s_playerMoveFocusGuardLastLogFrame >= 60)
		{
			s_playerMoveFocusGuardLastLogFrame = Time.frameCount;
			s_playerMoveFocusGuardLastSuppressedAxis = axis;
		}
		return true;
	}

	private static void TryReleasePlayerMoveFocusGuard()
	{
		if (s_playerMoveFocusGuardActive && Application.isFocused && !(SingletonMono<InputManager>.p_instance == null))
		{
			int num = Mathf.Max(s_playerMoveFocusGuardRefocusedFrame, s_playerMoveFocusGuardMapChangedFrame);
			if (Time.frameCount > num && !(Time.realtimeSinceStartup < s_playerMoveFocusGuardReleaseNotBeforeTime) && !TryGetPhysicalPlayerMoveInput(out var _, out var _) && TryGetCurrentPlayerMoveActionValue(out var axis) && !(axis.sqrMagnitude > 0.0001f))
			{
				s_playerMoveFocusGuardActive = false;
				DispatchAxisNow(EInputAxisType.EMainMoveMent, Vector2.zero);
			}
		}
	}

	private static void ResetPlayerMoveFocusGuardSettleTime()
	{
		s_playerMoveFocusGuardReleaseNotBeforeTime = Time.realtimeSinceStartup + 1f;
	}

	private static bool TryGetPhysicalPlayerMoveInput(out Vector2 keyboardAxis, out Vector2 gamepadAxis)
	{
		keyboardAxis = Vector2.zero;
		Keyboard current = Keyboard.current;
		if (current != null)
		{
			keyboardAxis.x = (current.dKey.isPressed ? 1f : 0f) - (current.aKey.isPressed ? 1f : 0f);
			keyboardAxis.y = (current.wKey.isPressed ? 1f : 0f) - (current.sKey.isPressed ? 1f : 0f);
			if (keyboardAxis.sqrMagnitude > 1f)
			{
				keyboardAxis.Normalize();
			}
		}
		gamepadAxis = Gamepad.current?.leftStick.ReadValue() ?? Vector2.zero;
		if (!(keyboardAxis.sqrMagnitude > 0.0001f))
		{
			return gamepadAxis.sqrMagnitude > 0.0001f;
		}
		return true;
	}

	private static bool IsPlayerMoveAxisBackedByPhysicalInput(Vector2 axis, out Vector2 keyboardAxis, out Vector2 gamepadAxis)
	{
		TryGetPhysicalPlayerMoveInput(out keyboardAxis, out gamepadAxis);
		if (!IsPlayerMoveAxisDirectionMatched(axis, keyboardAxis))
		{
			return IsPlayerMoveAxisDirectionMatched(axis, gamepadAxis);
		}
		return true;
	}

	private static bool IsPlayerMoveAxisDirectionMatched(Vector2 axis, Vector2 physicalAxis)
	{
		if (axis.sqrMagnitude <= 0.0001f || physicalAxis.sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		return Vector2.Dot(axis.normalized, physicalAxis.normalized) >= 0.95f;
	}

	private static bool TryGetCurrentPlayerMoveActionValue(out Vector2 axis)
	{
		axis = Vector2.zero;
		if (SingletonMono<InputManager>.p_instance?.m_playerInput == null || string.IsNullOrEmpty(SingletonMono<InputManager>.p_instance.m_currentActionMapName))
		{
			return false;
		}
		InputActionMap inputActionMap = SingletonMono<InputManager>.p_instance.m_playerInput.actions.FindActionMap(SingletonMono<InputManager>.p_instance.m_currentActionMapName);
		if (inputActionMap == null)
		{
			return false;
		}
		for (int i = 0; i < PlayerMoveActionNames.Length; i++)
		{
			InputAction inputAction = inputActionMap.FindAction(PlayerMoveActionNames[i]);
			if (inputAction != null && inputAction.enabled)
			{
				axis = inputAction.ReadValue<Vector2>();
				return true;
			}
		}
		return false;
	}

	public static string GetPlayerMoveFocusGuardDiagnostic()
	{
		bool flag = TryGetCurrentPlayerMoveActionValue(out var axis);
		Keyboard current = Keyboard.current;
		Vector2 vector = Gamepad.current?.leftStick.ReadValue() ?? Vector2.zero;
		float num = Mathf.Max(0f, s_playerMoveFocusGuardReleaseNotBeforeTime - Time.realtimeSinceStartup);
		return $"active={s_playerMoveFocusGuardActive},epoch={s_playerMoveFocusGuardEpoch}," + $"refocusFrame={s_playerMoveFocusGuardRefocusedFrame},mapFrame={s_playerMoveFocusGuardMapChangedFrame}," + $"settleRemaining={num:F3},hasAction={flag},rawAxis={axis}," + $"wasd=({current?.wKey.isPressed},{current?.aKey.isPressed},{current?.sKey.isPressed},{current?.dKey.isPressed})," + $"leftStick={vector}";
	}

	private static void RemovePendingAxisInput(EInputAxisType type)
	{
		for (int num = InputAxisCache.Count - 1; num >= 0; num--)
		{
			if (InputAxisCache.get_Item(num).type == type)
			{
				InputAxisCache.RemoveAt(num);
			}
		}
	}

	private static void DispatchAxisNow(EInputAxisType type, Vector2 axis)
	{
		if (SingletonMono<InputManager>.p_instance.m_axisCallback.TryGetValue((int)type, out var value))
		{
			SingletonMono<InputManager>.p_instance.InputAxisRecordActions?.Invoke(type, axis);
			value?.Invoke(axis);
		}
	}

	public void InputUpdate()
	{
		ForceCallMouse();
		if (InputDebugEnabled && Time.frameCount % 300 == 0)
		{
			EntityHandle mainPlayer = EntityManager.MainPlayer;
			bool flag = mainPlayer?.IsValid() ?? false;
			string text = "N/A";
			if (flag)
			{
				PlayerData data = mainPlayer.GetData<PlayerData>();
				text = $"canSkill={data.controlProperty.canSkill} canMove={data.controlProperty.canMove} canDodge={data.controlProperty.canDodge} atkFrozen={data.controlProperty.GetFreezeSkillSlotCounter(1)}";
			}
			bool flag2 = flag && (text.Contains("False") || (text.Contains("atkFrozen=") && !text.Contains("atkFrozen=0")));
			bool flag3 = EventSystem.current != null && !EventSystem.current.enabled;
			bool flag4 = EntityManager.ControllingEntity?.IsValid() ?? false;
			bool pause = TimeManager.pause;
			if (((m_ForbidInputReasons.Count > 0 || m_highLevelControlEnabled || forceDisable || Macro.FORBID_PLAYER_INPUT) | flag2 | flag3 | pause) || (m_playerInput != null && !m_playerInput.inputIsActive))
			{
				string.Format("[InputDebug-8] Snapshot frame={0} forbidCount={1} reasons=[{2}] highLevelCtrl={3} forceDisable={4} currentMap={5} cacheMap={6} inputIsActive={7} FORBID_MACRO={8} eventSys={9} timePause={10} playerValid={11} ctrlEntityValid={12} ctrl=[{13}]", Time.frameCount, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), m_highLevelControlEnabled, forceDisable, m_currentActionMapName, m_CacheInputMapType, m_playerInput?.inputIsActive, Macro.FORBID_PLAYER_INPUT, EventSystem.current?.enabled, pause, flag, flag4, text);
			}
			if (Time.frameCount % 3000 == 0)
			{
				string.Format("[InputDebug-8B] Baseline frame={0} forbidCount={1} reasons=[{2}] highLevelCtrl={3} forceDisable={4} currentMap={5} cacheMap={6} inputIsActive={7} FORBID_MACRO={8} eventSys={9} timePause={10} playerValid={11} ctrlEntityValid={12} ctrl=[{13}]", Time.frameCount, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), m_highLevelControlEnabled, forceDisable, m_currentActionMapName, m_CacheInputMapType, m_playerInput?.inputIsActive, Macro.FORBID_PLAYER_INPUT, EventSystem.current?.enabled, pause, flag, flag4, text);
			}
		}
		bool flag5 = false;
		HandleLongPressedInterrupt();
		UpdateLongPressedInput();
		if (InputKeyCache.Count > 0)
		{
			for (int i = 0; i < InputKeyCache.Count; i++)
			{
				_tempInputKeyCache.Add(InputKeyCache.get_Item(i));
			}
			InputKeyCache.Clear();
			try
			{
				if (UseActionMutexGroup)
				{
					for (int j = 0; j < _tempInputKeyCache.Count; j++)
					{
						FrameDispatchOrInvokeKeyEvent(m_CurrentInputMapType, _tempInputKeyCache.get_Item(j));
					}
					flag5 = FlushFrameKeyDispatch();
				}
				else
				{
					for (int k = 0; k < _tempInputKeyCache.Count; k++)
					{
						_tempInputKeyCache.get_Item(k).inputCallBack(_tempInputKeyCache.get_Item(k).type, _tempInputKeyCache.get_Item(k).isPress);
					}
				}
			}
			catch (Exception ex)
			{
				MJLog.LogError("InputKey输入报错，请根据堆栈的代码先找对应的开发(别直接就抛给输入开发求求了)，检查对应的堆栈:{0}", GetFullStackTrace(ex), ELogModule.Input);
			}
			_tempInputKeyCache.Clear();
		}
		if (InputAxisCache.Count > 0)
		{
			try
			{
				for (int l = 0; l < InputAxisCache.Count; l++)
				{
					BufferAxisInput bufferAxisInput = InputAxisCache.get_Item(l);
					if (!ShouldSuppressPlayerMoveAxis(bufferAxisInput.type, bufferAxisInput.axis, bufferAxisInput.sourceMap))
					{
						bufferAxisInput.inputCallBack(bufferAxisInput.type, bufferAxisInput.axis);
					}
				}
			}
			catch (Exception ex2)
			{
				MJLog.LogError("InputAxis输入报错，请根据堆栈的代码先找对应的开发(别直接就抛给输入开发求求了)，请检查对应的堆栈:{0}", GetFullStackTrace(ex2), ELogModule.Input);
			}
			InputAxisCache.Clear();
		}
		TryReleasePlayerMoveFocusGuard();
		if (InputSingleAxisCache.Count > 0)
		{
			try
			{
				for (int m = 0; m < InputSingleAxisCache.Count; m++)
				{
					InputSingleAxisCache.get_Item(m).inputCallBack(InputSingleAxisCache.get_Item(m).type, InputSingleAxisCache.get_Item(m).singleAxis);
				}
			}
			catch (Exception ex3)
			{
				MJLog.LogError("InputSingleAxis输入报错，请根据堆栈的代码找对应的开发(别直接就抛给输入开发求求了)，请检查对应的堆栈:{0}", GetFullStackTrace(ex3), ELogModule.Input);
			}
			InputSingleAxisCache.Clear();
		}
		if (UseActionMutexGroup)
		{
			if (InputUICache.Count <= 0)
			{
				return;
			}
			if (!flag5)
			{
				try
				{
					for (int n = 0; n < InputUICache.Count; n++)
					{
						InputUICache.get_Item(n).inputCallBack?.Invoke();
					}
				}
				catch (Exception ex4)
				{
					MJLog.LogError("Button点击报错，请根据堆栈的代码找对应的开发，请检查对应的堆栈:{0}", GetFullStackTrace(ex4), ELogModule.Input);
				}
				InputUICache.Clear();
			}
			else
			{
				InputUICache.Clear();
			}
		}
		else
		{
			if (InputButtonCache.Count <= 0)
			{
				return;
			}
			try
			{
				for (int num = 0; num < InputButtonCache.Count; num++)
				{
					InputButtonCache.get_Item(num)?.Invoke();
				}
			}
			catch (Exception ex5)
			{
				MJLog.LogError("Button点击报错，请根据堆栈的代码找对应的开发，请检查对应的堆栈:{0}", GetFullStackTrace(ex5), ELogModule.Input);
			}
			InputButtonCache.Clear();
		}
	}

	public static void AddLeftInsertKeyListener(EInputKeyType type, KeyCallback callback)
	{
		AddLeftInsertKeyListener(type, callback, null);
	}

	public static void AddLeftInsertKeyListener(EInputKeyType type, KeyCallback callback, Func<bool> canConsume)
	{
		if (callback != null)
		{
			RemoveLeftInsertKeyListener(type, callback);
			SingletonMono<InputManager>.p_instance.leftInsertKeyListeners.Add(new LeftInsertKeyListener(type, callback, canConsume));
			AddKeyListener(type, callback);
		}
	}

	public static void RemoveLeftInsertKeyListener(EInputKeyType type, KeyCallback callback)
	{
		for (int num = SingletonMono<InputManager>.p_instance.leftInsertKeyListeners.Count - 1; num >= 0; num--)
		{
			LeftInsertKeyListener leftInsertKeyListener = SingletonMono<InputManager>.p_instance.leftInsertKeyListeners.get_Item(num);
			if (leftInsertKeyListener.type == type && leftInsertKeyListener.callback == callback)
			{
				SingletonMono<InputManager>.p_instance.leftInsertKeyListeners.RemoveAt(num);
			}
		}
		RemoveKeyListener(type, callback);
	}

	public static void AddKeyListener(EInputKeyType type, KeyCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_keyCallback.ContainsKey((int)type))
		{
			Dictionary<int, KeyCallback> keyCallback = SingletonMono<InputManager>.p_instance.m_keyCallback;
			int key = (int)type;
			keyCallback.set_Item(key, (KeyCallback)System.Delegate.Remove(keyCallback.get_Item(key), callback));
			keyCallback = SingletonMono<InputManager>.p_instance.m_keyCallback;
			key = (int)type;
			keyCallback.set_Item(key, (KeyCallback)System.Delegate.Combine(keyCallback.get_Item(key), callback));
		}
		else
		{
			SingletonMono<InputManager>.p_instance.m_keyCallback.Add((int)type, callback);
		}
	}

	public static void RemoveKeyListener(EInputKeyType type, KeyCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_keyCallback.ContainsKey((int)type))
		{
			Dictionary<int, KeyCallback> keyCallback = SingletonMono<InputManager>.p_instance.m_keyCallback;
			int key = (int)type;
			keyCallback.set_Item(key, (KeyCallback)System.Delegate.Remove(keyCallback.get_Item(key), callback));
			if (SingletonMono<InputManager>.p_instance.m_keyCallback.get_Item((int)type) == null)
			{
				SingletonMono<InputManager>.p_instance.m_keyCallback.Remove((int)type);
			}
		}
	}

	public static void AddAxisListener(EInputAxisType type, AxisCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_axisCallback.ContainsKey((int)type))
		{
			Dictionary<int, AxisCallback> axisCallback = SingletonMono<InputManager>.p_instance.m_axisCallback;
			int key = (int)type;
			axisCallback.set_Item(key, (AxisCallback)System.Delegate.Combine(axisCallback.get_Item(key), callback));
		}
		else
		{
			SingletonMono<InputManager>.p_instance.m_axisCallback.Add((int)type, callback);
		}
	}

	public static void RemoveAxisListener(EInputAxisType type, AxisCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_axisCallback.ContainsKey((int)type))
		{
			Dictionary<int, AxisCallback> axisCallback = SingletonMono<InputManager>.p_instance.m_axisCallback;
			int key = (int)type;
			axisCallback.set_Item(key, (AxisCallback)System.Delegate.Remove(axisCallback.get_Item(key), callback));
			if (SingletonMono<InputManager>.p_instance.m_axisCallback.get_Item((int)type) == null)
			{
				SingletonMono<InputManager>.p_instance.m_axisCallback.Remove((int)type);
			}
		}
	}

	public static void AddSingleAxisListener(EInputSingleAxisType type, FloatCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_singleAxisCallback.ContainsKey((int)type))
		{
			Dictionary<int, FloatCallback> singleAxisCallback = SingletonMono<InputManager>.p_instance.m_singleAxisCallback;
			int key = (int)type;
			singleAxisCallback.set_Item(key, (FloatCallback)System.Delegate.Combine(singleAxisCallback.get_Item(key), callback));
		}
		else
		{
			SingletonMono<InputManager>.p_instance.m_singleAxisCallback.set_Item((int)type, callback);
		}
	}

	public static void RemoveSingleAxisListener(EInputSingleAxisType type, FloatCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_singleAxisCallback.ContainsKey((int)type))
		{
			Dictionary<int, FloatCallback> singleAxisCallback = SingletonMono<InputManager>.p_instance.m_singleAxisCallback;
			int key = (int)type;
			singleAxisCallback.set_Item(key, (FloatCallback)System.Delegate.Remove(singleAxisCallback.get_Item(key), callback));
			if (SingletonMono<InputManager>.p_instance.m_singleAxisCallback.get_Item((int)type) == null)
			{
				SingletonMono<InputManager>.p_instance.m_singleAxisCallback.Remove((int)type);
			}
		}
	}

	public static void AddLongPressedListener(EInputKeyType longClick, List<EInputKeyType> interruptAction, float longClickBounaryTime, Func<bool> _conditionCallBack, Action<float> tickEffectCallBack, Action resultLongCallBack, Action stopLongCallBack)
	{
		if (!(SingletonMono<InputManager>.p_instance == null))
		{
			BufferLongPressedInput value = new BufferLongPressedInput(longClick, interruptAction, longClickBounaryTime, _conditionCallBack, tickEffectCallBack, resultLongCallBack, stopLongCallBack);
			SingletonMono<InputManager>.p_instance.m_longKeyCallback.set_Item((int)longClick, value);
		}
	}

	public static void RemoveLongPressedListener(EInputKeyType longClick)
	{
		if (!(SingletonMono<InputManager>.p_instance == null))
		{
			SingletonMono<InputManager>.p_instance.m_longKeyCallback.Remove((int)longClick);
			SingletonMono<InputManager>.p_instance.RemoveLongPressedCache(longClick, invokeStopCallback: false);
		}
	}

	public static void AddUIInputEvent(UnityEvent2 unityEvent)
	{
		if (SingletonMono<InputManager>.p_instance == null || !Lens.Gameplay.Modules.BigWorld.WorldProxy.GetInstance().AllModuleInited)
		{
			unityEvent.Invoke();
		}
		else if (unityEvent != null)
		{
			InputButtonCache.Add(unityEvent);
		}
		else
		{
			InputLog("UI点击事件回调传递为空，请检查具体位置", InputLogType.Error);
		}
	}

	public void OnKeyEvent(EInputKeyType type, bool isPress, bool isUIOperation = false)
	{
		if (ShouldSuppressMapSwitchRelease(type, isPress))
		{
			InputLog("[InputMap] 吞掉Map切换Disable补发的伪抬起 key={0}", type, InputLogType.Info);
			return;
		}
		if (!HasKeyEventCallBack(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-1] 按键被HasKeyEventCallBack拦截 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (HandleKeyBlockFrame(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-11] 按键被HandleKeyBlockFrame拦截 Map激活后要卡住特定操作 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (!isUIOperation && !CanPassInput(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-3] 按键被CanPassInput拦截 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (IsInSwitchCD(type) & isPress)
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-4] 按键被SwitchCD拦截 key={0} cdTime={1:F4} curTime={2:F4} delta={3:F4} threshold={4:F4}", type, SingletonMono<InputManager>.p_instance.m_CDTime, Time.time, Time.time - SingletonMono<InputManager>.p_instance.m_CDTime, Time.deltaTime * 2f, InputLogType.Warning);
			}
			return;
		}
		if (IsInDungeonFlowLimit(type) & isPress)
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-8] 按键被DungeonFlowLimit拦截 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (BlockedByGamepadCombKey(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-9] 按键被手柄组合键拦截 key={0}", type, InputLogType.Warning);
			}
			return;
		}
		if (BlockKeyEventByGamepadFocus(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-10] 按键被手柄focus拦截 key={0}", type, InputLogType.Warning);
			}
			return;
		}
		if (BlockKeyEventByInputField(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-11] 按键被文本输入框拦截 key={0}", type, InputLogType.Warning);
			}
			return;
		}
		if ((m_highLevelControlEnabled & isPress) && m_highLevelInputLimit >= 0)
		{
			m_highLevelInputCount++;
			if (m_highLevelInputCount >= m_highLevelInputLimit)
			{
				EnableHighLevelControl((IEnumerable<string>)null, (string)null);
			}
		}
		Action<EInputKeyType, bool> action = (EInputKeyType _type, bool _isPress) =>
		{
			SingletonMono<InputManager>.p_instance.m_keyValueCache.set_Item((int)_type, _isPress);
			if (SingletonMono<InputManager>.p_instance.m_keyHooks != null && SingletonMono<InputManager>.p_instance.m_keyHooks.TryGetValue((int)_type, out var value) && value != null)
			{
				InputLog("InputManager [{0}]TimeManager.Update globalTime set:{1} deltatime:{2}", Time.frameCount, TimeManager.globalTime, TimeManager.globalDeltaTime, InputLogType.Info);
				value(_isPress);
			}
			else
			{
				if (SingletonMono<InputManager>.p_instance.m_keyCallback.TryGetValue((int)_type, out value))
				{
					InputKeyRecordActions?.Invoke(_type, _isPress);
					value?.Invoke(_isPress);
				}
				if (GuideConst.InputKey2ActionMap.ContainsKey(_type))
				{
					if (eventArgs == null)
					{
						eventArgs = new GuideInputActionArgs();
					}
					eventArgs.Reset();
					eventArgs.inputEventType = GuideConst.InputKey2ActionMap.get_Item(_type);
					eventArgs.isPress = _isPress;
					ExternalManager.DispatchEvent(EExternalEventType.TriggerInputAction, eventArgs);
				}
			}
		};
		if (Lens.Gameplay.Modules.BigWorld.WorldProxy.IsInitDone() && Lens.Gameplay.Modules.BigWorld.WorldProxy.GetInstance().AllModuleInited)
		{
			InputKeyCache.Add(new BufferKeyInput(type, isPress, action, isUIOperation));
			SortInputKeyCache();
		}
		else
		{
			action(type, isPress);
		}
	}

	private static bool IsWorldBossMountBlocked(EWorldType proxyType)
	{
		if (proxyType == EWorldType.World && LuaShitManager.L_BattleStore.DoFunc<bool>("getIsInBattle") && BattleManager.IsBossFight())
		{
			return !LuaShitManager.BattleDataManager.DoFunc<bool>("getIsCanMount");
		}
		return false;
	}

	private void SortInputKeyCache()
	{
		if (InputKeyCache.Count <= 1)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < InputKeyCache.Count; i++)
		{
			if (InputKeyCache.get_Item(i).type == EInputKeyType.EBack)
			{
				flag = true;
			}
			else if (InputKeyCache.get_Item(i).type == EInputKeyType.EMainBack)
			{
				flag2 = true;
			}
		}
		if (!flag && !flag2)
		{
			return;
		}
		List<BufferKeyInput> list = new List<BufferKeyInput>(InputKeyCache.Count);
		for (int j = 0; j < InputKeyCache.Count; j++)
		{
			if (InputKeyCache.get_Item(j).type == EInputKeyType.EBack)
			{
				list.Add(InputKeyCache.get_Item(j));
			}
		}
		for (int k = 0; k < InputKeyCache.Count; k++)
		{
			EInputKeyType type = InputKeyCache.get_Item(k).type;
			if (type != EInputKeyType.EBack && type != EInputKeyType.EMainBack)
			{
				list.Add(InputKeyCache.get_Item(k));
			}
		}
		for (int l = 0; l < InputKeyCache.Count; l++)
		{
			if (InputKeyCache.get_Item(l).type == EInputKeyType.EMainBack)
			{
				list.Add(InputKeyCache.get_Item(l));
			}
		}
		InputKeyCache.Clear();
		InputKeyCache.AddRange(list);
	}

	public void OnAxisEvent(EInputAxisType type, Vector2 axis)
	{
		if (BlockAxisEventByGamepadFocus(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-1] Axis按键被手柄focus拦截 key={0}", type, InputLogType.Warning);
			}
			return;
		}
		if (!HasAxisEventCallBack(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-9] 按键被HasAxisEventCallBack拦截 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		Action<EInputAxisType, Vector2> action = (EInputAxisType _type, Vector2 _axis) =>
		{
			if (m_axisCallback.TryGetValue((int)_type, out var value))
			{
				InputAxisRecordActions?.Invoke(_type, _axis);
				value?.Invoke(_axis);
			}
			if (GuideConst.InputAxisKey2ActionMap.ContainsKey(_type))
			{
				if (eventArgs == null)
				{
					eventArgs = new GuideInputActionArgs();
				}
				eventArgs.Reset();
				eventArgs.inputEventType = GuideConst.InputAxisKey2ActionMap.get_Item(_type);
				eventArgs.axis = _axis;
				ExternalManager.DispatchEvent(EExternalEventType.TriggerInputAction, eventArgs);
			}
		};
		string currentActionMapName = m_currentActionMapName;
		if (Lens.Gameplay.Modules.BigWorld.WorldProxy.IsInitDone() && Lens.Gameplay.Modules.BigWorld.WorldProxy.GetInstance().AllModuleInited)
		{
			InputAxisCache.Add(new BufferAxisInput(type, axis, action, currentActionMapName));
		}
		else if (!ShouldSuppressPlayerMoveAxis(type, axis, currentActionMapName))
		{
			action(type, axis);
		}
	}

	public void OnSingleAxisEvent(EInputSingleAxisType type, float singleAxis)
	{
		if (!HasSingleAxisEventCallBack(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-9] 按键被HasSingleAxisEventCallBack拦截 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		Action<EInputSingleAxisType, float> action = (EInputSingleAxisType _type, float _singleAxis) =>
		{
			if (m_singleAxisCallback.TryGetValue((int)_type, out var value))
			{
				InputSingleAxisRecordActions?.Invoke(_type, _singleAxis);
				value?.Invoke(_singleAxis);
			}
			if (GuideConst.InputSingleAxisKey2ActionMap.ContainsKey(_type))
			{
				if (eventArgs == null)
				{
					eventArgs = new GuideInputActionArgs();
				}
				eventArgs.Reset();
				eventArgs.inputEventType = GuideConst.InputSingleAxisKey2ActionMap.get_Item(_type);
				eventArgs.singleAxis = _singleAxis;
				ExternalManager.DispatchEvent(EExternalEventType.TriggerInputAction, eventArgs);
			}
		};
		if (Lens.Gameplay.Modules.BigWorld.WorldProxy.IsInitDone() && Lens.Gameplay.Modules.BigWorld.WorldProxy.GetInstance().AllModuleInited)
		{
			InputSingleAxisCache.Add(new BufferSingleAxisInput(type, singleAxis, action));
		}
		else
		{
			action(type, singleAxis);
		}
	}

	public void OnLongKeyEvent(EInputKeyType type, bool isPress, bool isUIOperation = false)
	{
		if (ShouldSuppressMapSwitchRelease(type, isPress))
		{
			InputLog("[InputMap] 吞掉Map切换Disable补发的伪抬起 key={0}", type, InputLogType.Info);
			return;
		}
		if (HandleKeyBlockFrame(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-11] 按键被HandleKeyBlockFrame拦截 Map激活后要卡住特定操作 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (!isUIOperation && !CanPassInput(type))
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-3] 按键被CanPassInput拦截 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (IsInSwitchCD(type) & isPress)
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-4] 按键被SwitchCD拦截 key={0} cdTime={1:F4} curTime={2:F4} delta={3:F4} threshold={4:F4}", type, SingletonMono<InputManager>.p_instance.m_CDTime, Time.time, Time.time - SingletonMono<InputManager>.p_instance.m_CDTime, Time.deltaTime * 2f, InputLogType.Warning);
			}
			return;
		}
		if (IsInDungeonFlowLimit(type) & isPress)
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-8] 按键被DungeonFlowLimit拦截 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (!HasLongKeyEventCallBack(type))
		{
			if ((!isUIOperation & isPress) && type == EInputKeyType.EMainMountRoulette)
			{
				EWorldType valueOrDefault = (AzurWorld.proxyCenter?.curProxy?.proxyType).GetValueOrDefault();
				bool flag = valueOrDefault == EWorldType.Abyss;
				if ((InputLongPressedCache == null || InputLongPressedCache.longClick == type) && MountUtil.CheckMountSystemOpen() && !BlockedByGamepadCombKey(type) && !BlockKeyEventByGamepadFocus(type) && !BlockKeyEventByInputField(type) && (flag || IsWorldBossMountBlocked(valueOrDefault)))
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_unable_scene"));
				}
			}
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-9] 当前有长按操作正在进行 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (InputLongPressedCache != null && InputLongPressedCache.longClick != type)
		{
			if (InputDebugEnabled)
			{
				InputLog("[InputDebug-9] 当前有长按操作正在进行 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
			}
			return;
		}
		if (isPress)
		{
			if (!m_longKeyCallback.TryGetValue((int)type, out var value))
			{
				if (InputDebugEnabled)
				{
					InputLog("[InputDebug-9] 没有长按callback注册 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
				}
				return;
			}
			RemoveLongPressedCache(type, invokeStopCallback: false);
			value.SetCurrentTime(0f);
			if (value.conditionCallBack != null && !value.conditionCallBack())
			{
				if (InputDebugEnabled)
				{
					InputLog("[InputDebug-9] 没有长按conditionCallBack注册 key={0} forbidCount={1} reasons=[{2}]", type, m_ForbidInputReasons.Count, string.Join(",", m_ForbidInputReasons), InputLogType.Warning);
				}
				return;
			}
			if (GuideConst.InputKey2ActionMap.ContainsKey(type))
			{
				if (eventArgs == null)
				{
					eventArgs = new GuideInputActionArgs();
				}
				eventArgs.Reset();
				eventArgs.inputEventType = GuideConst.InputKey2ActionMap.get_Item(type);
				eventArgs.isPress = isPress;
				ExternalManager.DispatchEvent(EExternalEventType.TriggerInputAction, eventArgs);
			}
			InputLongPressedCache = value;
			return;
		}
		if (GuideConst.InputKey2ActionMap.ContainsKey(type))
		{
			if (eventArgs == null)
			{
				eventArgs = new GuideInputActionArgs();
			}
			eventArgs.Reset();
			eventArgs.inputEventType = GuideConst.InputKey2ActionMap.get_Item(type);
			eventArgs.isPress = isPress;
			ExternalManager.DispatchEvent(EExternalEventType.TriggerInputAction, eventArgs);
		}
		RemoveLongPressedCache(type, invokeStopCallback: true);
	}

	public static void OnUITriggerKey(EInputKeyType type, bool isPress)
	{
		bool flag = ignoreLock;
		ignoreLock = true;
		SingletonMono<InputManager>.p_instance.OnKeyEvent(type, isPress, isUIOperation: true);
		ignoreLock = flag;
	}

	public static void OnUITriggerAxis(EInputAxisType type, Vector2 axis)
	{
		bool flag = ignoreLock;
		ignoreLock = true;
		SingletonMono<InputManager>.p_instance.OnAxisEvent(type, axis);
		ignoreLock = flag;
	}

	public static void OnUITriggerSingleAxis(EInputSingleAxisType type, float singleAxis)
	{
		bool flag = ignoreLock;
		ignoreLock = true;
		SingletonMono<InputManager>.p_instance.OnSingleAxisEvent(type, singleAxis);
		ignoreLock = flag;
	}

	public static void HookKey(EInputKeyType type, KeyCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_keyHooks == null)
		{
			SingletonMono<InputManager>.p_instance.m_keyHooks = new Dictionary<int, KeyCallback>();
		}
		if (SingletonMono<InputManager>.p_instance.m_keyHooks.ContainsKey((int)type))
		{
			Dictionary<int, KeyCallback> keyHooks = SingletonMono<InputManager>.p_instance.m_keyHooks;
			int key = (int)type;
			keyHooks.set_Item(key, (KeyCallback)System.Delegate.Remove(keyHooks.get_Item(key), callback));
			keyHooks = SingletonMono<InputManager>.p_instance.m_keyHooks;
			key = (int)type;
			keyHooks.set_Item(key, (KeyCallback)System.Delegate.Combine(keyHooks.get_Item(key), callback));
		}
		else
		{
			SingletonMono<InputManager>.p_instance.m_keyHooks.Add((int)type, callback);
		}
	}

	public static void UnhookKey(EInputKeyType type, KeyCallback callback)
	{
		if (SingletonMono<InputManager>.p_instance.m_keyHooks == null)
		{
			return;
		}
		if (SingletonMono<InputManager>.p_instance.m_keyHooks.ContainsKey((int)type))
		{
			Dictionary<int, KeyCallback> keyHooks = SingletonMono<InputManager>.p_instance.m_keyHooks;
			int key = (int)type;
			keyHooks.set_Item(key, (KeyCallback)System.Delegate.Remove(keyHooks.get_Item(key), callback));
			if (SingletonMono<InputManager>.p_instance.m_keyHooks.get_Item((int)type) == null)
			{
				SingletonMono<InputManager>.p_instance.m_keyHooks.Remove((int)type);
			}
		}
	}

	public static string GetFullStackTrace(Exception ex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (ex != null)
		{
			stringBuilder.AppendLine("Exception Type: " + ex.GetType().FullName);
			stringBuilder.AppendLine("Message: " + ex.Message);
			stringBuilder.AppendLine("StackTrace: " + ex.StackTrace);
			stringBuilder.AppendLine(new string('-', 50));
			ex = ex.InnerException;
		}
		return stringBuilder.ToString();
	}

	private void HandleLongPressedInterrupt()
	{
		BufferLongPressedInput inputLongPressedCache = InputLongPressedCache;
		if (inputLongPressedCache == null || InputKeyCache.Count <= 0)
		{
			return;
		}
		bool flag = false;
		if (inputLongPressedCache.interruptAction != null && inputLongPressedCache.interruptAction.Count > 0)
		{
			for (int i = 0; i < InputKeyCache.Count; i++)
			{
				if (inputLongPressedCache.interruptAction.Contains(InputKeyCache.get_Item(i).type))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			InputKeyCache.Clear();
			return;
		}
		InvokeLongPressedStop(inputLongPressedCache);
		InputLongPressedCache = null;
	}

	private void UpdateLongPressedInput()
	{
		if (InputLongPressedCache != null)
		{
			float deltaTime = Time.deltaTime;
			BufferLongPressedInput inputLongPressedCache = InputLongPressedCache;
			inputLongPressedCache.SetCurrentTime(inputLongPressedCache.currCountTime + deltaTime);
			InvokeLongPressedTick(inputLongPressedCache, inputLongPressedCache.currCountTime);
			if (inputLongPressedCache.currCountTime >= inputLongPressedCache.longClickBounaryTime)
			{
				InvokeLongPressedResult(inputLongPressedCache);
				InputLongPressedCache = null;
			}
		}
	}

	private void RemoveLongPressedCache(EInputKeyType type, bool invokeStopCallback)
	{
		if (InputLongPressedCache == null)
		{
			return;
		}
		BufferLongPressedInput inputLongPressedCache = InputLongPressedCache;
		if (inputLongPressedCache.longClick == type)
		{
			if (invokeStopCallback)
			{
				InvokeLongPressedStop(inputLongPressedCache);
			}
			InputLongPressedCache = null;
		}
	}

	private void InvokeLongPressedTick(BufferLongPressedInput input, float countTime)
	{
		try
		{
			float obj = countTime / input.longClickBounaryTime;
			input.tickEffectCallBack?.Invoke(obj);
		}
		catch (Exception ex)
		{
			MJLog.LogError("InputLongPressed Tick回调报错，请检查对应堆栈:{0}", GetFullStackTrace(ex), ELogModule.Input);
		}
	}

	private void InvokeLongPressedResult(BufferLongPressedInput input)
	{
		try
		{
			input.resultLongCallBack?.Invoke();
		}
		catch (Exception ex)
		{
			MJLog.LogError("InputLongPressed Result回调报错，请检查对应堆栈:{0}", GetFullStackTrace(ex), ELogModule.Input);
		}
	}

	private void InvokeLongPressedStop(BufferLongPressedInput input)
	{
		try
		{
			input.stopLongCallBack?.Invoke();
		}
		catch (Exception ex)
		{
			MJLog.LogError("InputLongPressed Stop回调报错，请检查对应堆栈:{0}", GetFullStackTrace(ex), ELogModule.Input);
		}
	}

	private bool HasKeyEventCallBack(EInputKeyType type)
	{
		int num = 0;
		if (SingletonMono<InputManager>.p_instance.m_keyHooks != null && SingletonMono<InputManager>.p_instance.m_keyHooks.ContainsKey((int)type))
		{
			num++;
		}
		if (SingletonMono<InputManager>.p_instance.m_keyCallback != null && SingletonMono<InputManager>.p_instance.m_keyCallback.ContainsKey((int)type))
		{
			num++;
		}
		return num > 0;
	}

	private bool HasAxisEventCallBack(EInputAxisType type)
	{
		if (SingletonMono<InputManager>.p_instance.m_axisCallback != null)
		{
			if (!SingletonMono<InputManager>.p_instance.m_axisCallback.ContainsKey((int)type))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool HasSingleAxisEventCallBack(EInputSingleAxisType type)
	{
		if (SingletonMono<InputManager>.p_instance.m_singleAxisCallback != null)
		{
			if (!SingletonMono<InputManager>.p_instance.m_singleAxisCallback.ContainsKey((int)type))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool HasLongKeyEventCallBack(EInputKeyType type)
	{
		if (SingletonMono<InputManager>.p_instance.m_longKeyCallback != null)
		{
			if (!SingletonMono<InputManager>.p_instance.m_longKeyCallback.ContainsKey((int)type))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool GetKeyDown(string actionName)
	{
		return TryPollButtonAction(actionName, (InputAction action) => action.WasPressedThisFrame());
	}

	public static bool GetKey(string actionName)
	{
		return TryPollButtonAction(actionName, (InputAction action) => action.IsPressed());
	}

	public static bool GetKeyUp(string actionName)
	{
		return TryPollButtonAction(actionName, (InputAction action) => action.WasReleasedThisFrame());
	}

	private static bool TryPollButtonAction(string actionName, Func<InputAction, bool> poll)
	{
		if (string.IsNullOrEmpty(actionName) || poll == null)
		{
			return false;
		}
		InputAction action = GetAction(actionName);
		if (action == null || !action.enabled)
		{
			return false;
		}
		return poll(action);
	}

	public static void RegisterKeyInputRecord(Action<EInputKeyType, bool> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputKeyRecordActions = (Action<EInputKeyType, bool>)System.Delegate.Combine(inputManager.InputKeyRecordActions, action);
	}

	public static void UnRegisterKeyInputRecord(Action<EInputKeyType, bool> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputKeyRecordActions = (Action<EInputKeyType, bool>)System.Delegate.Remove(inputManager.InputKeyRecordActions, action);
	}

	public static void RegisterAxisInputRecord(Action<EInputAxisType, Vector2> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputAxisRecordActions = (Action<EInputAxisType, Vector2>)System.Delegate.Combine(inputManager.InputAxisRecordActions, action);
	}

	public static void UnRegisterAxisInputRecord(Action<EInputAxisType, Vector2> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputAxisRecordActions = (Action<EInputAxisType, Vector2>)System.Delegate.Remove(inputManager.InputAxisRecordActions, action);
	}

	public static void RegisterSingleAxisInputRecord(Action<EInputSingleAxisType, float> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputSingleAxisRecordActions = (Action<EInputSingleAxisType, float>)System.Delegate.Combine(inputManager.InputSingleAxisRecordActions, action);
	}

	public static void UnRegisterSingleAxisInputRecord(Action<EInputSingleAxisType, float> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputSingleAxisRecordActions = (Action<EInputSingleAxisType, float>)System.Delegate.Remove(inputManager.InputSingleAxisRecordActions, action);
	}

	public static void RegisterCameraInputRecord(Action<Vector3> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputCameraPOVActions = (Action<Vector3>)System.Delegate.Combine(inputManager.InputCameraPOVActions, action);
	}

	public static void UnRegisterCameraInputRecord(Action<Vector3> action)
	{
		InputManager inputManager = SingletonMono<InputManager>.p_instance;
		inputManager.InputCameraPOVActions = (Action<Vector3>)System.Delegate.Remove(inputManager.InputCameraPOVActions, action);
	}
}
