using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRegionTable : TDBaseTable<TDRegionTable, TDRegion, int>
{
	protected override string tableName => "region";

	protected override string fingerprint => "eebc8c103a86ce418a67a546ce3224cc";

	protected override TDRegion OnGenData(TDRegion data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "code", 1 },
			{ "language", 2 },
			{ "initialLanguage", 3 },
			{ "voice", 4 },
			{ "initialVoice", 5 }
		};
	}
}
