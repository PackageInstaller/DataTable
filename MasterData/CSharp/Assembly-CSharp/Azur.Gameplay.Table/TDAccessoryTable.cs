using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryTable : TDBaseTable<TDAccessoryTable, TDAccessory, int>
{
	protected override string tableName => "accessory";

	protected override string fingerprint => "191aa87eaabc67c5538806def6b7ede8";

	public static List<TDAccessory> GetTplListBySuitId(int suitId)
	{
		List<TDAccessory> list = new List<TDAccessory>();
		foreach (KeyValuePair<int, TDAccessory> item in TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance())
		{
			TDAccessory value = item.Value;
			if (value.setId == suitId)
			{
				list.Add(value);
			}
		}
		return list;
	}

	protected override TDAccessory OnGenData(TDAccessory data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(22)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "rarity", 2 },
			{ "type", 3 },
			{ "headRank", 4 },
			{ "position", 5 },
			{ "setId", 6 },
			{ "mainAttr", 7 },
			{ "elementAttr", 8 },
			{ "subAttr", 9 },
			{ "subParameter", 10 },
			{ "exp", 11 },
			{ "smelt_point", 12 },
			{ "refreshCost1", 13 },
			{ "refreshCost2", 14 },
			{ "texture", 15 },
			{ "commonItemId", 16 },
			{ "provideLaborExp", 17 },
			{ "desc", 18 },
			{ "way", 19 },
			{ "wayDesc", 20 },
			{ "smeltReturn", 21 }
		};
	}
}
