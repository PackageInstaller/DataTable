using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDZoneSlotTable : TDBaseTable<TDZoneSlotTable, TDZoneSlot, int>
{
	protected override string tableName => "zone_slot";

	protected override string fingerprint => "7d94c40471c3e1da60f74bf134ad2487";

	protected override TDZoneSlot OnGenData(TDZoneSlot data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "MergeSlot", 1 },
			{ "BackUpSlot", 2 }
		};
	}
}
