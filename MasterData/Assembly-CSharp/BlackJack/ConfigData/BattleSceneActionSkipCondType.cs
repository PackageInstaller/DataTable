using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleSceneActionSkipCondType
{
	[OriginalName("BattleSceneActionSkipCondType_None")]
	BattleSceneActionSkipCondType_None,
	[OriginalName("BattleSceneActionSkipCondType_AchievemntsComplete")]
	BattleSceneActionSkipCondType_AchievemntsComplete,
	[OriginalName("BattleSceneActionSkipCondType_ActorAlive")]
	BattleSceneActionSkipCondType_ActorAlive,
	[OriginalName("BattleSceneActionSkipCondType_TriggerTotalTriggerTimes")]
	BattleSceneActionSkipCondType_TriggerTotalTriggerTimes,
	[OriginalName("BattleSceneActionSkipCondType_ActorDead")]
	BattleSceneActionSkipCondType_ActorDead,
	[OriginalName("BattleSceneActionSkipCondType_BattleCtxParamCompare")]
	BattleSceneActionSkipCondType_BattleCtxParamCompare,
	[OriginalName("BattleSceneActionSkipCondType_BattleCtxTempParamCompare")]
	BattleSceneActionSkipCondType_BattleCtxTempParamCompare,
	[OriginalName("BattleSceneActionSkipCondType_BattleMoralePointCompare")]
	BattleSceneActionSkipCondType_BattleMoralePointCompare,
	[OriginalName("BattleSceneActionSkipCondType_And")]
	BattleSceneActionSkipCondType_And,
	[OriginalName("BattleSceneActionSkipCondType_Or")]
	BattleSceneActionSkipCondType_Or
}
