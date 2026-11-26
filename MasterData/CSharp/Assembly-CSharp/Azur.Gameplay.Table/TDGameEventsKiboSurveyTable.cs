using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsKiboSurveyTable : TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>
{
	protected override string tableName => "game_events_kibo_survey";

	protected override string fingerprint => "958278f076b29478a276e3561e08b896";

	protected override TDGameEventsKiboSurvey OnGenData(TDGameEventsKiboSurvey data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "name", 2 },
			{ "desc", 3 },
			{ "kiboMission", 4 },
			{ "kiboPicParam", 5 },
			{ "rewardid", 6 },
			{ "unlockTime", 7 }
		};
	}
}
