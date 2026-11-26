using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetRankTable : TDBaseTable<TDPetRankTable, TDPetRank, int>
{
	protected override string tableName => "pet_rank";

	protected override string fingerprint => "8747b2a67867e33786f3f9847ac6d503";

	protected override void ClearExtend()
	{
	}

	protected override TDPetRank OnGenData(TDPetRank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "petId", 0 },
			{ "petGroup", 1 },
			{ "petGroupName", 2 },
			{ "nextPetId", 3 },
			{ "rankBreakthroughItem", 4 },
			{ "rankBreakthroughCoin", 5 },
			{ "levelNeed", 6 },
			{ "evoPerform", 7 },
			{ "loopFrame", 8 },
			{ "evolutionPre", 9 },
			{ "evolutionAfterStart", 10 },
			{ "pet1Scale", 11 },
			{ "pet1Rotation", 12 },
			{ "pet2Scale", 13 },
			{ "pet2Rotation", 14 },
			{ "color1", 15 }
		};
	}
}
