using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTrailheroTable : TDBaseTable<TDTrailheroTable, TDTrailhero, int>
{
	protected override string tableName => "trailhero";

	protected override string fingerprint => "f8a3d9afba065dc895f71228f26d29e9";

	protected override TDTrailhero OnGenData(TDTrailhero data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "trailHero", 1 },
			{ "trailHeroLevel", 2 },
			{ "trailHeroSkillLevel", 3 },
			{ "trailHeroBreak", 4 },
			{ "trailSoulEssence", 5 },
			{ "trailSoulEssenceLevel", 6 }
		};
	}
}
