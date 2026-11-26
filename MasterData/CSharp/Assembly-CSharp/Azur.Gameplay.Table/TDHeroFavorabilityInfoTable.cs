using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroFavorabilityInfoTable : TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>
{
	protected override string tableName => "hero_favorability_info";

	protected override string fingerprint => "c81a13f4818acce66d2880ce937cae4e";

	protected override TDHeroFavorabilityInfo OnGenData(TDHeroFavorabilityInfo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "name", 2 },
			{ "favorabilityLevel", 3 },
			{ "info", 4 },
			{ "levelUpAttribute", 5 },
			{ "reward", 6 }
		};
	}
}
