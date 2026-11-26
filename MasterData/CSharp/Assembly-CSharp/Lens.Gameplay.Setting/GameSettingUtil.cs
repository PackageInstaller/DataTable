using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Option;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Setting;

public static class GameSettingUtil
{
	private static int numCacheCount = 15;

	private static string[] numStrCache = Array.Empty<string>();

	private const int COMMON_TEXT_BOX_TYPE_RENAME = 1;

	private static bool _isInCDKCD;

	public static void SetTempRenderScale(string v)
	{
		GameSettingManager.ApplySettingOverride(SettingType.RenderAccuracy, v);
	}

	public static void RevertRenderScale()
	{
		GameSettingManager.ApplySetting(SettingType.RenderAccuracy);
	}

	public static void RevertMute()
	{
		GameSettingManager.ApplySetting(SettingType.Mute);
	}

	public static void SetCaptureSetting()
	{
		GameSettingManager.ApplySettingOverride(SettingType.Bright, "50");
		GameSettingManager.ApplySettingOverride(SettingType.Saturation, "50");
		GameSettingManager.ApplySettingOverride(SettingType.Contrast, "50");
		DeviceGradingManager.SetQualityValue("RenderScale", 1f.ToString());
	}

	public static void RevertCaptureSetting()
	{
		GameSettingManager.ApplySetting(SettingType.Bright);
		GameSettingManager.ApplySetting(SettingType.Saturation);
		GameSettingManager.ApplySetting(SettingType.Contrast);
		RevertRenderScale();
		GameSettingManager.ApplySetting(SettingType.DlssLevel);
	}

	public static void SetHighestQuality()
	{
		int key = (AppConfigManager.IsPcPlatform ? 5 : 4);
		if (!TDOptionDataTotalTable.GetTotalImageLevelDict().TryGetValue(key, out var value))
		{
			return;
		}
		foreach (KeyValuePair<SettingType, int> item in value)
		{
			SettingType key2 = item.Key;
			int value2 = item.Value;
			GameSettingManager.ApplySettingOverride(key2, value2);
		}
	}

	public static void RevertQuality()
	{
		int key = (AppConfigManager.IsPcPlatform ? 5 : 4);
		if (!TDOptionDataTotalTable.GetTotalImageLevelDict().TryGetValue(key, out var value))
		{
			return;
		}
		foreach (KeyValuePair<SettingType, int> item in value)
		{
			GameSettingManager.ApplySetting(item.Key);
		}
	}

	public static void SetLowestQuality()
	{
		int num = 1;
		GameSettingManager.ApplySettingOverride(SettingType.Image, num);
		if (!TDOptionDataTotalTable.GetTotalImageLevelDict().TryGetValue(num, out var value))
		{
			return;
		}
		foreach (KeyValuePair<SettingType, int> item in value)
		{
			SettingType key = item.Key;
			int value2 = item.Value;
			GameSettingManager.ApplySettingOverride(key, value2);
		}
	}

	public static void RevertLastQuality()
	{
		GameSettingManager.ApplySetting(SettingType.Image);
		GameSettingManager.ApplySetting(SettingType.AntiAliasing);
		int key = (AppConfigManager.IsPcPlatform ? 5 : 4);
		if (!TDOptionDataTotalTable.GetTotalImageLevelDict().TryGetValue(key, out var value))
		{
			return;
		}
		foreach (KeyValuePair<SettingType, int> item in value)
		{
			GameSettingManager.ApplySetting(item.Key);
		}
	}

	public static string InternNum(int num)
	{
		if (num >= 0 && num < numStrCache.Length)
		{
			return numStrCache[num];
		}
		if (numStrCache.Length < numCacheCount)
		{
			int num2 = numStrCache.Length;
			Array.Resize(ref numStrCache, numCacheCount);
			for (int i = num2; i < numCacheCount; i++)
			{
				numStrCache[i] = i.ToString();
			}
			if (num >= 0 && num < numStrCache.Length)
			{
				return numStrCache[num];
			}
		}
		return num.ToString();
	}

