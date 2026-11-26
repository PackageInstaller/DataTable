using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public class TDAccessoryLevelTable : TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>
{
	private Dictionary<int, Dictionary<int, int>> m_subAttLevelDic;

	protected override string tableName => "accessory_level";

	protected override string fingerprint => "79cfdc070388e514591c61df9058cdf4";

	private void EnsureSubAttLevelDic()
	{
		if (m_subAttLevelDic != null)
		{
			return;
		}
		m_subAttLevelDic = new Dictionary<int, Dictionary<int, int>>();
		foreach (KeyValuePair<int, TDAccessoryLevel> item in TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance())
		{
			TDAccessoryLevel value = item.Value;
			if (value.unlock_entry > 0)
			{
				if (!m_subAttLevelDic.TryGetValue(value.rarity, out var value2))
				{
					value2 = new Dictionary<int, int>();
					m_subAttLevelDic.set_Item(value.rarity, value2);
				}
				if (!value2.TryGetValue(value.unlock_entry, out var value3) || value.level < value3)
				{
					value2.set_Item(value.unlock_entry, value.level);
				}
			}
		}
	}

	public static TDAccessoryLevel? GetTplByAccessoryIdAndLevel(int accessoryId, int level)
	{
		foreach (KeyValuePair<int, TDAccessoryLevel> item in TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance())
		{
			TDAccessoryLevel value = item.Value;
			if (value.accessoryId == accessoryId && value.level == level)
			{
				return value;
			}
		}
		return null;
	}

	public static int GetUnlockEntry(TDAccessoryLevel? tpl)
	{
		if (!tpl.HasValue)
		{
			return 0;
		}
		return tpl.Value.unlock_entry;
	}

	public static int GetLevelBySubAttIndex(int rarity, int index)
	{
		TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().EnsureSubAttLevelDic();
		if (TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().m_subAttLevelDic.TryGetValue(rarity, out var value) && value.TryGetValue(index, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public static int GetMaxLevelByAccessoryId(int accessoryId)
	{
		int num = 0;
		foreach (KeyValuePair<int, TDAccessoryLevel> item in TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance())
		{
			TDAccessoryLevel value = item.Value;
			if (value.accessoryId == accessoryId && value.level > num)
			{
				num = value.level;
			}
		}
		return num;
	}

	public static List<List<int>> GetAccessoryReturnReward(int accessoryId, int level)
	{
		TDAccessoryLevel? tplByAccessoryIdAndLevel = GetTplByAccessoryIdAndLevel(accessoryId, level);
		if (!tplByAccessoryIdAndLevel.HasValue || string.IsNullOrEmpty(tplByAccessoryIdAndLevel.Value.return_item))
		{
			return new List<List<int>>();
		}
		return Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetVString(tplByAccessoryIdAndLevel.Value.rowOffset, 6));
	}

	protected override TDAccessoryLevel OnGenData(TDAccessoryLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "Id", 0 },
			{ "accessoryId", 1 },
			{ "rarity", 2 },
			{ "level", 3 },
			{ "slot", 4 },
			{ "item", 5 },
			{ "return_item", 6 },
			{ "unlock_entry", 7 },
			{ "smelt_point", 8 }
		};
	}
}
