using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRepeatEventLevelTable : TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>
{
	protected override string tableName => "repeat_event_level";

	protected override string fingerprint => "5382958fdb4b85d3e0cf0b1a480e0ad8";

	protected override TDRepeatEventLevel OnGenData(TDRepeatEventLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "id", 0 },
			{ "group", 1 },
			{ "preLevel", 2 },
			{ "preLevelDiff", 3 },
			{ "type", 4 },
			{ "iconNum", 5 },
			{ "firstDrop", 6 },
			{ "firstDropShow", 7 },
			{ "fightLimitNum", 8 },
			{ "isRankOpen", 9 },
			{ "normalDungeonId", 10 },
			{ "normalName", 11 },
			{ "normalDesc", 12 },
			{ "normalExtraDropNum", 13 },
			{ "normalExtraDrop", 14 },
			{ "normalExtraDropShow", 15 },
			{ "isFreeChestNormal", 16 },
			{ "isHardOpen", 17 },
			{ "hardDungeonId", 18 },
			{ "hardName", 19 },
			{ "hardDesc", 20 },
			{ "hardExtraDropNum", 21 },
			{ "hardExtraDrop", 22 },
			{ "hardExtraDropShow", 23 },
			{ "isFreeChestHard", 24 }
		};
	}
}
