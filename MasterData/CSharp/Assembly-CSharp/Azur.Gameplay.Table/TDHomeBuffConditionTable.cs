using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuffConditionTable : TDBaseTable<TDHomeBuffConditionTable, TDHomeBuffCondition, int>
{
	protected override string tableName => "home_buff_condition";

	protected override string fingerprint => "7aaab6fec930ce0ee50aa0f9c89c9a12";

	protected override TDHomeBuffCondition OnGenData(TDHomeBuffCondition data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(1) { { "id", 0 } };
	}
}
