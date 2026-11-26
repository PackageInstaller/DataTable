using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueActivityCarplevelweightTable : TDBaseTable<TDRogueActivityCarplevelweightTable, TDRogueActivityCarplevelweight, int>
{
	protected override string tableName => "rogue_activity_carplevelweight";

	protected override string fingerprint => "5c7b8ea31abe3af74e8833b6a7fdec9e";

	protected override TDRogueActivityCarplevelweight OnGenData(TDRogueActivityCarplevelweight data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "carplevelgather", 1 },
			{ "levelnum", 2 },
			{ "commoncarpweight", 3 },
			{ "rarecarpweight", 4 },
			{ "epiccarpweight", 5 }
		};
	}
}
