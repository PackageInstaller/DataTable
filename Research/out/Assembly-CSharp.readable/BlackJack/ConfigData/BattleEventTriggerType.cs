using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleEventTriggerType
{
	[OriginalName("BattleEventTriggerType_None")]
	BattleEventTriggerType_None = 0,
	[OriginalName("BattleEventTriggerType_TurnCount")]
	BattleEventTriggerType_TurnCount = 1,
	[OriginalName("BattleEventTriggerType_BattleTurnStart")]
	BattleEventTriggerType_BattleTurnStart = 2,
	[OriginalName("BattleEventTriggerType_BattleTurnEnd")]
	BattleEventTriggerType_BattleTurnEnd = 3,
	[OriginalName("BattleEventTriggerType_BattleCampStart")]
	BattleEventTriggerType_BattleCampStart = 4,
	[OriginalName("BattleEventTriggerType_ActorDie")]
	BattleEventTriggerType_ActorDie = 5,
	[OriginalName("BattleEventTriggerType_ActorNeighbor")]
	BattleEventTriggerType_ActorNeighbor = 6,
	[OriginalName("BattleEventTriggerType_ActorReachPosition")]
	BattleEventTriggerType_ActorReachPosition = 7,
	[OriginalName("BattleEventTriggerType_Win")]
	BattleEventTriggerType_Win = 8,
	[OriginalName("BattleEventTriggerType_Lose")]
	BattleEventTriggerType_Lose = 9,
	[OriginalName("BattleEventTriggerType_ActorHpLess")]
	BattleEventTriggerType_ActorHpLess = 10,
	[OriginalName("BattleEventTriggerType_ActorFirstAction")]
	BattleEventTriggerType_ActorFirstAction = 11,
	[OriginalName("BattleEventTriggerType_ActorFirstAttack")]
	BattleEventTriggerType_ActorFirstAttack = 12,
	[OriginalName("BattleEventTriggerType_ActorFirstAttackAfter")]
	BattleEventTriggerType_ActorFirstAttackAfter = 13,
	[OriginalName("BattleEventTriggerType_ActorFirstSkill")]
	BattleEventTriggerType_ActorFirstSkill = 14,
	[OriginalName("BattleEventTriggerType_ActorFirstBeAttack")]
	BattleEventTriggerType_ActorFirstBeAttack = 15,
	[OriginalName("BattleEventTriggerType_KillCount")]
	BattleEventTriggerType_KillCount = 16,
	[OriginalName("BattleEventTriggerType_ActorCountLess")]
	BattleEventTriggerType_ActorCountLess = 17,
	[OriginalName("BattleEventTriggerType_TeamDie")]
	BattleEventTriggerType_TeamDie = 18,
	[OriginalName("BattleEventTriggerType_MultiTrigger")]
	BattleEventTriggerType_MultiTrigger = 19,
	[OriginalName("BattleEventTriggerType_NotTrigger")]
	BattleEventTriggerType_NotTrigger = 20,
	[OriginalName("BattleEventTriggerType_ActorAttackTarget")]
	BattleEventTriggerType_ActorAttackTarget = 21,
	[OriginalName("BattleEventTriggerType_ActorAttackTargetAfter")]
	BattleEventTriggerType_ActorAttackTargetAfter = 22,
	[OriginalName("BattleEventTriggerType_ActorKillActor")]
	BattleEventTriggerType_ActorKillActor = 23,
	[OriginalName("BattleEventTriggerType_FacilitieTrigger")]
	BattleEventTriggerType_FacilitieTrigger = 24,
	[OriginalName("BattleEventTriggerType_DialogChooseConfirm")]
	BattleEventTriggerType_DialogChooseConfirm = 25,
	[OriginalName("BattleEventTriggerType_ActorHpPercentGreaterThan")]
	BattleEventTriggerType_ActorHpPercentGreaterThan = 26,
	[OriginalName("BattleEventTriggerType_ActorDieCount")]
	BattleEventTriggerType_ActorDieCount = 27,
	[OriginalName("BattleEventTriggerType_ZoneActorCountGreaterThan")]
	BattleEventTriggerType_ZoneActorCountGreaterThan = 28,
	[OriginalName("BattleEventTriggerType_ZoneActorCountLessThan")]
	BattleEventTriggerType_ZoneActorCountLessThan = 29,
	[OriginalName("BattleEventTriggerType_EnemyNear")]
	BattleEventTriggerType_EnemyNear = 30,
	[OriginalName("BattleEventTriggerType_Delay")]
	BattleEventTriggerType_Delay = 31,
	[OriginalName("BattleEventTriggerType_CharacterCountGreaterThan")]
	BattleEventTriggerType_CharacterCountGreaterThan = 32,
	[OriginalName("BattleEventTriggerType_CharacterCountLessThan")]
	BattleEventTriggerType_CharacterCountLessThan = 33,
	[OriginalName("BattleEventTriggerType_ActorUseSkill")]
	BattleEventTriggerType_ActorUseSkill = 34,
	[OriginalName("BattleEventTriggerType_ActorSkillByCamp")]
	BattleEventTriggerType_ActorSkillByCamp = 35,
	[OriginalName("BattleEventTriggerType_ZoneBattleCampCountGreaterThan")]
	BattleEventTriggerType_ZoneBattleCampCountGreaterThan = 36,
	[OriginalName("BattleEventTriggerType_ActorGetBuff")]
	BattleEventTriggerType_ActorGetBuff = 37,
	[OriginalName("BattleEventTriggerType_TeamTypeGetBuff")]
	BattleEventTriggerType_TeamTypeGetBuff = 38,
	[OriginalName("BattleEventTriggerType_ActorHpPercentBetween")]
	BattleEventTriggerType_ActorHpPercentBetween = 39,
	[OriginalName("BattleEventTriggerType_CharacterKilledByCampCount")]
	BattleEventTriggerType_CharacterKilledByCampCount = 40,
	[OriginalName("BattleEventTriggerType_BattleCtxTempParamCompare")]
	BattleEventTriggerType_BattleCtxTempParamCompare = 41,
	[OriginalName("BattleEventTriggerType_GbufOrFacilityCountGreaterThanV2")]
	BattleEventTriggerType_GbufOrFacilityCountGreaterThanV2 = 42,
	[OriginalName("BattleEventTriggerType_GbufOrFacilityCountLessThanV2")]
	BattleEventTriggerType_GbufOrFacilityCountLessThanV2 = 43,
	[OriginalName("BattleEventTriggerType_WeatherBufEnd")]
	BattleEventTriggerType_WeatherBufEnd = 46,
	[OriginalName("BattleEventTriggerType_GbufOrFacilityCountGreaterThan")]
	BattleEventTriggerType_GbufOrFacilityCountGreaterThan = 47,
	[OriginalName("BattleEventTriggerType_GbufOrFacilityCountLessThan")]
	BattleEventTriggerType_GbufOrFacilityCountLessThan = 48,
	[OriginalName("BattleEventTriggerType_GbufOrFacilityCountGreaterThanDefendTurn")]
	BattleEventTriggerType_GbufOrFacilityCountGreaterThanDefendTurn = 49,
	[OriginalName("BattleEventTriggerType_GbufOrFacilityCountLessThanDefendTurn")]
	BattleEventTriggerType_GbufOrFacilityCountLessThanDefendTurn = 50,
	[OriginalName("BattleEventTriggerType_FacilityState")]
	BattleEventTriggerType_FacilityState = 51,
	[OriginalName("BattleEventTriggerType_CriticalAttack")]
	BattleEventTriggerType_CriticalAttack = 52,
	[OriginalName("BattleEventTriggerType_EnterAlertRange")]
	BattleEventTriggerType_EnterAlertRange = 53,
	[OriginalName("BattleEventTriggerType_CharacterGetAttack")]
	BattleEventTriggerType_CharacterGetAttack = 54,
	[OriginalName("BattleEventTriggerType_ActorGetAttack")]
	BattleEventTriggerType_ActorGetAttack = 55,
	[OriginalName("BattleEventTriggerType_MoralePointCompare")]
	BattleEventTriggerType_MoralePointCompare = 56,
	[OriginalName("BattleEventTriggerType_ActorDamageGreaterThan")]
	BattleEventTriggerType_ActorDamageGreaterThan = 57,
	[OriginalName("BattleEventTriggerType_BossLoseHpPoint")]
	BattleEventTriggerType_BossLoseHpPoint = 58,
	[OriginalName("BattleEventTriggerType_MultiActorReachPosition")]
	BattleEventTriggerType_MultiActorReachPosition = 59,
	[OriginalName("BattleEventTriggerType_TeamTypeGetBuffAccumu")]
	BattleEventTriggerType_TeamTypeGetBuffAccumu = 60
}
