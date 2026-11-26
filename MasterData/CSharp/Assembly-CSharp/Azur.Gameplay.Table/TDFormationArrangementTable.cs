using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFormationArrangementTable : TDBaseTable<TDFormationArrangementTable, TDFormationArrangement, int>
{
	protected override string tableName => "formation_arrangement";

	protected override string fingerprint => "e4087f2fb5569cb2d75fa720405c5c92";

	protected override void ClearExtend()
	{
	}

	protected override TDFormationArrangement OnGenData(TDFormationArrangement data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "formationType", 1 },
			{ "formationParam", 2 }
		};
	}
}
