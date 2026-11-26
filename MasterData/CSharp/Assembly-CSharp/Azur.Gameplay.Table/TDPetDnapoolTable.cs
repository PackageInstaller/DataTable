using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetDnapoolTable : TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>
{
	protected override string tableName => "pet_dnapool";

	protected override string fingerprint => "accf7f4ee3f2e137b84f649c4d8008fe";

	protected override void ClearExtend()
	{
	}

	protected override TDPetDnapool OnGenData(TDPetDnapool data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "dnaGroup", 1 },
			{ "dna", 2 },
			{ "talentDnaType", 3 },
			{ "weight", 4 }
		};
	}
}
