using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using AzurEngine.Events;
using Framework.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI.Utility;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using LitJson;
using MJUnionSDK;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.InputSystem;
using XLua;

namespace Lens.Gameplay.Setting;

public class GameSettingManager : Singleton<GameSettingManager>
{
	[Serializable]
	private class ClientKeyInfo
	{
		public int operate_id;

		public string key_pos;

		public int is_change;
	}

	private static readonly string prefsKeyLastPlayerId = "lastPlayerId";

	private static readonly string prefsKeyLastUid = "lastUid";

	private Dictionary<SettingType, SettingItemBase> allSetting = new Dictionary<SettingType, SettingItemBase>();

	public long lastPlayerId;

	public static bool keyDirty = false;

	private static bool s_shortcutIconRefreshPending;

	public static Dictionary<int, (int, int)> resolutionInfo = new Dictionary<int, (int, int)>();

	public static string lastUid = string.Empty;

	private static string _sdkUid = null;

	public static bool s_skipQualityOverrideOnEnterGame = false;

	private int preWidth;

	private int preHeight;

	private string keyboardLayout;

	private float time;

	private string currentLayoutFingerprint;

	private Dictionary<SettingType, Var> settingSnapShot = new Dictionary<SettingType, Var>();

	private StatisticCameraSettings cameraDefaultReportSnapshot;

	private StatisticGraphicsSettings imageDefaultReportSnapshot;

	private static HashSet<SettingType> imageReportTrigger = new HashSet<SettingType>
	{
		SettingType.Frame,
		SettingType.Image,
		SettingType.WindowMode,
		SettingType.Resolution,
		SettingType.RenderAccuracy,
		SettingType.Shadow,
		SettingType.Module,
		SettingType.AntiAliasing,
		SettingType.VSync,
		SettingType.TextureQuality,
		SettingType.SuperResolution,
		SettingType.DlssLevel,
		SettingType.HeroShadowQuality,
		SettingType.GIQuality,
		SettingType.AOQuality,
		SettingType.ReflectQuality,
		SettingType.DepthOfField,
		SettingType.Bloom,
		SettingType.AOI,
		SettingType.AllySkillOpacity,
		SettingType.GrassQuality,
		SettingType.RetileHlod,
		SettingType.ShadowType,
		SettingType.FrameMobile,
		SettingType.MultiPlayerDensityLevel,
		SettingType.EffectQuality
	};

	private static HashSet<SettingType> colorReportTrigger = new HashSet<SettingType>
	{
		SettingType.Bright,
		SettingType.Saturation,
		SettingType.Contrast
	};

	private static HashSet<SettingType> cameraReportTrigger = new HashSet<SettingType>
	{
		SettingType.CameraSpeed,
		SettingType.SoftCamera,
		SettingType.BattleCameraAlign,
		SettingType.UltimateSkillAnim,
		SettingType.PetSkillAnim,
		SettingType.PetSummonCamera,
		SettingType.PetTogetherSkillCamera
	};

	private static HashSet<SettingType> messageReportTrigger = new HashSet<SettingType> { SettingType.PhysicalPush };

	private const int IMAGE_TAB_CLASS_TYPE = 3;

	public Dictionary<int, string> serverSavings = new Dictionary<int, string>();

	private const float THERMAL_COOLDOWN_SECONDS = 300f;

	private const float THERMAL_STABLE_SECONDS = 180f;

	private float _thermalCooldownEndTime;

	private int _lastAutoThermalLevel = -1;

	private bool _isThermalManualOverride;

	private bool _hasShownThermalWarning;

	private int _thermalStableTimerId;

	private int _thermalDirtyLevel = -1;

	private int _thermalDirtyFromLevel = -1;

	public IReadOnlyDictionary<SettingType, SettingItemBase> AllSetting => allSetting;

	public new static GameSettingManager Instance => Singleton<GameSettingManager>.GetInstance();

	public static string sdkUid
	{
		get
		{
			if (string.IsNullOrEmpty(_sdkUid))
			{
				SetSdkUid();
			}
			if (string.IsNullOrEmpty(_sdkUid))
			{
				return lastUid;
			}
			return _sdkUid;
		}
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		InjectSettingData();
		LoadSaveData(sdkUid);
		if (!string.IsNullOrEmpty(sdkUid))
		{
			SetLastUid(sdkUid);
		}
		InitImageQuality();
		DeviceLoadCalculator.SetReference(GameSettingUtil.GetDeviceLoadDefault());
		GetSettingData(SettingType.Mute)?.Apply();
		GetSettingData(SettingType.Bgm)?.Apply();
		GetSettingData(SettingType.Se)?.Apply();
		GetSettingData(SettingType.Cv)?.Apply();
		GetSettingData(SettingType.AudioOutputType)?.Apply();
		GetSettingData(SettingType.SuperResolution)?.Apply();
		GetSettingData(SettingType.DlssLevel)?.Apply();
		GetSettingData(SettingType.RenderAccuracy)?.Apply();
		ApplyRuntimeSettingPolicy();
		UpdateSource.AddUpdateEventHandler(Tick, "GameSettingManager");
		RegisterThermalListener();
	}

	public override void Dispose()
	{
		s_shortcutIconRefreshPending = false;
		UnRegisterThermalListener();
		base.Dispose();
	}

	public static void InjectSettingData()
	{
		foreach (KeyValuePair<int, TDOptionData> item2 in TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetInstance())
		{
			TDOptionData value = item2.Value;
			if (TDOptionDataTable.isActive(value) == 0)
			{
				continue;
			}
			List<int> clientType = value.clientType;
			int item = (AppConfigManager.IsPcPlatformForUI ? 1 : 2);
			if (!clientType.Contains(item))
			{
				continue;
			}
			int id = value.id;
			if (!Enum.IsDefined(typeof(SettingType), id))
			{
				MJLog.LogError("[Option]缺少对应SettingType枚举{0} (提示用error,不会阻断)", id, ELogModule.Lua);
				continue;
			}
			SettingType settingType = (SettingType)id;
			if (settingType != SettingType.None)
			{
				SettingItemBase settingItemBase = SettingItemFactory.CreateSettingItem(settingType);
				if (settingItemBase == null)
				{
					MJLog.LogError("[Option]缺少对应SettingItem的实现{0} {1} (提示用error,不会阻断)", settingType, id, ELogModule.Lua);
				}
				else
				{
					Instance.allSetting.TryAdd(settingType, settingItemBase);
				}
			}
		}
	}

	public static void OnPlatformSwitch()
	{
		InjectSettingData();
		_ = AzurWorld.playerMgr.myPlayerId;
		DeviceLoadCalculator.SetReference(GameSettingUtil.GetDeviceLoadDefault());
		LoadSaveData(sdkUid);
		ApplyRuntimeSettingPolicy();
	}