	public static int CalCurImageLevel()
	{
		foreach (KeyValuePair<int, Dictionary<SettingType, int>> item in TDOptionDataTotalTable.GetTotalImageLevelDict())
		{
			int key = item.Key;
			Dictionary<SettingType, int> value = item.Value;
			bool flag = true;
			bool flag2 = false;
			foreach (KeyValuePair<SettingType, int> item2 in value)
			{
				SettingType key2 = item2.Key;
				TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)key2);
				if (data == default(TDOptionData) || TDOptionDataTable.IsShow(data) == 0)
				{
					continue;
				}
				int value2 = item2.Value;
				SettingItemBase settingData = GameSettingManager.GetSettingData(key2);
				if (settingData == null)
				{
					continue;
				}
				int num = -1;
				if (settingData is SettingItemOptionInt settingItemOptionInt)
				{
					num = settingItemOptionInt.GetValueOrTemp();
					flag2 = true;
					if (num != value2)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag & flag2)
			{
				return key;
			}
		}
		return 1;
	}

	public static Dictionary<string, string> GetDeviceLoadDefault()
	{
		if (AppConfigManager.IsPcPlatform)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<SettingType, string> item in SettingConst.deviceLoadSetting)
		{
			SettingType key = item.Key;
			string value = item.Value;
			if (GameSettingManager.GetSettingData(key) is SettingItemOptionInt settingItemOptionInt && settingItemOptionInt is IDeviceLoadSettings deviceLoadSettings)
			{
				int defaultValue = settingItemOptionInt.GetDefaultValue();
				string qualityString = deviceLoadSettings.GetQualityString(defaultValue);
				dictionary.set_Item(value, qualityString.ToString());
			}
		}
		return dictionary;
	}

	public static bool isSettingTypeNeedServerSave(SettingType type)
	{
		return TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetData(TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)type).optionclassification1).datastorage == 1;
	}

	public static void OpenCDKTextBox()
	{
		_isInCDKCD = false;
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("txtTitle", TDWordsTable.GetValue("ui_cdkey_1"));
		luaOptions.Set("placeHolder", TDWordsTable.GetValue("ui_cdkey_2"));
		luaOptions.Set("tip", "");
		luaOptions.Set("limit", 20);
		luaOptions.Set("textBoxType", 1);
		luaOptions.Set("keepPageOpen", val: true);
		luaOptions.Set("notNewLine", val: true);
		luaOptions.Set("clearText", val: true);
		luaOptions.Set<string, Action<string>>("confirmCallback", OnCDKConfirm);
		luaOptions.Set<string, Action>("cancelCallback", () =>
		{
			UIManager.Close("pageCommonTextBox");
		});
		GameUtil.ShowNormalTextBox(luaOptions);
	}

	private static void OnCDKConfirm(string txt)
	{
		if (!string.IsNullOrEmpty(txt))
		{
			if (_isInCDKCD)
			{
				AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_cdkey_3");
				return;
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoExchangeGiftCode, new CSExchangeGiftCode
			{
				code = txt
			}, (int errorCode, object msgData) =>
			{
			});
			BeginCDKCooldown();
		}
	}

	private static async UniTask BeginCDKCooldown()
	{
		if (!_isInCDKCD)
		{
			_isInCDKCD = true;
			await UniTask.Delay(1500);
			_isInCDKCD = false;
		}
	}

	public static void ShowCDKResult(uint code)
	{
		string text = code switch
		{
			0u => "ui_cdkey_result_1", 
			1u => "ui_cdkey_result_2", 
			2u => "ui_cdkey_result_4", 
			3u => "ui_cdkey_result_6", 
			4u => "ui_cdkey_result_5", 
			_ => "", 
		};
		string txtContent = (string.IsNullOrEmpty(text) ? "" : TDWordsTable.GetValue(text));
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtTitle = TDWordsTable.GetValue("ui_cdkey_1"),
			txtContent = txtContent,
			hideCancel = true
		});
	}

	public static void OpenPageOptionCoexist()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.mode = EUIMode.Coexist;
		luaOptions.displayMode = EUIDisplay.HalfScene;
		UIManager.Open<PageOption>(luaOptions);
	}
}
