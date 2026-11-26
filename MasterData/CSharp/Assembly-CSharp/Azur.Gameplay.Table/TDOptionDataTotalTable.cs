using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Setting;

namespace Azur.Gameplay.Table;

public class TDOptionDataTotalTable : TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>
{
	public static Dictionary<EAppPlatform, Dictionary<int, Dictionary<SettingType, int>>> totalImageLevelDict = new Dictionary<EAppPlatform, Dictionary<int, Dictionary<SettingType, int>>>();

	protected override string tableName => "optionData_total";

	protected override string fingerprint => "7d150c6c4d9984f4a876051e3e27a389";

	protected override void ClearExtend()
	{
		base.ClearExtend();
		totalImageLevelDict.Clear();
	}

	public static bool Contains(SettingType type)
	{
		if (AppConfigManager.IsPcPlatform)
		{
			return TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>.GetData((int)type) != default(TDOptionDataTotal);
		}
		return TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>.GetData((int)type) != default(TDOptionDataTotalMobile);
	}

	public static Dictionary<SettingType, int> GetSubSettingDict(int totalLevel)
	{
		if (totalLevel < 2 || totalLevel > 5)
		{
			return null;
		}
		EAppPlatform platform = AppConfigManager.Platform;
		if (!totalImageLevelDict.TryGetValue(platform, out var value))
		{
			value = new Dictionary<int, Dictionary<SettingType, int>>();
			totalImageLevelDict.set_Item(platform, value);
		}
		if (!value.TryGetValue(totalLevel, out var value2))
		{
			value2 = new Dictionary<SettingType, int>();
			value.set_Item(totalLevel, value2);
		}
		if (value2.Count == 0)
		{
			if (platform == EAppPlatform.Standalone)
			{
				foreach (KeyValuePair<int, TDOptionDataTotal> item in TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>.GetInstance())
				{
					int key = item.Key;
					TDOptionDataTotal value3 = item.Value;
					SettingType key2 = (SettingType)key;
					int value4 = 0;
					switch (totalLevel)
					{
					case 2:
						value4 = value3.level2;
						break;
					case 3:
						value4 = value3.level3;
						break;
					case 4:
						value4 = value3.level4;
						break;
					case 5:
						value4 = value3.level5;
						break;
					}
					value2.set_Item(key2, value4);
				}
			}
			else
			{
				foreach (KeyValuePair<int, TDOptionDataTotalMobile> item2 in TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>.GetInstance())
				{
					int key3 = item2.Key;
					TDOptionDataTotalMobile value5 = item2.Value;
					SettingType key4 = (SettingType)key3;
					int value6 = 0;
					switch (totalLevel)
					{
					case 2:
						value6 = value5.level2;
						break;
					case 3:
						value6 = value5.level3;
						break;
					case 4:
						value6 = value5.level4;
						break;
					case 5:
						value6 = value5.level5;
						break;
					}
					value2.set_Item(key4, value6);
				}
			}
		}
		return value2;
	}

	public static Dictionary<int, Dictionary<SettingType, int>> GetTotalImageLevelDict()
	{
		GetSubSettingDict(2);
		GetSubSettingDict(3);
		GetSubSettingDict(4);
		GetSubSettingDict(5);
		EAppPlatform platform = AppConfigManager.Platform;
		return totalImageLevelDict.get_Item(platform);
	}

	protected override TDOptionDataTotal OnGenData(TDOptionDataTotal data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "level2", 1 },
			{ "level3", 2 },
			{ "level4", 3 },
			{ "level5", 4 }
		};
	}
}
