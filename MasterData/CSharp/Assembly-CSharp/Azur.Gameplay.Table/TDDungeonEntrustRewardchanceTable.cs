using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustRewardchanceTable : TDBaseTable<TDDungeonEntrustRewardchanceTable, TDDungeonEntrustRewardchance, int>
{
	protected override string tableName => "dungeon_entrust_rewardchance";

	protected override string fingerprint => "d9edc0a89876bf1ebacf48f96cd6f7cb";

	protected override TDDungeonEntrustRewardchance OnGenData(TDDungeonEntrustRewardchance data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "name", 1 }
		};
	}
}
