using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetRareTable : TDBaseTable<TDPetRareTable, TDPetRare, int>
{
	protected override string tableName => "pet_rare";

	protected override string fingerprint => "282b5ee198b9ddd5810bf3beb2ae0ff6";

	protected override TDPetRare OnGenData(TDPetRare data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "rareType", 1 }
		};
	}
}
