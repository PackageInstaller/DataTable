using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeTechnologyLevelTable : TDBaseTable<TDHomeTechnologyLevelTable, TDHomeTechnologyLevel, int>
{
	protected override string tableName => "home_technology_level";

	protected override string fingerprint => "02df4bf27f016414e790203fc4b532a5";

	protected override TDHomeTechnologyLevel OnGenData(TDHomeTechnologyLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "technologyCount", 1 }
		};
	}
}
