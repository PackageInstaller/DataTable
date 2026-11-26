using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharVoiceWordsExploreTable : TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>
{
	protected override string tableName => "char_voice_words_explore";

	protected override string fingerprint => "e1ebb4d776bc8aae557667ee9dd01485";

	protected override TDCharVoiceWordsExplore OnGenData(TDCharVoiceWordsExplore data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(67)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "Idle", 2 },
			{ "IdleFavorAbility", 3 },
			{ "GreetingMorning", 4 },
			{ "GreetingAfternoon", 5 },
			{ "GreetingEvening", 6 },
			{ "IdleWeather_01", 7 },
			{ "IdleWeather_02", 8 },
			{ "TreasureFound_01", 9 },
			{ "TreasureFound_02", 10 },
			{ "TreasureGet_01", 11 },
			{ "TreasureGet_02", 12 },
			{ "TreasureGet_03", 13 },
			{ "ResourceFound_01", 14 },
			{ "ResourceFound_02", 15 },
			{ "ResourceGet_01", 16 },
			{ "ResourceGet_02", 17 },
			{ "ResourceGet_03", 18 },
			{ "WorldPuzzleSolve", 19 },
			{ "NormalPuzzleSolve", 20 },
			{ "ItemRequired_01", 21 },
			{ "ItemRequired_02", 22 },
			{ "SwitchChara", 23 },
			{ "Scenery", 24 },
			{ "LandMark", 25 },
			{ "NormalEnemy", 26 },
			{ "StrongEnemy", 27 },
			{ "FoundbyEnemy", 28 },
			{ "EscapefromEnemy", 29 },
			{ "BackHPHigh", 30 },
			{ "BackHPMed", 31 },
			{ "BackHPLow", 32 },
			{ "BackFailed", 33 },
			{ "VictoryMVP", 34 },
			{ "VictoryAudience", 35 },
			{ "Victory", 36 },
			{ "HealWarning", 37 },
			{ "QuestTake", 38 },
			{ "QuestComplete_01", 39 },
			{ "QuestComplete_02", 40 },
			{ "Dash_001", 41 },
			{ "Dash_002", 42 },
			{ "Dash_003", 43 },
			{ "Jump_001", 44 },
			{ "Jump_002", 45 },
			{ "Jump_003", 46 },
			{ "Leap_001", 47 },
			{ "Leap_002", 48 },
			{ "MountRide", 49 },
			{ "MountFly", 50 },
			{ "MountSwim", 51 },
			{ "MountDive", 52 },
			{ "SummonPuzzle", 53 },
			{ "SummonBattle", 54 },
			{ "EnterMap", 55 },
			{ "EnterBirthPlace", 56 },
			{ "EnterSP", 57 },
			{ "UnLockTeleport", 58 },
			{ "UnLockTower", 59 },
			{ "QiboCapture", 60 },
			{ "DropStep_001", 61 },
			{ "DropStep_002", 62 },
			{ "DropStep_003", 63 },
			{ "WallKickJump_001", 64 },
			{ "WallKickJump_002", 65 },
			{ "WallKickJump_003", 66 }
		};
	}
}
