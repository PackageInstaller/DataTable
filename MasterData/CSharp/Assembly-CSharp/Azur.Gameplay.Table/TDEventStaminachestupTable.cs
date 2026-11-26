using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEventStaminachestupTable : TDBaseTable<TDEventStaminachestupTable, TDEventStaminachestup, int>
{
	protected override string tableName => "event_staminachestup";

	protected override string fingerprint => "f91c2215bfc0131aefddb830dc18c921";

	protected override TDEventStaminachestup OnGenData(TDEventStaminachestup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "dungeonID", 2 },
			{ "dropUp", 3 },
			{ "rewardDisplayUp", 4 }
		};
	}
}
