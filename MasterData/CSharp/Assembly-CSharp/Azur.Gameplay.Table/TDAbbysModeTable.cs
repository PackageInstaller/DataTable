using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAbbysModeTable : TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>
{
	protected override string tableName => "abbys_mode";

	protected override string fingerprint => "8d4f8da6d65f76c663c3e64d65ae2296";

	protected override TDAbbysMode OnGenData(TDAbbysMode data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "name", 2 },
			{ "condition", 3 },
			{ "level", 4 },
			{ "reward", 5 },
			{ "enterPerform", 6 },
			{ "icon", 7 }
		};
	}
}
