using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetAccessoryRarityProductTable : TDBaseTable<TDPetAccessoryRarityProductTable, TDPetAccessoryRarityProduct, int>
{
	protected override string tableName => "pet_accessory_rarity_product";

	protected override string fingerprint => "8d3b066c5327d456875ae31b4ee6f216";

	protected override TDPetAccessoryRarityProduct OnGenData(TDPetAccessoryRarityProduct data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "laborScore", 1 },
			{ "rarity_all", 2 }
		};
	}
}
