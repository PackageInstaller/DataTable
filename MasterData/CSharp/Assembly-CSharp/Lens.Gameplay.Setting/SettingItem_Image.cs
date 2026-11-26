using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Setting;

public class SettingItem_Image : SettingItemOptionInt
{
	private readonly string lastImageSetting = "lastImageSetting_{0}";

	public override void ApplyCommon()
	{
		if (value > 1)
		{
			DeviceGradingManager.SetQualityLevel(value - 1);
			string sdkUid = GameSettingManager.sdkUid;
			PlayerPrefsUtility.SetInt(string.Format(lastImageSetting, sdkUid), value);
		}
	}

	public void ApplyInitialQuality()
	{
		if (value > 1)
		{
			Apply();
			return;
		}
		string sdkUid = GameSettingManager.sdkUid;
		string key = string.Format(lastImageSetting, sdkUid);
		int num = ((!PlayerPrefsUtility.HasKey(key)) ? 1 : PlayerPrefsUtility.GetInt(key));
		DeviceGradingManager.SetQualityLevel((num > 1) ? (num - 1) : 0);
	}

	public override void SetValueByPage(int v)
	{
		base.SetValueByPage(v);
		if (v == 1)
		{
			return;
		}
		Dictionary<SettingType, int> subSettingDict = TDOptionDataTotalTable.GetSubSettingDict(v);
		if (subSettingDict != null)
		{
			foreach (KeyValuePair<SettingType, int> item in subSettingDict)
			{
				SettingItemBase settingData = GameSettingManager.GetSettingData(item.Key);
				if (settingData is ISettingValueItem settingValueItem)
				{
					string valueByPageWithString = item.Value.ToString();
					settingValueItem.SetValueByPageWithString(valueByPageWithString);
					settingData?.RefreshUI();
				}
			}
		}
		GameSettingManager.GetSettingData<SettingItem_AntiAliasing>(SettingType.AntiAliasing)?.RefreshValueWithEngine();
		GameSettingManager.GetSettingData<SettingItem_Frame>(SettingType.Frame)?.RefreshValueWithEngine();
	}

	public override int GetDefaultValue()
	{
		int deviceGrade = (int)DeviceGradingManager.deviceGrade;
		deviceGrade++;
		if (AppConfigManager.IsMobilePlatform)
		{
			deviceGrade = 3;
		}
		else
		{
			switch (DeviceGradingManager.deviceGrade)
			{
			case DeviceGradingManager.EDeviceGrade.Low:
				deviceGrade = 2;
				break;
			case DeviceGradingManager.EDeviceGrade.Medium:
			case DeviceGradingManager.EDeviceGrade.High:
				deviceGrade = 3;
				break;
			case DeviceGradingManager.EDeviceGrade.Ultra:
				deviceGrade = 4;
				break;
			}
		}
		return deviceGrade;
	}
}
