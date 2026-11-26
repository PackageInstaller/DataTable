using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetCatchFactorTable : TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>
{
	protected override string tableName => "pet_catch_factor";

	protected override string fingerprint => "555bea5a41cb098e60a29205e03791ef";

	protected override TDPetCatchFactor OnGenData(TDPetCatchFactor data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "enemyHpA", 2 },
			{ "enemyHpB", 3 },
			{ "enemyHpC", 4 },
			{ "enemyHpD", 5 },
			{ "enemyHpE", 6 },
			{ "enemyHpF", 7 },
			{ "enemyHpG", 8 },
			{ "enemyHpH", 9 },
			{ "enemyHpI", 10 },
			{ "enemyHpJ", 11 },
			{ "foodParam", 12 },
			{ "CardA", 13 },
			{ "CardB", 14 },
			{ "CardC", 15 },
			{ "CardD", 16 },
			{ "CardE", 17 }
		};
	}
}
