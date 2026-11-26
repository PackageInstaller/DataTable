using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSevenDayTargetGroupTable : TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>
{
	protected override string tableName => "seven_day_target_group";

	protected override string fingerprint => "77b23c75644b082cebce5ea85da73f2b";

	protected override TDSevenDayTargetGroup OnGenData(TDSevenDayTargetGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "day", 1 },
			{ "group", 2 },
			{ "event_id", 3 }
		};
	}
}
