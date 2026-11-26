using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessorySubTable : TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>
{
	protected override string tableName => "accessory_sub";

	protected override string fingerprint => "76c9a17a3390e5d0a9f5cf0c9190a54d";

	public static TDAccessorySub? GetTplByGroupIdAndParameter(int groupId, int parameter)
	{
		foreach (KeyValuePair<int, TDAccessorySub> item in TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance())
		{
			TDAccessorySub value = item.Value;
			if (value.groupId == groupId && value.parameter == parameter)
			{
				return value;
			}
		}
		return null;
	}

	protected override TDAccessorySub OnGenData(TDAccessorySub data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "Id", 0 },
			{ "groupId", 1 },
			{ "type", 2 },
			{ "parameter", 3 },
			{ "weight", 4 },
			{ "minValue", 5 },
			{ "maxValue", 6 },
			{ "patternId", 7 }
		};
	}
}
