using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeObjectTable : TDBaseTable<TDHomeObjectTable, TDHomeObject, int>
{
	protected override string tableName => "home_object";

	protected override string fingerprint => "045bf280a4dbc54ac41980850c1ea3a8";

	protected override void ClearExtend()
	{
	}

	public static void ReadAllTableData()
	{
	}

	protected override TDHomeObject OnGenData(TDHomeObject data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
		{
			{ "id", 0 },
			{ "objName", 1 },
			{ "objResouce", 2 },
			{ "objIcon", 3 },
			{ "objType", 4 },
			{ "objDesc", 5 },
			{ "objLevel", 6 },
			{ "objRare", 7 },
			{ "homeItemSize", 8 },
			{ "objOffset", 9 },
			{ "objSize", 10 },
			{ "petAreaSize", 11 },
			{ "grassEraseSize", 12 },
			{ "objNameOffset", 13 },
			{ "locationStyle", 14 },
			{ "skillWorkTarget", 15 },
			{ "_desc", 16 },
			{ "buildingLens", 17 },
			{ "buildingLensMainUI", 18 }
		};
	}
}
