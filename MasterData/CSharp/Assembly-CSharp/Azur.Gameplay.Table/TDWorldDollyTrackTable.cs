using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldDollyTrackTable : TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>
{
	protected override string tableName => "world_dolly_track";

	protected override string fingerprint => "ef0dd2a6e538ac0516f687fefd433121";

	protected override TDWorldDollyTrack OnGenData(TDWorldDollyTrack data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "speed", 1 },
			{ "loop", 2 },
			{ "positionUnits", 3 },
			{ "immediately", 4 },
			{ "autoDolly", 5 },
			{ "waypoints", 6 }
		};
	}
}
