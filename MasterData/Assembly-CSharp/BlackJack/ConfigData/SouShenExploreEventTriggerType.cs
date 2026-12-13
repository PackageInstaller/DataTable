using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenExploreEventTriggerType
{
	[OriginalName("SouShenExploreEventTriggerType_None")]
	SouShenExploreEventTriggerType_None,
	[OriginalName("SouShenExploreEventTriggerType_BattleNormal")]
	SouShenExploreEventTriggerType_BattleNormal,
	[OriginalName("SouShenExploreEventTriggerType_BattleMonsterRefiner")]
	SouShenExploreEventTriggerType_BattleMonsterRefiner,
	[OriginalName("SouShenExploreEventTriggerType_BattleBoss")]
	SouShenExploreEventTriggerType_BattleBoss,
	[OriginalName("SouShenExploreEventTriggerType_Dialogue")]
	SouShenExploreEventTriggerType_Dialogue,
	[OriginalName("SouShenExploreEventTriggerType_Puzzle")]
	SouShenExploreEventTriggerType_Puzzle,
	[OriginalName("SouShenExploreEventTriggerType_EnterHall")]
	SouShenExploreEventTriggerType_EnterHall,
	[OriginalName("SouShenExploreEventTriggerType_Tranfer")]
	SouShenExploreEventTriggerType_Tranfer
}
