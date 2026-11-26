using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryPetProductTable : TDBaseTable<TDAccessoryPetProductTable, TDAccessoryPetProduct, int>
{
	protected override string tableName => "accessory_pet_product";

	protected override string fingerprint => "e7b2fc9e952f1581b24b6ba7264e7719";

	protected override TDAccessoryPetProduct OnGenData(TDAccessoryPetProduct data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "adjust1", 1 },
			{ "adjust2", 2 },
			{ "adjust3", 3 },
			{ "adjust4", 4 },
			{ "adjust5", 5 }
		};
	}
}
