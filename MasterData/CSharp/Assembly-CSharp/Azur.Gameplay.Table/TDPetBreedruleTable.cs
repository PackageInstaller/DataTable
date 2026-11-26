using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetBreedruleTable : TDBaseTable<TDPetBreedruleTable, TDPetBreedrule, int>
{
	protected override string tableName => "pet_breedrule";

	protected override string fingerprint => "61c18f2d3f6f416ea34ee8b3583b45f4";

	protected override TDPetBreedrule OnGenData(TDPetBreedrule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "ruleDesc", 1 }
		};
	}
}
