using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingCollectionplanTable : TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>
{
	protected override string tableName => "home_building_collectionplan";

	protected override string fingerprint => "6f80ef67898cf5afd1c025e66173f855";

	protected override TDHomeBuildingCollectionplan OnGenData(TDHomeBuildingCollectionplan data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "groupId", 2 },
			{ "name", 3 },
			{ "products", 4 },
			{ "buildingObject", 5 },
			{ "buildingbackground", 6 }
		};
	}
}
