using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetBuildingTable : TDBaseTable<TDPetBuildingTable, TDPetBuilding, int>
{
	protected override string tableName => "pet_building";

	protected override string fingerprint => "5e29ea46799fcbc8410d2fb2e93fc009";

	protected override TDPetBuilding OnGenData(TDPetBuilding data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "condition", 1 },
			{ "petFunction", 2 },
			{ "para", 3 }
		};
	}
}
