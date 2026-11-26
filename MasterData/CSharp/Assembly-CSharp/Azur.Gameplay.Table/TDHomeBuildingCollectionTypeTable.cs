using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingCollectionTypeTable : TDBaseTable<TDHomeBuildingCollectionTypeTable, TDHomeBuildingCollectionType, int>
{
	protected override string tableName => "home_building_collection_type";

	protected override string fingerprint => "c4ee296f2497c01f579f52b0b481a46f";

	protected override TDHomeBuildingCollectionType OnGenData(TDHomeBuildingCollectionType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "workMax", 2 }
		};
	}
}
