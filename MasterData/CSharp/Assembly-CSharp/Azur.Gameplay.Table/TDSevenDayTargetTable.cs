using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSevenDayTargetTable : TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>
{
	protected override string tableName => "seven_day_target";

	protected override string fingerprint => "16ffc477512656788f07a70313d0e83f";

	protected override TDSevenDayTarget OnGenData(TDSevenDayTarget data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "group", 1 },
			{ "condition", 2 },
			{ "param", 3 },
			{ "reward", 4 },
			{ "jump", 5 },
			{ "desc", 6 },
			{ "sortid", 7 },
			{ "isTop", 8 }
		};
	}
}
