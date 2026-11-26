using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJourneyTaskTargetTable : TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>
{
	protected override string tableName => "journey_task_target";

	protected override string fingerprint => "623347b0b67caa7c8746dd8b55b33380";

	protected override TDJourneyTaskTarget OnGenData(TDJourneyTaskTarget data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
		{
			{ "id", 0 },
			{ "condition", 1 },
			{ "targetParam", 2 },
			{ "name", 3 },
			{ "desc", 4 },
			{ "guideDesc", 5 },
			{ "pic", 6 },
			{ "jumpId", 7 },
			{ "traceType", 8 },
			{ "traceParam", 9 },
			{ "traceCondition", 10 },
			{ "traceDesc", 11 },
			{ "reward", 12 },
			{ "completePoint", 13 },
			{ "hud_special_icon", 14 },
			{ "hud_desc", 15 },
			{ "isAutoGetReward", 16 },
			{ "waitNodeId", 17 },
			{ "guides_jumpid", 18 }
		};
	}
}
