using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelAreaTypeTable : TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>
{
	protected override string tableName => "kibo_duel_area_type";

	protected override string fingerprint => "785995171cf5ca128fabae5356f22855";

	protected override TDKiboDuelAreaType OnGenData(TDKiboDuelAreaType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "Id", 0 },
			{ "name", 1 },
			{ "currencyId", 2 },
			{ "uiIcon", 3 },
			{ "mapIcon", 4 },
			{ "kiboCenterCameraParam", 5 },
			{ "area", 6 }
		};
	}
}
