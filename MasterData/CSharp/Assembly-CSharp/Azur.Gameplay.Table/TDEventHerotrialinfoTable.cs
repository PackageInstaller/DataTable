using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEventHerotrialinfoTable : TDBaseTable<TDEventHerotrialinfoTable, TDEventHerotrialinfo, int>
{
	protected override string tableName => "event_herotrialinfo";

	protected override string fingerprint => "de313a054d86610999a7cd47c9323498";

	protected override TDEventHerotrialinfo OnGenData(TDEventHerotrialinfo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "heroParty", 2 },
			{ "heroBattle", 3 },
			{ "heroReward", 4 }
		};
	}
}
