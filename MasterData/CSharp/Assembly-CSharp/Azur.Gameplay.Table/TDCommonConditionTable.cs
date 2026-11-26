using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonConditionTable : TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>
{
	protected override string tableName => "common_condition";

	protected override string fingerprint => "a3e970caf260e19ab4ad6f93781f2691";

	protected override TDCommonCondition OnGenData(TDCommonCondition data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "type", 2 },
			{ "system_unlock", 3 },
			{ "descShow", 4 }
		};
	}
}
