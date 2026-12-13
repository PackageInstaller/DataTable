using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleSceneEventType
{
	[OriginalName("BattleSceneEventType_OnBattleCtxParamChange")]
	BattleSceneEventType_OnBattleCtxParamChange,
	[OriginalName("BattleSceneEventType_OnStartingEnd")]
	BattleSceneEventType_OnStartingEnd,
	[OriginalName("BattleSceneEventType_OnBattleTurnStart")]
	BattleSceneEventType_OnBattleTurnStart,
	[OriginalName("BattleSceneEventType_OnTeamTurnStart")]
	BattleSceneEventType_OnTeamTurnStart,
	[OriginalName("BattleSceneEventType_OnTeamTurnEnd")]
	BattleSceneEventType_OnTeamTurnEnd,
	[OriginalName("BattleSceneEventType_OnBattleTurnEnd")]
	BattleSceneEventType_OnBattleTurnEnd,
	[OriginalName("BattleSceneEventType_OnActorActionEnd")]
	BattleSceneEventType_OnActorActionEnd,
	[OriginalName("BattleSceneEventType_OnActorDead")]
	BattleSceneEventType_OnActorDead,
	[OriginalName("BattleSceneEventType_OnTriger")]
	BattleSceneEventType_OnTriger
}
