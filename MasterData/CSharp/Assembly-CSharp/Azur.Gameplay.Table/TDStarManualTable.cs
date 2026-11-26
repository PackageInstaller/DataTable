using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDStarManualTable : TDBaseTable<TDStarManualTable, TDStarManual, int>
{
	protected override string tableName => "star_manual";

	protected override string fingerprint => "a16bbcaa24d1d353daaa9be505fbedc1";

	protected override TDStarManual OnGenData(TDStarManual data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "order", 1 },
			{ "show", 2 },
			{ "unlock", 3 },
			{ "shopId", 4 },
			{ "limitParam", 5 },
			{ "desc", 6 }
		};
	}
}
