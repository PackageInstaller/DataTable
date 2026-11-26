using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetDnaTable : TDBaseTable<TDPetDnaTable, TDPetDna, int>
{
	protected override string tableName => "pet_dna";

	protected override string fingerprint => "f9cac362b2bac7c5a028f6e5c73bcd28";

	protected override void ClearExtend()
	{
	}

	protected override TDPetDna OnGenData(TDPetDna data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "rarity", 2 },
			{ "isRarity", 3 },
			{ "gradeScore", 4 },
			{ "iconCondition", 5 },
			{ "iconEffect", 6 },
			{ "evoDnaId", 7 },
			{ "type", 8 },
			{ "talentDnaType", 9 },
			{ "nestCoopTag", 10 },
			{ "dnaElement", 11 }
		};
	}
}
