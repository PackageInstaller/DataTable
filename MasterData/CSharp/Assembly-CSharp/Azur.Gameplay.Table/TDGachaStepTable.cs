using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaStepTable : TDBaseTable<TDGachaStepTable, TDGachaStep, int>
{
	protected override string tableName => "gacha_step";

	protected override string fingerprint => "037d6debbfccff8b90c2cfdd1d1754c3";

	protected override TDGachaStep OnGenData(TDGachaStep data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "stepId", 1 },
			{ "stepStage", 2 },
			{ "stepCount", 3 },
			{ "reward", 4 },
			{ "keyStage", 5 }
		};
	}
}
