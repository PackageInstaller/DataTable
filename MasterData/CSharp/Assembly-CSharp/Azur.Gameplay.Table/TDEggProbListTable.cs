using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEggProbListTable : TDBaseTable<TDEggProbListTable, TDEggProbList, int>
{
	protected override string tableName => "egg_prob_list";

	protected override string fingerprint => "a6b71b2a393396b36f9438a8dce9682d";

	protected override TDEggProbList OnGenData(TDEggProbList data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "probList", 0 },
			{ "probability_SSR", 1 },
			{ "probability_SR", 2 },
			{ "probability_R5", 3 },
			{ "probability_R4", 4 },
			{ "probability_R3", 5 },
			{ "probability_R2", 6 },
			{ "probability_R1", 7 },
			{ "ratio_nonUP_SSR", 8 },
			{ "ratio_nonUP_SR", 9 }
		};
	}
}
