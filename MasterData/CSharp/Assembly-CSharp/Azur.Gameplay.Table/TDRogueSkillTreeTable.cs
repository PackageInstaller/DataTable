using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueSkillTreeTable : TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>
{
	protected override string tableName => "rogue_skill_tree";

	protected override string fingerprint => "3f0368f78f873a56d6542a5ecbd8fe37";

	protected override TDRogueSkillTree OnGenData(TDRogueSkillTree data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "description", 2 },
			{ "icon", 3 },
			{ "locationx", 4 },
			{ "locationy", 5 },
			{ "type", 6 },
			{ "linkid", 7 },
			{ "isinitial", 8 },
			{ "cost", 9 }
		};
	}
}
