using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMoodTable : TDBaseTable<TDMoodTable, TDMood, int>
{
	protected override string tableName => "mood";

	protected override string fingerprint => "c58417efb5a743f2d8e53e1caedcd0fd";

	protected override TDMood OnGenData(TDMood data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 }
		};
	}
}
