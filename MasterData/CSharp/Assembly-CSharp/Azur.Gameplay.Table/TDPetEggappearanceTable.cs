using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetEggappearanceTable : TDBaseTable<TDPetEggappearanceTable, TDPetEggappearance, int>
{
	protected override string tableName => "pet_eggappearance";

	protected override string fingerprint => "7de671f7be5dfc8b427487abe8951827";

	protected override TDPetEggappearance OnGenData(TDPetEggappearance data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "anotherId", 1 },
			{ "appearance", 2 }
		};
	}
}
