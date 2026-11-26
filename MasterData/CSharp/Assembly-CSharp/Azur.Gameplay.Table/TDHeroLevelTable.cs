using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroLevelTable : TDBaseTable<TDHeroLevelTable, TDHeroLevel, int>
{
	protected override string tableName => "hero_level";

	protected override string fingerprint => "f5885a29ec8d38ea33fc038251584c5b";

	protected override void ClearExtend()
	{
	}

	protected override TDHeroLevel OnGenData(TDHeroLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "lv", 0 },
			{ "exp", 1 },
			{ "condition", 2 }
		};
	}
}
