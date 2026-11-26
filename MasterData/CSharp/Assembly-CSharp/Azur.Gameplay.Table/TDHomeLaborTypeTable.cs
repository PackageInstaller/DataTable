using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeLaborTypeTable : TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>
{
	protected override string tableName => "home_labor_type";

	protected override string fingerprint => "c5e2a9885ba56711a3ccab81136250c9";

	protected override TDHomeLaborType OnGenData(TDHomeLaborType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(21)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "desc", 3 },
			{ "descDetail", 4 },
			{ "laborParameter", 5 },
			{ "homeBuffId", 6 },
			{ "parameter", 7 },
			{ "buff_parameter", 8 },
			{ "buildingIconPetSize4", 9 },
			{ "buildingNamePetSize4", 10 },
			{ "buildingIconPetSize3", 11 },
			{ "buildingNamePetSize3", 12 },
			{ "buildingIconPetSize2", 13 },
			{ "buildingNamePetSize2", 14 },
			{ "buildingIconPetSize1", 15 },
			{ "buildingNamePetSize1", 16 },
			{ "homeBuffTitle", 17 },
			{ "homeBuffIcon", 18 },
			{ "homeBuffSimpleText", 19 },
			{ "homeBuffSimpleIcon", 20 }
		};
	}
}
