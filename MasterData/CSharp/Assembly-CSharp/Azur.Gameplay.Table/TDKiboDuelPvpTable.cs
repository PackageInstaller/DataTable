using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelPvpTable : TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>
{
	protected override string tableName => "kibo_duel_pvp";

	protected override string fingerprint => "22bfedf2e654a4c35ecf28b7bfe97032";

	protected override TDKiboDuelPvp OnGenData(TDKiboDuelPvp data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "dungeonId", 1 },
			{ "isLevel", 2 },
			{ "level", 3 },
			{ "soulLinkLevel", 4 },
			{ "KiboNumber", 5 },
			{ "art", 6 },
			{ "blueprintId", 7 },
			{ "minimumKibo", 8 },
			{ "skillList", 9 },
			{ "skillNumber", 10 },
			{ "passiveSkillList", 11 },
			{ "cost", 12 },
			{ "costTime", 13 },
			{ "buffTime", 14 },
			{ "deadcost", 15 },
			{ "time", 16 },
			{ "masterState", 17 },
			{ "summonType", 18 },
			{ "fsm", 19 },
			{ "defaultTime", 20 },
			{ "timePassAvailable", 21 },
			{ "npc", 22 },
			{ "matching_rules", 23 }
		};
	}
}
