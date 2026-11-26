using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDStarManualLevelTable : TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>
{
	protected override string tableName => "star_manual_level";

	protected override string fingerprint => "4d6740d51a086a868e313187ae963096";

	protected override TDStarManualLevel OnGenData(TDStarManualLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(21)
		{
			{ "id", 0 },
			{ "starManualId", 1 },
			{ "uiType", 2 },
			{ "position", 3 },
			{ "show", 4 },
			{ "order", 5 },
			{ "name", 6 },
			{ "desc", 7 },
			{ "cost", 8 },
			{ "doubleTime", 9 },
			{ "doubleDesc", 10 },
			{ "open", 11 },
			{ "openDesc", 12 },
			{ "unlockCondition", 13 },
			{ "unlockConditionText", 14 },
			{ "system", 15 },
			{ "point", 16 },
			{ "pic", 17 },
			{ "picBoss", 18 },
			{ "item", 19 },
			{ "monsterId", 20 }
		};
	}
}