	public static void LoadSaveData(string uid)
	{
		if (string.IsNullOrEmpty(uid))
		{
			_ = Macro.IsBattleSimulator;
		}
		GetSettingData<SettingItem_SuperResolution>(SettingType.SuperResolution)?.LoadSaveData(uid);
		foreach (KeyValuePair<SettingType, SettingItemBase> item in Instance.allSetting)
		{
			if (item.Key != SettingType.SuperResolution && item.Value is ISettingValueItem settingValueItem)
			{
				settingValueItem.LoadSaveData(uid);
			}
		}
	}

	private static void InitImageQuality()
	{
		Dictionary<SettingType, int> subSettingDict = TDOptionDataTotalTable.GetSubSettingDict(GetSettingValue(SettingType.Image, 0));
		if (subSettingDict == null)
		{
			return;
		}
		foreach (KeyValuePair<SettingType, int> item in subSettingDict)
		{
			if (GetSettingData(item.Key) is ISettingValueItem settingValueItem)
			{
				string valueWithString = item.Value.ToString();
				settingValueItem.SetValueWithString(valueWithString);
			}
		}
	}

	public static void ForceApplyAllQualitySettings()
	{
		LoadSaveData(sdkUid);
		InitImageQuality();
		GetSettingData<SettingItem_Image>(SettingType.Image)?.ApplyInitialQuality();
		GetSettingData<SettingItem_AntiAliasing>(SettingType.AntiAliasing)?.LoadFirstDefaultData();
		GetSettingData<SettingItem_Frame>(SettingType.Frame)?.LoadFirstDefaultData();
		HashSet<SettingType> hashSet = new HashSet<SettingType>
		{
			SettingType.Text,
			SettingType.Mute,
			SettingType.Bgm,
			SettingType.AudioOutputType,
			SettingType.Se,
			SettingType.Cv,
			SettingType.WindowMode,
			SettingType.Resolution,
			SettingType.RenderAccuracy,
			SettingType.Image
		};
		foreach (KeyValuePair<SettingType, SettingItemBase> item in Instance.allSetting)
		{
			SettingItemBase value = item.Value;
			try
			{
				if (value is ISettingValueItem && !hashSet.Contains(value.settingType) && !GameSettingUtil.isSettingTypeNeedServerSave(item.Key))
				{
					value.Apply();
				}
			}
			catch (Exception)
			{
			}
		}
		s_skipQualityOverrideOnEnterGame = true;
	}

	public static void OnEnterGame()
	{
		SetLastUid(sdkUid);
		SetLastPlayerId(AzurWorld.playerMgr.myPlayerId);
		LoadSaveData(sdkUid);
		if (s_skipQualityOverrideOnEnterGame)
		{
			s_skipQualityOverrideOnEnterGame = false;
			InitJsonKey(sdkUid);
			return;
		}
		InitImageQuality();
		GetSettingData<SettingItem_Image>(SettingType.Image)?.ApplyInitialQuality();
		GetSettingData<SettingItem_AntiAliasing>(SettingType.AntiAliasing)?.LoadFirstDefaultData();
		GetSettingData<SettingItem_Frame>(SettingType.Frame)?.LoadFirstDefaultData();
		HashSet<SettingType> hashSet = new HashSet<SettingType>
		{
			SettingType.Text,
			SettingType.Mute,
			SettingType.Bgm,
			SettingType.AudioOutputType,
			SettingType.Se,
			SettingType.Cv,
			SettingType.WindowMode,
			SettingType.Resolution,
			SettingType.RenderAccuracy,
			SettingType.Image
		};
		foreach (KeyValuePair<SettingType, SettingItemBase> item in Instance.allSetting)
		{
			SettingItemBase value = item.Value;
			if (value is ISettingValueItem && !hashSet.Contains(value.settingType) && !GameSettingUtil.isSettingTypeNeedServerSave(item.Key))
			{
				value.Apply();
			}
		}
		InitJsonKey(sdkUid);
		Instance.OnThermalEnterGame();
		ApplyRuntimeSettingPolicy();
	}

	public static T GetSettingData<T>(SettingType type) where T : SettingItemBase
	{
		Instance.allSetting.TryGetValue(type, out var value);
		return value as T;
	}

	public static SettingItemBase GetSettingData(SettingType type)
	{
		if (Instance.allSetting.TryGetValue(type, out var value))
		{
			return value;
		}
		return null;
	}

	public static void RefreshUI(SettingType type)
	{
		GetSettingData(type)?.RefreshUI();
	}

	internal static void RequestShortcutIconRefresh()
	{
		s_shortcutIconRefreshPending = true;
	}

	private static void FlushShortcutIconRefresh()
	{
		if (s_shortcutIconRefreshPending && LuaManager.IsLuaStarted())
		{
			s_shortcutIconRefreshPending = false;
			LuaTable settingStore = LuaShitManager.SettingStore;
			if (settingStore != null)
			{
				settingStore.DoAction("call", "changeKey");
			}
		}
	}

	public static string GetSettingValueById(int typeId)
	{
		if (!Enum.IsDefined(typeof(SettingType), typeId))
		{
			MJLog.LogError("[Setting]尝试获取的设置枚举不存在 id {0}", typeId);
			return string.Empty;
		}
		return GetSettingValue((SettingType)typeId);
	}

	public static string GetSettingValue(SettingType type)
	{
		SettingItemBase settingData = GetSettingData(type);
		if (settingData != null && settingData is ISettingValueItem settingValueItem)
		{
			return settingValueItem.GetStringValue();
		}
		return string.Empty;
	}

	public static T GetSettingValue<T>(SettingType type, T defaultValue = default(T))
	{
		SettingItemBase settingData = GetSettingData(type);
		if (settingData != null)
		{
			if (settingData is SettingItemBoolean { value: var value })
			{
				if (value is T)
				{
					return (T)((((object)value) is T) ? ((object)value) : null);
				}
			}
			else if (settingData is SettingItemOptionInt { value: var value2 })
			{
				if (value2 is T)
				{
					return (T)((((object)value2) is T) ? ((object)value2) : null);
				}
			}
			else if (settingData is SettingItemSliderInt { value: var value3 })
			{
				if (value3 is T)
				{
					return (T)((((object)value3) is T) ? ((object)value3) : null);
				}
			}
			else if (settingData is SettingItemString { value: var value4 } && value4 is T)
			{
				return (T)(object)((value4 is T) ? value4 : null);
			}
		}
		return defaultValue;
	}

	public static void ApplySetting(SettingType type)
	{
		GetSettingData(type)?.Apply();
	}

	public static void ApplyAllTemp()
	{
		foreach (KeyValuePair<SettingType, SettingItemBase> item in Instance.allSetting)
		{
			if (item.Value is ISettingValueItem { HasTemp: not false } settingValueItem)
			{
				settingValueItem.ApplyTemp();
			}
		}
	}

