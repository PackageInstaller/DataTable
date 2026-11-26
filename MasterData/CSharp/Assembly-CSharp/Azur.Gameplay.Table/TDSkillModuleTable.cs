using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSkillModuleTable : TDBaseTable<TDSkillModuleTable, TDSkillModule, int>
{
	protected override string tableName => "skill_module";

	protected override string fingerprint => "b3c7a1ddd056fa8e40d6d79552baf717";

	protected override TDSkillModule OnGenData(TDSkillModule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "moduleTags", 1 }
		};
	}
}
