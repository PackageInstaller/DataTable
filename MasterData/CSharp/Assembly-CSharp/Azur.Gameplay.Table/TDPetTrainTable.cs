using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetTrainTable : TDBaseTable<TDPetTrainTable, TDPetTrain, int>
{
	protected override string tableName => "pet_train";

	protected override string fingerprint => "861665a20260d0f39e0c0ca50aee75d0";

	protected override TDPetTrain OnGenData(TDPetTrain data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "petrare", 1 },
			{ "starsoulgroupid", 2 },
			{ "weight", 3 }
		};
	}
}
