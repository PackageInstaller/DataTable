using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroFavorabilityTypeTable : TDBaseTable<TDHeroFavorabilityTypeTable, TDHeroFavorabilityType, int>
{
	protected override string tableName => "hero_favorability_type";

	protected override string fingerprint => "2d39023c22bf457c4a61254b6ff77344";

	protected override TDHeroFavorabilityType OnGenData(TDHeroFavorabilityType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "show", 2 },
			{ "systemId", 3 }
		};
	}
}
