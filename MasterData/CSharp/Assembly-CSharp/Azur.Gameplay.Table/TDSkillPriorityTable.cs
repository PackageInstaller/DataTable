using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSkillPriorityTable : TDBaseTable<TDSkillPriorityTable, TDSkillPriority, int>
{
	protected override string tableName => "skill_priority";

	protected override string fingerprint => "e6b20eb97f2c9ec1bf7b47b4d7962df7";

	protected override TDSkillPriority OnGenData(TDSkillPriority data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "skillId", 0 },
			{ "priority", 1 }
		};
	}
}
