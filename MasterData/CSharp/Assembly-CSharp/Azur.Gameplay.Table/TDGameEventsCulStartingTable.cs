using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulStartingTable : TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>
{
	protected override string tableName => "game_events_cul_starting";

	protected override string fingerprint => "70eef5b7ff7327f5feb70f896a9c87ae";

	protected override TDGameEventsCulStarting OnGenData(TDGameEventsCulStarting data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "startingId", 1 },
			{ "systemId", 2 },
			{ "unlockTime", 3 },
			{ "condition", 4 },
			{ "startingName", 5 },
			{ "unlockDesc", 6 },
			{ "startingPic", 7 },
			{ "initialCharacter", 8 },
			{ "exCharAmonut", 9 },
			{ "difficult", 10 },
			{ "exCharAdd", 11 },
			{ "effect", 12 },
			{ "startingDesc", 13 },
			{ "startingDesc2", 14 },
			{ "lockCharacter", 15 },
			{ "storyId", 16 },
			{ "stroycondition", 17 }
		};
	}
}