	public static void ApplySettingOverride(SettingType type, string value)
	{
		if (GetSettingData(type) is ISettingValueItem settingValueItem)
		{
			settingValueItem.ApplyOutSideWithString(value);
		}
	}

	public static void ApplySettingOverride(SettingType type, int value)
	{
		if (GetSettingData(type) is ISettingValueItem settingValueItem)
		{
			if (settingValueItem is SettingItemSliderInt settingItemSliderInt)
			{
				settingItemSliderInt.ApplyOutSide(value);
			}
			else if (settingValueItem is SettingItemOptionInt settingItemOptionInt)
			{
				settingItemOptionInt.ApplyOutSide(value);
			}
			else
			{
				MJLog.LogError("[Setting]ApplySettingOverride value type error {0} {1}", type, value);
			}
		}
	}

	public static void ApplySettingOverride(SettingType type, bool value)
	{
		if (GetSettingData(type) is ISettingValueItem settingValueItem)
		{
			if (settingValueItem is SettingItemBoolean settingItemBoolean)
			{
				settingItemBoolean.ApplyOutSide(value);
			}
			else
			{
				MJLog.LogError("[Setting]ApplySettingOverride value type error {0} {1}", type, value);
			}
		}
	}

	private static void InitJsonKey(string uid)
	{
		InputManager.ReadJson(PlayerPrefsUtility.GetString("settingkey_" + uid));
		SettingKeyMap.SyncGamepadLinkedActions();
	}

	public static void TrySaveKeyJson()
	{
		if (keyDirty)
		{
			keyDirty = false;
			string key = "settingkey_" + sdkUid;
			string value = InputManager.SaveAsJson();
			PlayerPrefsUtility.SetString(key, value);
		}
	}

	public static long GetLastUid()
	{
		string text = PlayerPrefsUtility.GetString(prefsKeyLastUid);
		if (string.IsNullOrEmpty(text))
		{
			return 0L;
		}
		long.TryParse(text, out var result);
		return result;
	}

