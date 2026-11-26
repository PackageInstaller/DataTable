using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldEventTable : TDBaseTable<TDWorldEventTable, TDWorldEvent, int>
{
	protected override string tableName => "world_event";

	protected override string fingerprint => "948ca41ab5df55b588698e0ffe221542";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldEvent OnGenData(TDWorldEvent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(22)
		{
			{ "id", 0 },
			{ "group", 1 },
			{ "worldMapID", 2 },
			{ "triggerType", 3 },
			{ "conditionID", 4 },
			{ "checkCD", 5 },
			{ "refreshCD", 6 },
			{ "probability", 7 },
			{ "weight", 8 },
			{ "stepCount", 9 },
			{ "blueprintID", 10 },
			{ "dropID", 11 },
			{ "overtime", 12 },
			{ "overtimeResult", 13 },
			{ "resetGroupState", 14 },
			{ "resetSingleState", 15 },
			{ "checkPostion", 16 },
			{ "position", 17 },
			{ "targetGroupId", 18 },
			{ "targetWorldMapId", 19 },
			{ "assetName", 20 },
			{ "targetParamList", 21 }
		};
	}
}
