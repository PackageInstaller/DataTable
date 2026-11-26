using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetSpecialBossProbTable : TDBaseTable<TDPetSpecialBossProbTable, TDPetSpecialBossProb, int>
{
	protected override string tableName => "pet_special_boss_prob";

	protected override string fingerprint => "39adbd6877e4bd2fb62fd11ec8aa8fb6";

	protected override TDPetSpecialBossProb OnGenData(TDPetSpecialBossProb data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "petid", 1 },
			{ "name", 2 },
			{ "petProb", 3 },
			{ "petOnceRefreshProb", 4 }
		};
	}
}
