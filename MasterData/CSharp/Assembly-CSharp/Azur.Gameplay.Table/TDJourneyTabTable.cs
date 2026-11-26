using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJourneyTabTable : TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>
{
	protected override string tableName => "journey_tab";

	protected override string fingerprint => "d34805a7c6530c145345b93bb78f04f1";

	protected override TDJourneyTab OnGenData(TDJourneyTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "isRequired", 2 },
			{ "sort", 3 },
			{ "unlockCondition", 4 },
			{ "unlockDesc", 5 },
			{ "unlockIcon", 6 },
			{ "tabIconSelect", 7 },
			{ "tabIconNotSelect", 8 },
			{ "color", 9 },
			{ "stageUnlockIcon", 10 }
		};
	}
}
