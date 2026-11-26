using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryScoreTable : TDBaseTable<TDAccessoryScoreTable, TDAccessoryScore, int>
{
	protected override string tableName => "accessory_score";

	protected override string fingerprint => "20410564cc890196d2544cf7ffbd422d";

	protected override TDAccessoryScore OnGenData(TDAccessoryScore data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "ID", 0 },
			{ "score", 1 },
			{ "icon", 2 }
		};
	}
}
