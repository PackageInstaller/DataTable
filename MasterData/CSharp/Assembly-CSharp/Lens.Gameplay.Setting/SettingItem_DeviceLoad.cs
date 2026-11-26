using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.UI.Utility;

namespace Lens.Gameplay.Setting;

public class SettingItem_DeviceLoad : SettingItemFill
{
	public override float GetFillValue(out string leftStr, out string rightStr, out int colorLevel)
	{
		Dictionary<string, string> dictionary = Pool<Dictionary<string, string>>.Get();
		dictionary.Clear();
		foreach (KeyValuePair<SettingType, string> item in SettingConst.deviceLoadSetting)
		{
			SettingType key = item.Key;
			string value = item.Value;
			if (GameSettingManager.GetSettingData(key) is IDeviceLoadSettings deviceLoadSettings && deviceLoadSettings is SettingItemOptionInt settingItemOptionInt)
			{
				int v = (settingItemOptionInt.hasTemp ? settingItemOptionInt.tempValue : settingItemOptionInt.value);
				string qualityString = deviceLoadSettings.GetQualityString(v);
				dictionary.set_Item(value, qualityString);
			}
		}
		float num = DeviceLoadCalculator.CalculateLoadRatio(dictionary);
		float num2 = (float)Math.Round(num * 100f);
		leftStr = $"{num2}%";
		rightStr = string.Empty;
		if (num2 <= 75f)
		{
			colorLevel = 1;
		}
		else if (num2 > 75f && num2 <= 80f)
		{
			colorLevel = 2;
		}
		else
		{
			colorLevel = 3;
		}
		Pool<Dictionary<string, string>>.Release(dictionary);
		return num;
	}
}
