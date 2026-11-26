using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessorySubParameterTable : TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>
{
	protected override string tableName => "accessory_sub_parameter";

	protected override string fingerprint => "e46327a939765e09ca2514cd858997d3";

	public static List<TDAccessorySubParameter> GetSortTplByGroupId(int groupId)
	{
		List<TDAccessorySubParameter> list = new List<TDAccessorySubParameter>();
		foreach (KeyValuePair<int, TDAccessorySubParameter> item in TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance())
		{
			TDAccessorySubParameter value = item.Value;
			if (value.groupId == groupId)
			{
				list.Add(value);
			}
		}
		list.Sort((TDAccessorySubParameter a, TDAccessorySubParameter b) => a.sort.CompareTo(b.sort));
		return list;
	}

	protected override TDAccessorySubParameter OnGenData(TDAccessorySubParameter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "sort", 2 },
			{ "type", 3 },
			{ "parameter", 4 },
			{ "minValue", 5 },
			{ "maxValue", 6 },
			{ "quality", 7 }
		};
	}
}
