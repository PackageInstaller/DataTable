using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulTable : TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>
{
	protected override string tableName => "game_events_cul";

	protected override string fingerprint => "3e2ae111afdc7558be2b1d6d5a81acff";

	protected override TDGameEventsCul OnGenData(TDGameEventsCul data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(26)
		{
			{ "Id", 0 },
			{ "trainingDayNum1", 1 },
			{ "trial1", 2 },
			{ "trainingDayNum2", 3 },
			{ "trial2", 4 },
			{ "trainingDayNum3", 5 },
			{ "trial3", 6 },
			{ "actionCount", 7 },
			{ "expeditionCount", 8 },
			{ "defaultStamina", 9 },
			{ "maxStamina", 10 },
			{ "defaultMood", 11 },
			{ "maxAttr", 12 },
			{ "failModifier", 13 },
			{ "successModifier", 14 },
			{ "greatSuccessModifier", 15 },
			{ "sceneID", 16 },
			{ "endless", 17 },
			{ "spawner", 18 },
			{ "defaulthero", 19 },
			{ "herointerimid", 20 },
			{ "petinterimid", 21 },
			{ "maxArchiveCount", 22 },
			{ "taskDungeon", 23 },
			{ "goldscoure", 24 },
			{ "diceamount", 25 }
		};
	}
}
