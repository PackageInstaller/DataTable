using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboAreaProbTable : TDBaseTable<TDKiboAreaProbTable, TDKiboAreaProb, int>
{
	protected override string tableName => "kibo_area_prob";

	protected override string fingerprint => "66c71bdd7f50dea53478bbdca6321125";

	protected override TDKiboAreaProb OnGenData(TDKiboAreaProb data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "kiboAreaProbStep", 1 },
			{ "kiboSpecialType", 2 },
			{ "kiboAreaProbStepType", 3 },
			{ "kiboAreaProbStepNum", 4 }
		};
	}
}
