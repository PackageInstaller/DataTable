using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGuideConditionTable : TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>
{
	protected override string tableName => "guide_condition";

	protected override string fingerprint => "6b2c233823dd4d0b54e260d11d90b9d8";

	protected override TDGuideCondition OnGenData(TDGuideCondition data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "paramType", 2 },
			{ "param", 3 }
		};
	}
}
