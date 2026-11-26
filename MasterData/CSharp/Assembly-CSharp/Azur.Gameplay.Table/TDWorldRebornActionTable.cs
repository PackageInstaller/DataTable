using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldRebornActionTable : TDBaseTable<TDWorldRebornActionTable, TDWorldRebornAction, int>
{
	protected override string tableName => "world_reborn_action";

	protected override string fingerprint => "a62a97b84c5ba9664f4c59db0ed06692";

	protected override TDWorldRebornAction OnGenData(TDWorldRebornAction data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "actionList", 1 }
		};
	}
}
