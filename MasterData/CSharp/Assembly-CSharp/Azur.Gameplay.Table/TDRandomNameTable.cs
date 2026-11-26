using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRandomNameTable : TDBaseTable<TDRandomNameTable, TDRandomName, int>
{
	private static int s_lastFirstId = -1;

	private static int s_lastLastId = -1;

	private static readonly Random s_rng = new Random();

	protected override string tableName => "random_name";

	protected override string fingerprint => "008367ee0f79475f64485ec5082e80c8";

	public static string GetOneRandomName()
	{
		List<TDRandomName> list = new List<TDRandomName>();
		List<TDRandomName> list2 = new List<TDRandomName>();
		foreach (KeyValuePair<int, TDRandomName> item in TDBaseTable<TDRandomNameTable, TDRandomName, int>.GetInstance())
		{
			TDRandomName value = item.Value;
			if (value.type == 1)
			{
				list.Add(value);
			}
			else if (value.type == 2)
			{
				list2.Add(value);
			}
		}
		if (list.Count == 0 || list2.Count == 0)
		{
			return string.Empty;
		}
		int index = s_rng.Next(list.Count);
		while (list.Count > 1 && list.get_Item(index).id == s_lastFirstId)
		{
			index = s_rng.Next(list.Count);
		}
		int index2 = s_rng.Next(list2.Count);
		while (list2.Count > 1 && list2.get_Item(index2).id == s_lastLastId)
		{
			index2 = s_rng.Next(list2.Count);
		}
		s_lastFirstId = list.get_Item(index).id;
		s_lastLastId = list2.get_Item(index2).id;
		return list.get_Item(index).nameWords.value + list2.get_Item(index2).nameWords.value;
	}

	protected override void ClearExtend()
	{
		s_lastFirstId = -1;
		s_lastLastId = -1;
	}

	protected override TDRandomName OnGenData(TDRandomName data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "nameWords", 1 },
			{ "type", 2 }
		};
	}
}
