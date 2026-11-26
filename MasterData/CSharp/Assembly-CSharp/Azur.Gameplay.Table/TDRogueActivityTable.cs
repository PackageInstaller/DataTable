using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueActivityTable : TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>
{
	protected override string tableName => "rogue_activity";

	protected override string fingerprint => "18636ca68fdf2a6873e05569bcccf9ea";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueActivity OnGenData(TDRogueActivity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "mode", 1 },
			{ "turnId", 2 },
			{ "difficulty", 3 },
			{ "prelevel", 4 },
			{ "unlockCondition", 5 },
			{ "lockTips", 6 },
			{ "name", 7 },
			{ "difficultDec", 8 },
			{ "initialEffectDetails", 9 },
			{ "buffDec", 10 },
			{ "buffId", 11 },
			{ "rogueMapLeft", 12 },
			{ "linerender", 13 },
			{ "enemy", 14 },
			{ "levelPath", 15 }
		};
	}
}
