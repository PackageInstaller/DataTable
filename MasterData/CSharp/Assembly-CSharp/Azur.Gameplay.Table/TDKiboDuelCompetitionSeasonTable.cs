using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelCompetitionSeasonTable : TDBaseTable<TDKiboDuelCompetitionSeasonTable, TDKiboDuelCompetitionSeason, int>
{
	protected override string tableName => "kibo_duel_competition_season";

	protected override string fingerprint => "5e67188b6341b25f8dc590e2e66c90ab";

	protected override TDKiboDuelCompetitionSeason OnGenData(TDKiboDuelCompetitionSeason data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "ID", 0 },
			{ "timelimitId", 1 },
			{ "rewardGroup", 2 }
		};
	}
}
