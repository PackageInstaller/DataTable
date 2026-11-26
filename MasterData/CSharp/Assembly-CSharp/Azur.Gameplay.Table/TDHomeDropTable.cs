using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDHomeDropTable : TDBaseTable<TDHomeDropTable, TDHomeDrop, int>
{
	private static IReadOnlyDictionary<int, Dictionary<int, int>> dateMapping;

	private Dictionary<int, int> m_itemId2IdMapping = new Dictionary<int, int>();

	protected override string tableName => "home_drop";

	protected override string fingerprint => "4994ba7f442c21ee9118c8caf65cb04b";

	protected override void ClearExtend()
	{
		m_itemId2IdMapping.Clear();
	}

	private static void Initialize()
	{
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>(32);
		foreach (KeyValuePair<int, TDHomeDrop> item in TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance())
		{
			int itemType = item.Value.itemType;
			List<int> itemId = item.Value.itemId;
			int home_exp = item.Value.home_exp;
			if (!dictionary.TryGetValue(itemType, out var value))
			{
				value = new Dictionary<int, int>();
				dictionary.set_Item(itemType, value);
			}
			foreach (int item2 in itemId)
			{
				if (value.TryGetValue(item2, out var value2))
				{
					if (value2 < home_exp)
					{
						value.set_Item(item2, home_exp);
					}
				}
				else
				{
					value.set_Item(item2, home_exp);
				}
			}
		}
		dateMapping = dictionary;
	}

	public static int GetHomeExpByItemTypeAndItemId(int itemType, int itemId)
	{
		if (dateMapping == null)
		{
			Initialize();
		}
		if (dateMapping.TryGetValue(itemType, out var value) && value.TryGetValue(itemId, out var value2))
		{
			return value2;
		}
		MJLog.LogError("未找到HomeDrop配置的最大经验值，ItemId = {0}, ItemType = {1}", itemId, itemType);
		return 0;
	}

	private static Dictionary<int, int> GetItemId2IdMapping()
	{
		Dictionary<int, int> itemId2IdMapping = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().m_itemId2IdMapping;
		if (itemId2IdMapping.Count <= 0)
		{
			foreach (KeyValuePair<int, TDHomeDrop> item in TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance())
			{
				TDHomeDrop value = item.Value;
				int id = value.id;
				foreach (int item2 in value.itemId)
				{
					itemId2IdMapping.set_Item(item2, id);
				}
			}
		}
		return itemId2IdMapping;
	}

	public static bool IsSurpriseHarvest(int itemId)
	{
		if (GetItemId2IdMapping().TryGetValue(itemId, out var value))
		{
			return TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(value).isSurprise == 1;
		}
		return false;
	}

	protected override TDHomeDrop OnGenData(TDHomeDrop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "itemType", 1 },
			{ "itemId", 2 },
			{ "isSurprise", 3 },
			{ "rate", 4 },
			{ "minValue", 5 },
			{ "maxValue", 6 },
			{ "dropTime", 7 },
			{ "technologyExp", 8 },
			{ "elementTypeId", 9 },
			{ "raceId", 10 },
			{ "dropPath", 11 },
			{ "_note", 12 },
			{ "home_exp", 13 }
		};
	}
}
