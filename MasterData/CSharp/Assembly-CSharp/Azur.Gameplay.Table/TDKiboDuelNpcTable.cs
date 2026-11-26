using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelNpcTable : TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>
{
	protected override string tableName => "kibo_duel_npc";

	protected override string fingerprint => "67a2f61b67316de167f2a967870a7a47";

	protected override TDKiboDuelNpc OnGenData(TDKiboDuelNpc data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "npcInfo", 2 },
			{ "npcPos", 3 },
			{ "lv1enemy", 4 },
			{ "lv2enemy", 5 },
			{ "lv3enemy", 6 },
			{ "skillList", 7 },
			{ "passiveSkillList", 8 },
			{ "behaviortree", 9 },
			{ "param", 10 }
		};
	}
}
