using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelSkillTable : TDBaseTable<TDKiboDuelSkillTable, TDKiboDuelSkill, int>
{
	protected override string tableName => "kibo_duel_skill";

	protected override string fingerprint => "8d750cdf1b5266375de046255b5e0d73";

	protected override TDKiboDuelSkill OnGenData(TDKiboDuelSkill data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "skillId", 1 },
			{ "defaultSkill", 2 }
		};
	}
}
