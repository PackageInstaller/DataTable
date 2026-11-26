using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulSkillTreeTable : TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>
{
	protected override string tableName => "game_events_cul_skill_tree";

	protected override string fingerprint => "015996994dc00b76a86774e8facc4009";

	protected override TDGameEventsCulSkillTree OnGenData(TDGameEventsCulSkillTree data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(17)
		{
			{ "skillnode", 0 },
			{ "preNode", 1 },
			{ "systemId", 2 },
			{ "isInitial", 3 },
			{ "attribute", 4 },
			{ "needValue", 5 },
			{ "pos", 6 },
			{ "unlockcondition", 7 },
			{ "unlockconditiondesc", 8 },
			{ "condition", 9 },
			{ "style", 10 },
			{ "icon", 11 },
			{ "skillName", 12 },
			{ "skillDesc", 13 },
			{ "buffid", 14 },
			{ "herointerimid", 15 },
			{ "petinterimid", 16 }
		};
	}
}
