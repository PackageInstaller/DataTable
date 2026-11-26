using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetDnalinkTable : TDBaseTable<TDPetDnalinkTable, TDPetDnalink, int>
{
	protected override string tableName => "pet_dnalink";

	protected override string fingerprint => "6db69c9f41bee90f93ac658bc69d7764";

	protected override TDPetDnalink OnGenData(TDPetDnalink data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "link", 1 },
			{ "attribute", 2 },
			{ "valueParam", 3 },
			{ "words", 4 }
		};
	}
}
