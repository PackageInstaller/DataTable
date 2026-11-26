using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetTrainCostTable : TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>
{
	protected override string tableName => "pet_train_cost";

	protected override string fingerprint => "fcb77ce4c4790068cf29005b0299cb94";

	protected override TDPetTrainCost OnGenData(TDPetTrainCost data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "recommendAttributeCost", 1 },
			{ "notRecommendAttributeCost", 2 }
		};
	}
}
