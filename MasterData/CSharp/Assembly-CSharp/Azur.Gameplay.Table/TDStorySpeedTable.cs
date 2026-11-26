using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDStorySpeedTable : TDBaseTable<TDStorySpeedTable, TDStorySpeed, int>
{
	protected override string tableName => "story_speed";

	protected override string fingerprint => "9bfb732f18cad0b1e7c20101eede6457";

	protected override void ClearExtend()
	{
	}

	protected override TDStorySpeed OnGenData(TDStorySpeed data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "speed", 2 },
			{ "show", 3 }
		};
	}
}
