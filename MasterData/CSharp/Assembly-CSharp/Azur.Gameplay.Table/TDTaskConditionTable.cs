using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskConditionTable : TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>
{
	protected override string tableName => "task_condition";

	protected override string fingerprint => "b6fdb70e4b34bca96af6d7b52ee254cb";

	protected override void ClearExtend()
	{
	}

	protected override TDTaskCondition OnGenData(TDTaskCondition data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "condition", 1 },
			{ "param", 2 },
			{ "formulaId", 3 },
			{ "guideParam", 4 },
			{ "guideCondition", 5 },
			{ "guideDesc", 6 },
			{ "commonJump", 7 },
			{ "jumpDesc", 8 }
		};
	}
}
