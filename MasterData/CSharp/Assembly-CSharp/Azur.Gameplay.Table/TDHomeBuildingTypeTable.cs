using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingTypeTable : TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>
{
	protected override string tableName => "home_building_type";

	protected override string fingerprint => "fb8a69de01b2892d9f462676a0c023d5";

	protected override void ClearExtend()
	{
	}

	protected override TDHomeBuildingType OnGenData(TDHomeBuildingType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "typeName", 1 },
			{ "homeManageTab", 2 },
			{ "typeIcon", 3 },
			{ "labordesc", 4 }
		};
	}
}
