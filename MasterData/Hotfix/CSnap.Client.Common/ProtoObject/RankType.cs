using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum RankType
{
	[OriginalName("None")]
	None = 0,
	[OriginalName("Tower")]
	Tower = 1,
	[OriginalName("Tower_1")]
	Tower1 = 2,
	[OriginalName("Tower_2")]
	Tower2 = 3,
	[OriginalName("Tower_3")]
	Tower3 = 4,
	[OriginalName("Activity_Tower")]
	ActivityTower = 11,
	[OriginalName("Infinite_Poi_Main")]
	InfinitePoiMain = 12,
	[OriginalName("Infinite_Poi_1")]
	InfinitePoi1 = 13,
	[OriginalName("Infinite_Poi_2")]
	InfinitePoi2 = 14,
	[OriginalName("Infinite_Poi_3")]
	InfinitePoi3 = 15,
	[OriginalName("Battle_Tire_Melee")]
	BattleTireMelee = 16,
	[OriginalName("Activity_MatchPVPWin")]
	ActivityMatchPvpwin = 17,
	[OriginalName("BATTLE_TEAM_QUICK_MATCH")]
	BattleTeamQuickMatch = 19,
	[OriginalName("BATTLE_SURVIVAL")]
	BattleSurvival = 20,
	[OriginalName("ACTIVITY_BATTLE_SURVIVAL")]
	ActivityBattleSurvival = 21
}
