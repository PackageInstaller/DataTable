using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroGradeEffectTable : TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>
{
	protected override string tableName => "hero_grade_effect";

	protected override string fingerprint => "1a971cef4bab168ab8efa00f0262da64";

	protected override TDHeroGradeEffect OnGenData(TDHeroGradeEffect data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "gradeSkill", 2 },
			{ "switchSkill", 3 }
		};
	}
}
