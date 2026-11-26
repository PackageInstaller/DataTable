using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetBreedTable : TDBaseTable<TDPetBreedTable, TDPetBreed, int>
{
	protected override string tableName => "pet_breed";

	protected override string fingerprint => "1c312a3909eb95893189772597f8e12c";

	protected override TDPetBreed OnGenData(TDPetBreed data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "rule", 1 },
			{ "weight", 2 },
			{ "result", 3 }
		};
	}
}