	private static void SetLastUid(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			lastUid = id;
			PlayerPrefsUtility.SetString(prefsKeyLastUid, id.ToString());
		}
	}

	public static long GetLastPlayerId()
	{
		string text = PlayerPrefsUtility.GetString(prefsKeyLastPlayerId);
		if (string.IsNullOrEmpty(text))
		{
			return 0L;
		}
		long.TryParse(text, out var result);
		return result;
	}

	private static void SetLastPlayerId(long id)
	{
		if (id != 0L)
		{
			PlayerPrefsUtility.SetString(prefsKeyLastPlayerId, id.ToString());
		}
	}

	public static void RefreshVolatileSetting()
	{
		GetSettingData<SettingItem_WindowMode>(SettingType.WindowMode)?.SetValue(ResolutionUtility.s_windowMode + 1);
		SettingItem_Resolution settingData = GetSettingData<SettingItem_Resolution>(SettingType.Resolution);
		if (settingData == null)
		{
			return;
		}
		int num = GetResolutionData();
		if (ResolutionUtility.s_windowMode + 1 != 3)
		{
			int deviceCapResolutionId = GetDeviceCapResolutionId();
			int num2 = Math.Max(num, deviceCapResolutionId);
			if (num2 != num)
			{
				TDOptionDataDisplay data = TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetData(num2);
				if (data != default(TDOptionDataDisplay))
				{
					ResolutionData resolutionData = SettingUtility.GetResolutionData();
					resolutionData.horizontalPixel = data.horizontalPixels;
					resolutionData.verticalPixel = data.verticalPixels;
					resolutionData.displayType = ResolutionUtility.s_windowMode;
					SettingUtility.SaveSettingData();
					num = num2;
				}
			}
		}
		settingData.SetValue(num);
	}

	public static int GetResolutionData(int windowMode = 0)
	{
		if (windowMode == 0)
		{
			windowMode = ResolutionUtility.s_windowMode + 1;
		}
		int num = Screen.width;
		int num2 = Screen.height;
		if (Application.isEditor)
		{
			ResolutionData resolutionData = SettingUtility.GetResolutionData();
			num = resolutionData.horizontalPixel;
			num2 = resolutionData.verticalPixel;
		}
		if (windowMode != 3)
		{
			int result = 1;
			for (int num3 = TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetInstance().count; num3 > 0; num3--)
			{
				TDOptionDataDisplay data = TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetData(num3);
				int horizontalPixels = data.horizontalPixels;
				int verticalPixels = data.verticalPixels;
				if (num <= horizontalPixels || num2 <= verticalPixels)
				{
					result = num3;
					break;
				}
			}
			return result;
		}
		TDOptionDataDisplay data2 = TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetData(TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetInstance().count);
		int horizontalPixels2 = data2.horizontalPixels;
		int verticalPixels2 = data2.verticalPixels;
		ResolutionUtility.GetSystemResolution(out var width, out var height);
		resolutionInfo.Clear();
		Resolution[] resolutions = Screen.resolutions;
		int result2 = 1;
		int num4 = 0;
		for (int i = 1; i < resolutions.Length; i++)
		{
			Resolution res = resolutions[^i];
			bool flag = resolutionInfo.TryGetValue(num4, out var value);
			bool flag2 = false;
			if (flag)
			{
				flag2 = filterResolution(res, value, (width, height));
			}
			if (i == 1 || ((res.width >= horizontalPixels2 && res.height >= verticalPixels2) & flag2))
			{
				num4++;
				resolutionInfo.set_Item(num4, (res.width, res.height));
				if (num <= res.width && num2 <= res.height)
				{
					result2 = num4;
				}
			}
		}
		return result2;
	}

	private static bool filterResolution(Resolution res, (int, int) lastRes, (int, int) sysRes)
	{
		if (res.width == lastRes.Item1 && res.height == lastRes.Item2)
		{
			return false;
		}
		float num = (float)res.height / (float)res.width;
		float num2 = (float)sysRes.Item2 / (float)sysRes.Item1;
		if (Math.Abs(num - num2) / num2 > 0.05f)
		{
			return false;
		}
		return true;
	}

	public static int GetDeviceCapResolutionId()
	{
		int result = 1;
		ResolutionUtility.GetSystemResolution(out var width, out var height);
		foreach (KeyValuePair<int, TDOptionDataDisplay> item in TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetInstance())
		{
			int key = item.Key;
			int horizontalPixels = item.Value.horizontalPixels;
			int verticalPixels = item.Value.verticalPixels;
			if (width >= horizontalPixels && height >= verticalPixels)
			{
				return key;
			}
		}
		return result;
	}

	public void Tick()
	{
		FlushShortcutIconRefresh();
		TickThermal();
		int width = Screen.width;
		int height = Screen.height;
		if (preWidth != 0 && height != 0 && (preWidth != width || preHeight != height))
		{
			OnResolutionChanged();
		}
		preWidth = width;
		preHeight = height;
		time += Time.deltaTime;
		if (!(time >= 2f))
		{
			return;
		}
		time = 0f;
		if (string.IsNullOrEmpty(keyboardLayout))
		{
			keyboardLayout = Keyboard.current.keyboardLayout;
			CheckKeyboardChanged();
		}
		else if (keyboardLayout != Keyboard.current.keyboardLayout)
		{
			keyboardLayout = Keyboard.current.keyboardLayout;
			if (CheckKeyboardChanged())
			{
				ExternalManager.DispatchEvent(EExternalEventType.ControlSchemeChange);
			}
		}
	}

	private void OnResolutionChanged()
	{
		AzurWorld.SettingManager?.Dispatch(ESettingEvent.ResolutionChanged);
		if (!AppConfigManager.IsMobilePlatform)
		{
			if (GetSettingValue(SettingType.SuperResolution, 0) != 1)
			{
				ApplySetting(SettingType.DlssLevel);
			}
			else
			{
				ApplySetting(SettingType.RenderAccuracy);
			}
			RefreshUI(SettingType.RenderAccuracy);
			RefreshUI(SettingType.DlssLevel);
		}
	}

	private static void SetSdkUid()
	{
		if (InfoManager.EnableSdk)
		{
			_sdkUid = MJSDKManager.GetUserDetail()?.uid ?? string.Empty;
		}
		else
		{
			_sdkUid = MJSDKManager.userInfo?.openId ?? string.Empty;
		}
	}

	public static void OnLogOut()
	{
		_sdkUid = null;
	}

	public static void OnLogIn()
	{
		SetSdkUid();
		OnLogInAfterSetUid();
	}

	private static void OnLogInAfterSetUid()
	{
		LoadSaveData(sdkUid);
		lastUid = _sdkUid;
		SetLastUid(sdkUid);
		InitImageQuality();
		GetSettingData(SettingType.Mute)?.Apply();
		GetSettingData(SettingType.Bgm)?.Apply();
		GetSettingData(SettingType.Se)?.Apply();
		GetSettingData(SettingType.Cv)?.Apply();
		GetSettingData(SettingType.SuperResolution)?.Apply();
		GetSettingData(SettingType.RenderAccuracy)?.Apply();
		GetSettingData(SettingType.AudioOutputType)?.Apply();
		ApplyRuntimeSettingPolicy();
	}

	public static bool IsUnder2K()
	{
		if (Screen.height < 1440)
		{
			return Screen.width < 2560;
		}
		return false;
	}

	private bool CheckKeyboardChanged()
	{
		string keyboardFingerprint = GetKeyboardFingerprint();
		if (keyboardFingerprint != currentLayoutFingerprint)
		{
			currentLayoutFingerprint = keyboardFingerprint;
			return true;
		}
		return false;
	}

	private string GetKeyboardFingerprint()
	{
		Keyboard current = Keyboard.current;
		if (current == null)
		{
			return "";
		}
		string displayName = current.qKey.displayName;
		string displayName2 = current.wKey.displayName;
		string displayName3 = current.aKey.displayName;
		string displayName4 = current.zKey.displayName;
		string displayName5 = current.yKey.displayName;
		string displayName6 = current.digit1Key.displayName;
		return displayName + "-" + displayName2 + "-" + displayName3 + "-" + displayName4 + "-" + displayName5 + "-" + displayName6;
	}

	public void CreateSnapshot()
	{
		settingSnapShot.Clear();
		foreach (KeyValuePair<SettingType, SettingItemBase> item in AllSetting)
		{
			SettingType key = item.Key;
			SettingItemBase settingData = GetSettingData(key);
			Var value;
			if (settingData is SettingItemSliderInt settingItemSliderInt)
			{
				value = new Var(settingItemSliderInt.value);
			}
			else if (settingData is SettingItemOptionInt settingItemOptionInt)
			{
				value = new Var(settingItemOptionInt.value);
			}
			else
			{
				if (!(settingData is SettingItemBoolean settingItemBoolean))
				{
					continue;
				}
				value = new Var(settingItemBoolean.value);
			}
			settingSnapShot.set_Item(key, value);
		}
	}

	public HashSet<SettingType> DiffSnapshot()
	{
		HashSet<SettingType> hashSet = new HashSet<SettingType>();
		foreach (KeyValuePair<SettingType, Var> item in settingSnapShot)
		{
			SettingType key = item.Key;
			Var value = item.Value;
			SettingItemBase settingData = GetSettingData(key);
			if (settingData is SettingItemSliderInt settingItemSliderInt)
			{
				if (settingItemSliderInt.value != value.intValue)
				{
					hashSet.Add(key);
				}
			}
			else if (settingData is SettingItemOptionInt settingItemOptionInt)
			{
				if (settingItemOptionInt.value != value.intValue)
				{
					hashSet.Add(key);
				}
			}
			else if (settingData is SettingItemBoolean settingItemBoolean && settingItemBoolean.value != value.boolValue)
			{
				hashSet.Add(key);
			}
		}
		settingSnapShot.Clear();
		return hashSet;
	}

	public void PointLog(HashSet<SettingType> diff)
	{
		if (!AzurWorld.Instance.inGame)
		{
			return;
		}
		if (diff.Overlaps(cameraReportTrigger))
		{
			StatisticCameraSettings statisticCameraSettings = CreateCameraSettingsPointData(1);
			if (!TrySkipCameraManualPointAfterDefault(statisticCameraSettings))
			{
				StatisticPointManager.ToPointLogEvent("camera_setup", statisticCameraSettings);
			}
		}
		if (diff.Overlaps(imageReportTrigger))
		{
			StatisticGraphicsSettings statisticGraphicsSettings = CreateImageSettingsPointData(1);
			if (!TrySkipImageManualPointAfterDefault(statisticGraphicsSettings))
			{
				StatisticPointManager.ToPointLogEvent("image_setup", statisticGraphicsSettings);
			}
		}
		if (diff.Contains(SettingType.Language) || diff.Contains(SettingType.Text))
		{
			StatisticLanguageSet vars = new StatisticLanguageSet
			{
				dubbing_language = ConvertLanguageToPointValue(GetAudioLanguageTag()),
				text_language = ConvertLanguageToPointValue(GetTextLanguageTag()),
				custom_data = string.Empty
			};
			StatisticPointManager.ToPointLogEvent("language_setup", vars);
		}
		if (diff.Overlaps(colorReportTrigger))
		{
			StatisticColorSet vars2 = new StatisticColorSet
			{
				brightness = GetSettingValue(SettingType.Bright, 0),
				saturation = GetSettingValue(SettingType.Saturation, 0),
				contrast = GetSettingValue(SettingType.Contrast, 0),
				custom_data = string.Empty
			};
			StatisticPointManager.ToPointLogEvent("color_setup", vars2);
		}
		if (diff.Contains(SettingType.SmallMap))
		{
			StatisticMiniMapSet vars3 = new StatisticMiniMapSet
			{
				mini_map_type = GetSettingValue(SettingType.SmallMap, 0),
				custom_data = string.Empty
			};
			StatisticPointManager.ToPointLogEvent("client_mini_map", vars3);
		}
		if (diff.Overlaps(messageReportTrigger))
		{
			StatisticClientMessageSet vars4 = new StatisticClientMessageSet
			{
				stamina_message = ConvertBoolToPointValue(Singleton<AppMessageFeedManager>.Instance.GetStaminaFeedNotificationActive())
			};
			StatisticPointManager.ToPointLogEvent("client_message", vars4);
		}
	}

	public static bool IsCameraReportSetting(SettingType type)
	{
		return cameraReportTrigger.Contains(type);
	}

	public static bool IsImageReportSetting(SettingType type)
	{
		return imageReportTrigger.Contains(type);
	}

	public void PointImageDefaultLog()
	{
		if (AzurWorld.Instance.inGame)
		{
			StatisticPointManager.ToPointLogEvent("image_setup", imageDefaultReportSnapshot = CreateImageSettingsPointData(0));
		}
	}

	private static StatisticGraphicsSettings CreateImageSettingsPointData(int setType)
	{
		int intSettingValueOrTemp = GetIntSettingValueOrTemp(SettingType.SuperResolution);
		return new StatisticGraphicsSettings
		{
			set_type = setType,
			image_quality = ConvertImageQualityToPointValue(GetIntSettingValueOrTemp(SettingType.Image)),
			resolution = GetSelectedResolutionPointValue(),
			display_mode = GetIntSettingValueOrTemp(SettingType.WindowMode),
			renderscale = GetIntSettingValueOrTemp(SettingType.RenderAccuracy),
			shader = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.Shadow)),
			modeling = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.Module)),
			antialiasing = ConvertAntiAliasingToPointValue(GetIntSettingValueOrTemp(SettingType.AntiAliasing)),
			unity_quality = GetIntSettingValueOrTemp(SettingType.TextureQuality),
			fps = ConvertFrameToPointValue(),
			role_shader = GetIntSettingValueOrTemp(SettingType.HeroShadowQuality),
			gi = ConvertGIQualityToPointValue(GetIntSettingValueOrTemp(SettingType.GIQuality)),
			ao = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.AOQuality)),
			reflect = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.ReflectQuality)),
			post_process = ((GetIntSettingValueOrTemp(SettingType.DepthOfField) == 2) ? 1 : 0),
			bloom = GetIntSettingValueOrTemp(SettingType.Bloom),
			crowd_dense = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.AOI)),
			grass_dense = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.GrassQuality)),
			teammate_animation = GetIntSettingValueOrTemp(SettingType.AllySkillOpacity),
			visual_effect = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.EffectQuality)),
			ritile = ConvertLevelToZeroBased(GetIntSettingValueOrTemp(SettingType.RetileHlod)),
			shadow_map = ConvertShadowMapToPointValue(GetIntSettingValueOrTemp(SettingType.ShadowType)),
			v_sync = ((GetIntSettingValueOrTemp(SettingType.VSync) == 2) ? 1 : 0),
			super_sampling = ConvertSuperSamplingToPointValue(intSettingValueOrTemp),
			sup_resolution = ((intSettingValueOrTemp != 1) ? GetIntSettingValueOrTemp(SettingType.DlssLevel) : 0),
			custom_data = string.Empty
		};
	}

	private static string GetSelectedResolutionPointValue()
	{
		int intSettingValueOrTemp = GetIntSettingValueOrTemp(SettingType.WindowMode);
		int intSettingValueOrTemp2 = GetIntSettingValueOrTemp(SettingType.Resolution);
		if (intSettingValueOrTemp == 3)
		{
			int item = resolutionInfo.get_Item(intSettingValueOrTemp2).Item1;
			int item2 = resolutionInfo.get_Item(intSettingValueOrTemp2).Item2;
			return StringTool.Format("{0}x{1}", item, item2);
		}
		int horizontalPixels = TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetData(intSettingValueOrTemp2).horizontalPixels;
		int verticalPixels = TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetData(intSettingValueOrTemp2).verticalPixels;
		return StringTool.Format("{0}x{1}", horizontalPixels, verticalPixels);
	}

	private bool TrySkipImageManualPointAfterDefault(StatisticGraphicsSettings imageSet)
	{
		if (imageDefaultReportSnapshot == null)
		{
			return false;
		}
		bool result = IsSameImagePointSetting(imageDefaultReportSnapshot, imageSet);
		imageDefaultReportSnapshot = null;
		return result;
	}

	private static bool IsSameImagePointSetting(StatisticGraphicsSettings left, StatisticGraphicsSettings right)
	{
		if (left.image_quality == right.image_quality && left.resolution == right.resolution && left.display_mode == right.display_mode && left.renderscale == right.renderscale && left.shader == right.shader && left.modeling == right.modeling && left.antialiasing == right.antialiasing && left.unity_quality == right.unity_quality && left.fps == right.fps && left.role_shader == right.role_shader && left.gi == right.gi && left.ao == right.ao && left.reflect == right.reflect && left.post_process == right.post_process && left.bloom == right.bloom && left.crowd_dense == right.crowd_dense && left.grass_dense == right.grass_dense && left.teammate_animation == right.teammate_animation && left.visual_effect == right.visual_effect && left.ritile == right.ritile && left.shadow_map == right.shadow_map && left.v_sync == right.v_sync && left.super_sampling == right.super_sampling && left.sup_resolution == right.sup_resolution)
		{
			return left.custom_data == right.custom_data;
		}
		return false;
	}

	public void PointCameraDefaultLog()
	{
		if (AzurWorld.Instance.inGame)
		{
			StatisticPointManager.ToPointLogEvent("camera_setup", cameraDefaultReportSnapshot = CreateCameraSettingsPointData(0));
		}
	}

	private static StatisticCameraSettings CreateCameraSettingsPointData(int setType)
	{
		return new StatisticCameraSettings
		{
			set_type = setType,
			sensitivity = GetIntSettingValueOrTemp(SettingType.CameraSpeed),
			soft = GetIntSettingValueOrTemp(SettingType.SoftCamera),
			battle_auto_return = ConvertBoolToPointValue(GetBoolSettingValueOrTemp(SettingType.BattleCameraAlign)),
			role_skill = ConvertBoolToPointValue(GetBoolSettingValueOrTemp(SettingType.UltimateSkillAnim)),
			pet_skill = ConvertBoolToPointValue(GetBoolSettingValueOrTemp(SettingType.PetSkillAnim)),
			pet_summon = ConvertBoolToPointValue(GetBoolSettingValueOrTemp(SettingType.PetSummonCamera)),
			pet_combo_attack = ConvertBoolToPointValue(GetBoolSettingValueOrTemp(SettingType.PetTogetherSkillCamera)),
			custom_data = string.Empty
		};
	}

	private bool TrySkipCameraManualPointAfterDefault(StatisticCameraSettings cameraSet)
	{
		if (cameraDefaultReportSnapshot == null)
		{
			return false;
		}
		bool result = IsSameCameraPointSetting(cameraDefaultReportSnapshot, cameraSet);
		cameraDefaultReportSnapshot = null;
		return result;
	}

	private static bool IsSameCameraPointSetting(StatisticCameraSettings left, StatisticCameraSettings right)
	{
		if (left.sensitivity == right.sensitivity && left.soft == right.soft && left.battle_auto_return == right.battle_auto_return && left.role_skill == right.role_skill && left.pet_skill == right.pet_skill && left.pet_summon == right.pet_summon && left.pet_combo_attack == right.pet_combo_attack)
		{
			return left.custom_data == right.custom_data;
		}
		return false;
	}

	private static int ConvertImageQualityToPointValue(int value)
	{
		return Mathf.Max(0, value - 1);
	}

	private static int ConvertLevelToZeroBased(int value)
	{
		return Mathf.Max(0, value - 1);
	}

	private static string ConvertAntiAliasingToPointValue(int value)
	{
		if (AppConfigManager.IsPcPlatform)
		{
			if (value != 2)
			{
				return "0";
			}
			return "TAA";
		}
		return value switch
		{
			2 => "SMAA", 
			3 => "TAA", 
			_ => "0", 
		};
	}

	private static string ConvertFrameToPointValue()
	{
		return (AppConfigManager.IsMobilePlatform ? GetIntSettingValueOrTemp(SettingType.FrameMobile) : GetIntSettingValueOrTemp(SettingType.Frame)) switch
		{
			2 => "60", 
			3 => "99", 
			_ => "30", 
		};
	}

	private static int ConvertGIQualityToPointValue(int value)
	{
		return ConvertLevelToZeroBased(value);
	}

	private static int ConvertShadowMapToPointValue(int value)
	{
		if (!AppConfigManager.IsMobilePlatform)
		{
			return 0;
		}
		if (value != 2)
		{
			return 0;
		}
		return 1;
	}

	private static string ConvertSuperSamplingToPointValue(int value)
	{
		return value switch
		{
			2 => "DLSS", 
			3 => "FSR", 
			4 => "XeSS", 
			_ => "0", 
		};
	}

	private static int GetIntSettingValueOrTemp(SettingType type)
	{
		SettingItemBase settingData = GetSettingData(type);
		if (settingData is SettingItemSliderInt settingItemSliderInt)
		{
			return settingItemSliderInt.GetValueOrTemp();
		}
		if (settingData is SettingItemOptionInt settingItemOptionInt)
		{
			return settingItemOptionInt.GetValueOrTemp();
		}
		return GetSettingValue(type, 0);
	}

	private static bool GetBoolSettingValueOrTemp(SettingType type)
	{
		if (GetSettingData(type) is SettingItemBoolean settingItemBoolean)
		{
			return settingItemBoolean.GetValueOrTemp();
		}
		return GetSettingValue(type, defaultValue: false);
	}

	private static int ConvertBoolToPointValue(bool value)
	{
		if (!value)
		{
			return 0;
		}
		return 1;
	}

	private static string GetAudioLanguageTag()
	{
		int settingValue = GetSettingValue(SettingType.Language, 0);
		SettingConst.audioLanguage.TryGetValue(settingValue, out var value);
		return value;
	}

	private static string GetTextLanguageTag()
	{
		int num = GetSettingValue(SettingType.Text, 0) - 1;
		IReadOnlyList<string> readOnlyList = TDGameTable.GetData("option_language").stringListVal();
		if (num >= 0 && num < readOnlyList.Count)
		{
			return readOnlyList.get_Item(num);
		}
		return "chs";
	}

	private static int ConvertLanguageToPointValue(string languageTag)
	{
		return languageTag switch
		{
			"kr" => 2, 
			"jp" => 3, 
			"en" => 4, 
			_ => 1, 
		};
	}

	public void PointKeyLog(Dictionary<SettingType, string> changeKeySnapShot)
	{
		if (!AzurWorld.Instance.inGame)
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<SettingType, string> item in changeKeySnapShot)
		{
			SettingType key = item.Key;
			string value = item.Value;
			if (!SettingKeyMap.Map.TryGetValue(key, out var value2))
			{
				continue;
			}
			InputAction action = InputManager.GetAction(value2.Action);
			if (action != null)
			{
				string keyEffectiveName = InputManager.GetKeyEffectiveName(action, value2.Index);
				if (value != keyEffectiveName)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		List<ClientKeyInfo> list = new List<ClientKeyInfo>();
		foreach (KeyValuePair<SettingType, string> item2 in changeKeySnapShot)
		{
			SettingType key2 = item2.Key;
			string value3 = item2.Value;
			if (!SettingKeyMap.Map.TryGetValue(key2, out var value4))
			{
				continue;
			}
			InputAction action2 = InputManager.GetAction(value4.Action);
			if (action2 != null)
			{
				string keyEffectiveName2 = InputManager.GetKeyEffectiveName(action2, value4.Index);
				ClientKeyInfo clientKeyInfo = new ClientKeyInfo
				{
					operate_id = (int)key2,
					key_pos = keyEffectiveName2
				};
				if (value3 != keyEffectiveName2)
				{
					clientKeyInfo.is_change = 1;
				}
				else
				{
					clientKeyInfo.is_change = 0;
				}
				list.Add(clientKeyInfo);
			}
		}
		string text = JsonMapper.ToJson(list);
		VarList args = VarList.Get() < text < string.Empty;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EClientKeyboard, args);
	}

	public static bool ShouldHideImageTabByPolicy()
	{
		return RuntimeConfigurationManager.IsCloudGame;
	}

	public static bool IsSettingLocked(SettingType settingType)
	{
		if (ShouldHideImageTabByPolicy() && IsImageCategorySetting(settingType))
		{
			return true;
		}
		if (AppConfigManager.IsCloudGame && (settingType == SettingType.RenderAccuracy || settingType == SettingType.SuperResolution || settingType == SettingType.DlssLevel))
		{
			return true;
		}
		if (settingType == SettingType.Resolution && !string.IsNullOrWhiteSpace(RuntimeConfigurationManager.RuntimeSettingPolicy.quality.fixedResolution))
		{
			return true;
		}
		return false;
	}

	public static bool IsSettingHiddenByPolicy(SettingType settingType)
	{
		if (IsSettingLocked(settingType))
		{
			return true;
		}
		if (RuntimeConfigurationManager.IsCloudGame && (settingType == SettingType.LogoutCurAccount || settingType == SettingType.CloseAccount))
		{
			return true;
		}
		return false;
	}

	public static void ApplyRuntimeSettingPolicy()
	{
		ApplySafeAreaPolicy();
		if (RuntimeConfigurationManager.IsRuntimePolicyActive())
		{
			ApplyFixedResolutionPolicy();
			ValidateAccountPolicy();
			RefreshRuntimePolicyUI();
		}
	}

	private static void ApplySafeAreaPolicy()
	{
		if (RuntimeConfigurationManager.TryGetSafeAreaOverride(out var safeArea))
		{
			UISafeAreaUtility.SetSafeArea(safeArea);
		}
	}

	private static void ApplyFixedResolutionPolicy()
	{
		bool isCloudGame = RuntimeConfigurationManager.IsCloudGame;
		bool flag = RuntimeConfigurationManager.TryGetFixedResolution(out var width, out var height);
		if (!flag && !isCloudGame)
		{
			return;
		}
		if (!flag)
		{
			ResolutionData resolutionData = SettingUtility.GetResolutionData();
			width = resolutionData.horizontalPixel;
			height = resolutionData.verticalPixel;
		}
		int num = (isCloudGame ? 1 : GetSettingValue(SettingType.WindowMode, 0));
		int windowMode = ((!isCloudGame) ? (num - 1) : 0);
		if (isCloudGame ? ResolutionUtility.SetAndRecordRuntimeResolution(width, height) : ResolutionUtility.SetAndRecordResolution(width, height, windowMode))
		{
			SettingUtility.SaveSettingData();
			if (isCloudGame)
			{
				GetSettingData<SettingItem_WindowMode>(SettingType.WindowMode)?.SetValue(1);
			}
			SettingItem_Resolution settingData = GetSettingData<SettingItem_Resolution>(SettingType.Resolution);
			if (settingData != null)
			{
				settingData.SetValue(GetResolutionData(num));
				settingData.RefreshUI();
			}
		}
	}

	private static void ValidateAccountPolicy()
	{
		if (RuntimeConfigurationManager.IsCloudGame && !HasRuntimeAccountInfo())
		{
			MJLog.LogError("[Option]runtimeSettingPolicy禁用账号功能时，未找到可用账号信息（openId/sdkUid为空）");
		}
	}

	private static bool HasRuntimeAccountInfo()
	{
		if (!string.IsNullOrEmpty(MJSDKManager.userInfo?.openId))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(sdkUid))
		{
			return true;
		}
		return false;
	}

	private static void RefreshRuntimePolicyUI()
	{
		if (Instance != null)
		{
			foreach (KeyValuePair<SettingType, SettingItemBase> item in Instance.AllSetting)
			{
				if (IsSettingHiddenByPolicy(item.Key) || IsSettingLocked(item.Key))
				{
					RefreshUI(item.Key);
				}
			}
		}
		RefreshUI(SettingType.LogoutCurAccount);
		RefreshUI(SettingType.CloseAccount);
		RefreshUI(SettingType.Resolution);
	}

	private static bool IsImageCategorySetting(SettingType settingType)
	{
		TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)settingType);
		if (data != default(TDOptionData))
		{
			return data.optionclassification1 == 3;
		}
		return false;
	}

	public void SyncServerSettings(GameClientSetting setting)
	{
		serverSavings.Clear();
		if (setting != null && setting.entries != null)
		{
			foreach (GameClientSetting.SettingEntry entry in setting.entries)
			{
				string key = entry.key;
				string val = entry.val;
				if (int.TryParse(key, out var result))
				{
					serverSavings.set_Item(result, val);
				}
			}
		}
		ApplyServerSettings();
	}

	public static void TrySaveServerSettings(HashSet<SettingType> changedType)
	{
		if (!AzurWorld.Instance.inGame || changedType == null || changedType.Count == 0)
		{
			return;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (SettingType item in changedType)
		{
			if (GameSettingUtil.isSettingTypeNeedServerSave(item))
			{
				string settingValue = GetSettingValue(item);
				if (!string.IsNullOrEmpty(settingValue))
				{
					dictionary.set_Item((int)item, settingValue);
				}
			}
		}
		foreach (KeyValuePair<int, string> item2 in dictionary)
		{
			int key = item2.Key;
			Instance.serverSavings.set_Item(key, item2.Value);
		}
		List<GameClientSetting.SettingEntry> list = ListPool2<GameClientSetting.SettingEntry>.Get();
		foreach (KeyValuePair<int, string> serverSaving in Instance.serverSavings)
		{
			GameClientSetting.SettingEntry settingEntry = new GameClientSetting.SettingEntry();
			settingEntry.key = serverSaving.Key.ToString();
			settingEntry.val = serverSaving.Value;
			list.Add(settingEntry);
		}
		GameClientSetting gameClientSetting = new GameClientSetting();
		gameClientSetting.entries.AddRange(list);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetSetting, gameClientSetting);
		list.Clear();
		ListPool2<GameClientSetting.SettingEntry>.Release(list);
	}

	public static void ApplyServerSettings()
	{
		foreach (KeyValuePair<SettingType, SettingItemBase> item in Singleton<GameSettingManager>.GetInstance().allSetting)
		{
			if (!(item.Value is ISettingValueItem settingValueItem))
			{
				continue;
			}
			SettingType key = item.Key;
			if (GameSettingUtil.isSettingTypeNeedServerSave(item.Key))
			{
				if (Singleton<GameSettingManager>.GetInstance().serverSavings.TryGetValue((int)key, out var value) && !string.IsNullOrEmpty(value))
				{
					settingValueItem?.SetValueWithString(value);
					settingValueItem?.SaveToLocal();
				}
				ApplySetting(item.Key);
			}
		}
	}

	public static int GetCustomValueInt(SettingType type, int defaultValue = 0)
	{
		if (Singleton<GameSettingManager>.GetInstance().serverSavings.TryGetValue((int)type, out var value) && !string.IsNullOrEmpty(value) && int.TryParse(value, out var result))
		{
			return result;
		}
		return defaultValue;
	}

	public static void SetCustomValueInt(SettingType type, int value)
	{
		Singleton<GameSettingManager>.GetInstance().serverSavings.set_Item((int)type, value.ToString());
	}

	private void RegisterThermalListener()
	{
		EngineEventManager.RemoveListener<EngineEvents.ThermalStatusChanged>(OnThermalStatusChanged);
		EngineEventManager.AddListener<EngineEvents.ThermalStatusChanged>(OnThermalStatusChanged);
	}

	private void UnRegisterThermalListener()
	{
		EngineEventManager.RemoveListener<EngineEvents.ThermalStatusChanged>(OnThermalStatusChanged);
		CancelThermalStableCheck();
		_thermalDirtyLevel = -1;
		_thermalDirtyFromLevel = -1;
	}

	private bool CheckThermalManualOverride()
	{
		if (_isThermalManualOverride)
		{
			return true;
		}
		if (_lastAutoThermalLevel < 0)
		{
			return false;
		}
		SettingItem_Image settingData = GetSettingData<SettingItem_Image>(SettingType.Image);
		if (settingData != null && settingData.value != _lastAutoThermalLevel)
		{
			_isThermalManualOverride = true;
			CancelThermalStableCheck();
			return true;
		}
		return false;
	}

	private void OnThermalStatusChanged(EngineEvents.ThermalStatusChanged levels)
	{
		if (!AzurWorld.Instance.inGame || GetSettingData<SettingItem_Image>(SettingType.Image) == null)
		{
			return;
		}
		SettingItem_AutoQuality settingData = GetSettingData<SettingItem_AutoQuality>(SettingType.AutoQuality);
		if (settingData != null && settingData.value != 1 && !CheckThermalManualOverride())
		{
			if (levels.level == ThermalLevel.Overheated)
			{
				CancelThermalStableCheck();
				TriggerDownShift();
			}
			else if (levels.level == ThermalLevel.Normal)
			{
				StartThermalStableCheck();
			}
		}
	}

	public void CancelThermalStableCheck()
	{
		TimerMgr.instance.Stop(_thermalStableTimerId);
		_thermalStableTimerId = 0;
	}

	private void StartThermalStableCheck()
	{
		if (_lastAutoThermalLevel == 2 || _thermalDirtyLevel == 2)
		{
			CancelThermalStableCheck();
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float num = realtimeSinceStartup + 180f;
			float interval = ((num > _thermalCooldownEndTime) ? (num - realtimeSinceStartup) : (_thermalCooldownEndTime - realtimeSinceStartup));
			_thermalStableTimerId = TimerMgr.instance.Once(OnThermalStableElapsed, interval, "ThermalStable");
		}
	}

	private void OnThermalStableElapsed(float dt)
	{
		_thermalStableTimerId = 0;
		if (!CheckThermalManualOverride())
		{
			TriggerUpShift();
		}
	}

	public void TriggerUpShift()
	{
		_thermalDirtyFromLevel = GetSettingData<SettingItem_Image>(SettingType.Image)?.value ?? (-1);
		_thermalDirtyLevel = 3;
	}

	public void TriggerDownShift()
	{
		_thermalDirtyFromLevel = GetSettingData<SettingItem_Image>(SettingType.Image)?.value ?? (-1);
		_thermalDirtyLevel = 2;
		_thermalCooldownEndTime = Time.realtimeSinceStartup + 300f;
	}

	public void TickThermal()
	{
		if (_thermalDirtyLevel < 0 || !AzurWorld.Instance.inGame)
		{
			return;
		}
		if (CheckThermalManualOverride())
		{
			_thermalDirtyLevel = -1;
			_thermalDirtyFromLevel = -1;
		}
		else
		{
			if (UIManager.IsPageShowed("pageOption"))
			{
				return;
			}
			SettingItem_Image settingData = GetSettingData<SettingItem_Image>(SettingType.Image);
			if (settingData != null && _thermalDirtyFromLevel >= 0 && settingData.value != _thermalDirtyFromLevel)
			{
				_isThermalManualOverride = true;
				_thermalDirtyLevel = -1;
				_thermalDirtyFromLevel = -1;
				CancelThermalStableCheck();
				return;
			}
			SettingItem_AutoQuality settingData2 = GetSettingData<SettingItem_AutoQuality>(SettingType.AutoQuality);
			if (settingData2 == null)
			{
				if (!Application.isEditor)
				{
					_thermalDirtyLevel = -1;
					_thermalDirtyFromLevel = -1;
					CancelThermalStableCheck();
					return;
				}
			}
			else if (settingData2.value == 1)
			{
				_thermalDirtyLevel = -1;
				_thermalDirtyFromLevel = -1;
				CancelThermalStableCheck();
				return;
			}
			int thermalDirtyLevel = _thermalDirtyLevel;
			_thermalDirtyLevel = -1;
			_thermalDirtyFromLevel = -1;
			ForceSetImageQuality(thermalDirtyLevel);
			_lastAutoThermalLevel = thermalDirtyLevel;
			if (thermalDirtyLevel == 2 && !_hasShownThermalWarning)
			{
				_hasShownThermalWarning = true;
				AzurWorld.FlymsgManager.Enqueue("autoSubQuality_flyMsg", null);
			}
		}
	}

	private void ForceSetImageQuality(int level)
	{
		Dictionary<int, Dictionary<SettingType, int>> totalImageLevelDict = TDOptionDataTotalTable.GetTotalImageLevelDict();
		SettingItem_Image settingData = GetSettingData<SettingItem_Image>(SettingType.Image);
		if (settingData != null)
		{
			if (settingData.value == level)
			{
				return;
			}
			settingData.SetValue(level);
			settingData.Apply();
		}
		if (totalImageLevelDict.TryGetValue(level, out var value))
		{
			foreach (KeyValuePair<SettingType, int> item in value)
			{
				SettingType key = item.Key;
				int value2 = item.Value;
				SettingItemBase settingData2 = GetSettingData(key);
				if (settingData2 is ISettingValueItem settingValueItem)
				{
					string valueWithString = value2.ToString();
					settingValueItem.SetValueWithString(valueWithString);
					settingData2.Apply();
				}
			}
		}
		GetSettingData<SettingItem_AntiAliasing>(SettingType.AntiAliasing)?.RefreshValueWithEngine();
		GetSettingData<SettingItem_Frame>(SettingType.Frame)?.RefreshValueWithEngine();
	}

	private void OnThermalEnterGame()
	{
		_thermalCooldownEndTime = 0f;
		_lastAutoThermalLevel = -1;
		_hasShownThermalWarning = false;
		_thermalDirtyLevel = -1;
		_isThermalManualOverride = false;
		_thermalDirtyFromLevel = -1;
		CancelThermalStableCheck();
		TriggerThermalCheck();
	}

	public void TriggerThermalCheck()
	{
		ThermalStatus? thermalStatus = SingletonMono<ThermalManager>.Instance?.GetCurrentThermalStatus();
		bool flag = thermalStatus.HasValue;
		bool flag2;
		if (flag)
		{
			if (thermalStatus.HasValue)
			{
				ThermalStatus valueOrDefault = thermalStatus.GetValueOrDefault();
				if ((uint)(valueOrDefault - 3) <= 3u)
				{
					flag2 = true;
					goto IL_0049;
				}
			}
			flag2 = false;
			goto IL_0049;
		}
		goto IL_004c;
		IL_0049:
		flag = flag2;
		goto IL_004c;
		IL_004c:
		if (flag)
		{
			OnThermalStatusChanged(new EngineEvents.ThermalStatusChanged
			{
				level = ThermalLevel.Overheated
			});
		}
	}
}
