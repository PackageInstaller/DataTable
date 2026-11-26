using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetEggsizeTable : TDBaseTable<TDPetEggsizeTable, TDPetEggsize, int>
{
	protected override string tableName => "pet_eggsize";

	protected override string fingerprint => "dc8a8103fc5ba929a13693d8b7266547";

	protected override TDPetEggsize OnGenData(TDPetEggsize data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "size", 1 },
			{ "sizeRatio", 2 }
		};
	}
}
