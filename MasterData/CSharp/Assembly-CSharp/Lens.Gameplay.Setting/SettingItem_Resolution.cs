using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Utility;
using XLua;

namespace Lens.Gameplay.Setting;

public class SettingItem_Resolution : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		int settingValue = GameSettingManager.GetSettingValue(SettingType.WindowMode, 0);
		int settingValue2 = GameSettingManager.GetSettingValue(SettingType.Resolution, 0);
		bool flag = false;
		if (settingValue != 3)
		{
			TDOptionDataDisplay data = TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetData(settingValue2);
			if (data == default(TDOptionDataDisplay))
			{
				return;
			}
			int horizontalPixels = data.horizontalPixels;
			int verticalPixels = data.verticalPixels;
			flag = ResolutionUtility.SetAndRecordResolution(horizontalPixels, verticalPixels, settingValue - 1);
		}
		else
		{
			ResolutionUtility.GetSystemResolution(out var width, out var height);
			if (GameSettingManager.resolutionInfo.TryGetValue(settingValue2, out var tuple))
			{
				(width, height) = tuple;
			}
			flag = ResolutionUtility.SetAndRecordResolution(width, height, settingValue - 1);
		}
		if (flag)
		{
			SettingUtility.SaveSettingData();
			LuaTable table = LuaManager.GetTable("L_WaterMarkManager");
			if (table != null)
			{
				table.DoAction("refreshAll");
			}
		}
	}

	public override List<SettingUIOption> GetOptions()
	{
		List<SettingUIOption> list = new List<SettingUIOption>();
		if (GameSettingManager.GetSettingValue(SettingType.WindowMode, 0) == 3)
		{
			foreach (KeyValuePair<int, (int, int)> item in GameSettingManager.resolutionInfo)
			{
				int key = item.Key;
				string name = $"{item.Value.Item1}×{item.Value.Item2}";
				list.Add(new SettingUIOption
				{
					index = key,
					name = name
				});
			}
			return list;
		}
		List<SettingUIOption> options = base.GetOptions();
		int maxId = GameSettingManager.GetDeviceCapResolutionId();
		options.RemoveAll((SettingUIOption x) => x.index < maxId);
		return options;
	}

	public override void LoadSaveData(string uid)
	{
		int resolutionData = GameSettingManager.GetResolutionData();
		value = resolutionData;
		InternalSave();
	}

	public override void SaveToLocal()
	{
	}
}
