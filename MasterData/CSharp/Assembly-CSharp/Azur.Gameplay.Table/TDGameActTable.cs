using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameActTable : TDBaseTable<TDGameActTable, TDGameAct, int>
{
	protected override string tableName => "game_act";

	protected override string fingerprint => "092d573a558682307bcaf9e8c947886b";

	protected override TDGameAct OnGenData(TDGameAct data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "type", 3 },
			{ "timeType", 4 },
			{ "joinStart", 5 },
			{ "joinDuration", 6 },
			{ "condition", 7 },
			{ "sort", 8 },
			{ "value", 9 }
		};
	}
}
