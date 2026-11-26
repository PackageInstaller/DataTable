using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetDnadropTable : TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>
{
	protected override string tableName => "pet_dnadrop";

	protected override string fingerprint => "5b057b438c9d91db9878ae9acb2a0fd5";

	protected override void ClearExtend()
	{
	}

	protected override TDPetDnadrop OnGenData(TDPetDnadrop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "petId", 1 },
			{ "rarity", 2 },
			{ "mod", 3 },
			{ "weight", 4 },
			{ "dnaPoolId", 5 },
			{ "_note", 6 }
		};
	}
}
