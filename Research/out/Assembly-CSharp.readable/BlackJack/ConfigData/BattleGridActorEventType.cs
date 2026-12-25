using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleGridActorEventType
{
	[OriginalName("BattleGridActorEventType_OnBattleTurnStart")]
	BattleGridActorEventType_OnBattleTurnStart,
	[OriginalName("BattleGridActorEventType_OnBattleTurnEnd")]
	BattleGridActorEventType_OnBattleTurnEnd,
	[OriginalName("BattleGridActorEventType_OnActorActionEnd")]
	BattleGridActorEventType_OnActorActionEnd,
	[OriginalName("BattleGridActorEventType_OnActorSelfDead")]
	BattleGridActorEventType_OnActorSelfDead,
	[OriginalName("BattleGridActorEventType_OnKillTarget")]
	BattleGridActorEventType_OnKillTarget,
	[OriginalName("BattleGridActorEventType_OnHit")]
	BattleGridActorEventType_OnHit,
	[OriginalName("BattleGridActorEventType_OnDeadProtected")]
	BattleGridActorEventType_OnDeadProtected
}
