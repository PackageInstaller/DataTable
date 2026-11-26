using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetBuilderTable : TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>
{
	protected override string tableName => "pet_builder";

	protected override string fingerprint => "478e7af970fd6815070adf7742008656";

	protected override TDPetBuilder OnGenData(TDPetBuilder data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "ID", 0 },
			{ "talentdnaQuality", 1 },
			{ "geneNum", 2 },
			{ "geneQuality", 3 },
			{ "geneRare", 4 },
			{ "talent", 5 },
			{ "talentRange", 6 },
			{ "statusProb", 7 }
		};
	}
}
