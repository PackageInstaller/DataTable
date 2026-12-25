using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActorBufActiveCondType
{
	[OriginalName("ActorBufActiveCondType_TriggerStageTypeStage")]
	ActorBufActiveCondType_TriggerStageTypeStage = 0,
	[OriginalName("ActorBufActiveCondType_HpPercent")]
	ActorBufActiveCondType_HpPercent = 1,
	[OriginalName("ActorBufActiveCondType_ActorSignRestraint")]
	ActorBufActiveCondType_ActorSignRestraint = 2,
	[OriginalName("ActorBufActiveCondType_NearbyFriendlyCount")]
	ActorBufActiveCondType_NearbyFriendlyCount = 3,
	[OriginalName("ActorBufActiveCondType_NearbyEnemyCount")]
	ActorBufActiveCondType_NearbyEnemyCount = 4,
	[OriginalName("ActorBufActiveCondType_AttackTargetHpPercent")]
	ActorBufActiveCondType_AttackTargetHpPercent = 5,
	[OriginalName("ActorBufActiveCondType_ActionInitiator")]
	ActorBufActiveCondType_ActionInitiator = 6,
	[OriginalName("ActorBufActiveCondType_ActiveSkillIsOugi")]
	ActorBufActiveCondType_ActiveSkillIsOugi = 7,
	[OriginalName("ActorBufActiveCondType_Probability")]
	ActorBufActiveCondType_Probability = 8,
	[OriginalName("ActorBufActiveCondType_InvolveFinalCalc")]
	ActorBufActiveCondType_InvolveFinalCalc = 9,
	[OriginalName("ActorBufActiveCondType_IsSkillOwner")]
	ActorBufActiveCondType_IsSkillOwner = 10,
	[OriginalName("ActorBufActiveCondType_IsSkillTarget")]
	ActorBufActiveCondType_IsSkillTarget = 11,
	[OriginalName("ActorBufActiveCondType_AttackSkillGroup")]
	ActorBufActiveCondType_AttackSkillGroup = 12,
	[OriginalName("ActorBufActiveCondType_AttackSkillSign")]
	ActorBufActiveCondType_AttackSkillSign = 13,
	[OriginalName("ActorBufActiveCondType_ActiveSkillAttackEffect")]
	ActorBufActiveCondType_ActiveSkillAttackEffect = 14,
	[OriginalName("ActorBufActiveCondType_ActiveSkillGroup")]
	ActorBufActiveCondType_ActiveSkillGroup = 15,
	[OriginalName("ActorBufActiveCondType_AttackStage")]
	ActorBufActiveCondType_AttackStage = 16,
	[OriginalName("ActorBufActiveCondType_Compare2Target")]
	ActorBufActiveCondType_Compare2Target = 17,
	[OriginalName("ActorBufActiveCondType_ContainsBufCategory")]
	ActorBufActiveCondType_ContainsBufCategory = 18,
	[OriginalName("ActorBufActiveCondType_TargetEthnic")]
	ActorBufActiveCondType_TargetEthnic = 19,
	[OriginalName("ActorBufActiveCondType_TargetClique")]
	ActorBufActiveCondType_TargetClique = 20,
	[OriginalName("ActorBufActiveCondType_TargetGender")]
	ActorBufActiveCondType_TargetGender = 21,
	[OriginalName("ActorBufActiveCondType_TargetCareer")]
	ActorBufActiveCondType_TargetCareer = 22,
	[OriginalName("ActorBufActiveCondType_TargetSign")]
	ActorBufActiveCondType_TargetSign = 23,
	[OriginalName("ActorBufActiveCondType_TargetCamp")]
	ActorBufActiveCondType_TargetCamp = 24,
	[OriginalName("ActorBufActiveCondType_TargetCountDamage")]
	ActorBufActiveCondType_TargetCountDamage = 25,
	[OriginalName("ActorBufActiveCondType_SkillID")]
	ActorBufActiveCondType_SkillID = 26,
	[OriginalName("ActorBufActiveCondType_DeadState")]
	ActorBufActiveCondType_DeadState = 27,
	[OriginalName("ActorBufActiveCondType_ShieldEffective")]
	ActorBufActiveCondType_ShieldEffective = 28,
	[OriginalName("ActorBufActiveCondType_DmgHpPercent")]
	ActorBufActiveCondType_DmgHpPercent = 29,
	[OriginalName("ActorBufActiveCondType_CanAction")]
	ActorBufActiveCondType_CanAction = 30,
	[OriginalName("ActorBufActiveCondType_ActiveSkillCastDistance")]
	ActorBufActiveCondType_ActiveSkillCastDistance = 31,
	[OriginalName("ActorBufActiveCondType_DmgBySrcActor")]
	ActorBufActiveCondType_DmgBySrcActor = 32,
	[OriginalName("ActorBufActiveCondType_DmgBySrcActorTeamType")]
	ActorBufActiveCondType_DmgBySrcActorTeamType = 33,
	[OriginalName("ActorBufActiveCondType_OpponentInCommonSkillRange")]
	ActorBufActiveCondType_OpponentInCommonSkillRange = 34,
	[OriginalName("ActorBufActiveCondType_NearTargetCount")]
	ActorBufActiveCondType_NearTargetCount = 35,
	[OriginalName("ActorBufActiveCondType_MovePoint")]
	ActorBufActiveCondType_MovePoint = 36,
	[OriginalName("ActorBufActiveCondType_BufLevel")]
	ActorBufActiveCondType_BufLevel = 37,
	[OriginalName("ActorBufActiveCondType_DissatisfyCareerAttackFast")]
	ActorBufActiveCondType_DissatisfyCareerAttackFast = 38,
	[OriginalName("ActorBufActiveCondType_SrcActorAlive")]
	ActorBufActiveCondType_SrcActorAlive = 39,
	[OriginalName("ActorBufActiveCondType_TargetIsSrcActor")]
	ActorBufActiveCondType_TargetIsSrcActor = 40,
	[OriginalName("ActorBufActiveCondType_ActiveSkillCastDistanceCenter")]
	ActorBufActiveCondType_ActiveSkillCastDistanceCenter = 41,
	[OriginalName("ActorBufActiveCondType_FacilitieCount")]
	ActorBufActiveCondType_FacilitieCount = 42,
	[OriginalName("ActorBufActiveCondType_NumberOfSkillInCD")]
	ActorBufActiveCondType_NumberOfSkillInCD = 43,
	[OriginalName("ActorBufActiveCondType_StandOnSPLandform")]
	ActorBufActiveCondType_StandOnSPLandform = 44,
	[OriginalName("ActorBufActiveCondType_KillByHeal2DamageIfDie")]
	ActorBufActiveCondType_KillByHeal2DamageIfDie = 45,
	[OriginalName("ActorBufActiveCondType_TargetBufLevel")]
	ActorBufActiveCondType_TargetBufLevel = 46,
	[OriginalName("ActorBufActiveCondType_ActionInitiatorHasExtraMoveChance")]
	ActorBufActiveCondType_ActionInitiatorHasExtraMoveChance = 47,
	[OriginalName("ActorBufActiveCondType_ActionInitiatorIsMyCamp")]
	ActorBufActiveCondType_ActionInitiatorIsMyCamp = 48,
	[OriginalName("ActorBufActiveCondType_ActionInitiatorIsActiveSkillOwner")]
	ActorBufActiveCondType_ActionInitiatorIsActiveSkillOwner = 49,
	[OriginalName("ActorBufActiveCondType_ActionInitiatorIsDead")]
	ActorBufActiveCondType_ActionInitiatorIsDead = 50,
	[OriginalName("ActorBufActiveCondType_AttackTargetSumNumberOfSkillInCD")]
	ActorBufActiveCondType_AttackTargetSumNumberOfSkillInCD = 51,
	[OriginalName("ActorBufActiveCondType_IsSkillOwnerIngoreBattleActionStage")]
	ActorBufActiveCondType_IsSkillOwnerIngoreBattleActionStage = 52,
	[OriginalName("ActorBufActiveCondType_NearFacilitiesCount")]
	ActorBufActiveCondType_NearFacilitiesCount = 53,
	[OriginalName("ActorBufActiveCondType_ContainsBufAndSrcIsMe")]
	ActorBufActiveCondType_ContainsBufAndSrcIsMe = 54,
	[OriginalName("ActorBufActiveCondType_CenterDistanceOfActiveSkillCasterAndMe")]
	ActorBufActiveCondType_CenterDistanceOfActiveSkillCasterAndMe = 55,
	[OriginalName("ActorBufActiveCondType_SpecailBuffIsNotInCd")]
	ActorBufActiveCondType_SpecailBuffIsNotInCd = 56,
	[OriginalName("ActorBufActiveCondType_TargetDeadState")]
	ActorBufActiveCondType_TargetDeadState = 57,
	[OriginalName("ActorBufActiveCondType_AnyEnermyDeadState")]
	ActorBufActiveCondType_AnyEnermyDeadState = 58,
	[OriginalName("ActorBufActiveCondType_OriginalPosNearbyFriendlyCount")]
	ActorBufActiveCondType_OriginalPosNearbyFriendlyCount = 59,
	[OriginalName("ActorBufActiveCondType_OriginalPosNearbyEnemyCount")]
	ActorBufActiveCondType_OriginalPosNearbyEnemyCount = 60,
	[OriginalName("ActorBufActiveCondType_TargetCountDamageNearSrcActor")]
	ActorBufActiveCondType_TargetCountDamageNearSrcActor = 61,
	[OriginalName("ActorBufActiveCondType_ActiveSkillCasterAndMeDistance")]
	ActorBufActiveCondType_ActiveSkillCasterAndMeDistance = 62,
	[OriginalName("ActorBufActiveCondType_ContainsSkillID")]
	ActorBufActiveCondType_ContainsSkillID = 63,
	[OriginalName("ActorBufActiveCondType_ContainsSkillIDNotInCd")]
	ActorBufActiveCondType_ContainsSkillIDNotInCd = 64,
	[OriginalName("ActorBufActiveCondType_TargetDeadStateAndKillByMe")]
	ActorBufActiveCondType_TargetDeadStateAndKillByMe = 65,
	[OriginalName("ActorBufActiveCondType_AnyEnermyDeadStateAndKillByMe")]
	ActorBufActiveCondType_AnyEnermyDeadStateAndKillByMe = 66,
	[OriginalName("ActorBufActiveCondType_SkillAngerSlotStatus")]
	ActorBufActiveCondType_SkillAngerSlotStatus = 67,
	[OriginalName("ActorBufActiveCondType_BufCategoryLevel")]
	ActorBufActiveCondType_BufCategoryLevel = 68,
	[OriginalName("ActorBufActiveCondType_IsStandOnCountlessTiesSegment")]
	ActorBufActiveCondType_IsStandOnCountlessTiesSegment = 69,
	[OriginalName("ActorBufActiveCondType_AllSkillInCD")]
	ActorBufActiveCondType_AllSkillInCD = 70,
	[OriginalName("ActorBufActiveCondType_TargetAndMeOnSameLine")]
	ActorBufActiveCondType_TargetAndMeOnSameLine = 71,
	[OriginalName("ActorBufActiveCondType_SpecailActorCountBetweenTargetAndMeOnSameLine")]
	ActorBufActiveCondType_SpecailActorCountBetweenTargetAndMeOnSameLine = 72,
	[OriginalName("ActorBufActiveCondType_IsActionInitiatorSkillOwner")]
	ActorBufActiveCondType_IsActionInitiatorSkillOwner = 73,
	[OriginalName("ActorBufActiveCondType_SpecailEnermyDeadStateAndKillByMe")]
	ActorBufActiveCondType_SpecailEnermyDeadStateAndKillByMe = 74,
	[OriginalName("ActorBufActiveCondType_Compare2TargetPlus")]
	ActorBufActiveCondType_Compare2TargetPlus = 75,
	[OriginalName("ActorBufActiveCondType_MoveGrids")]
	ActorBufActiveCondType_MoveGrids = 76,
	[OriginalName("ActorBufActiveCondType_NearTargetCountCompare")]
	ActorBufActiveCondType_NearTargetCountCompare = 77,
	[OriginalName("ActorBufActiveCondType_CondOrCombine")]
	ActorBufActiveCondType_CondOrCombine = 78,
	[OriginalName("ActorBufActiveCondType_CondAndCombine")]
	ActorBufActiveCondType_CondAndCombine = 79,
	[OriginalName("ActorBufActiveCondType_StandOnWeather")]
	ActorBufActiveCondType_StandOnWeather = 80,
	[OriginalName("ActorBufActiveCondType_TargetRevive")]
	ActorBufActiveCondType_TargetRevive = 81,
	[OriginalName("ActorBufActiveCondType_TargetNearbyActorCount")]
	ActorBufActiveCondType_TargetNearbyActorCount = 82,
	[OriginalName("ActorBufActiveCondType_TargetStandOnSPLandform")]
	ActorBufActiveCondType_TargetStandOnSPLandform = 83,
	[OriginalName("ActorBufActiveCondType_BanPassiveSkill")]
	ActorBufActiveCondType_BanPassiveSkill = 84,
	[OriginalName("ActorBufActiveCondType_Compare2TargetUseBeforeCastSkillValue")]
	ActorBufActiveCondType_Compare2TargetUseBeforeCastSkillValue = 85,
	[OriginalName("ActorBufActiveCondType_StandOnAir")]
	ActorBufActiveCondType_StandOnAir = 86,
	[OriginalName("ActorBufActiveCondType_MoralePointCompare")]
	ActorBufActiveCondType_MoralePointCompare = 87,
	[OriginalName("ActorBufActiveCondType_OwnerSign")]
	ActorBufActiveCondType_OwnerSign = 88,
	[OriginalName("ActorBufActiveCondType_PositionDirectionCheckDiagonal")]
	ActorBufActiveCondType_PositionDirectionCheckDiagonal = 89,
	[OriginalName("ActorBufActiveCondType_HasActionChance")]
	ActorBufActiveCondType_HasActionChance = 90,
	[OriginalName("ActorBufActiveCondType_InOpenSpace")]
	ActorBufActiveCondType_InOpenSpace = 91,
	[OriginalName("ActorBufActiveCondType_SelfGodDemonLinkSign")]
	ActorBufActiveCondType_SelfGodDemonLinkSign = 92,
	[OriginalName("ActorBufActiveCondType_InWarFog")]
	ActorBufActiveCondType_InWarFog = 93,
	[OriginalName("ActorBufActiveCondType_BufCategoryCountCompare")]
	ActorBufActiveCondType_BufCategoryCountCompare = 94,
	[OriginalName("ActorBufActiveCondType_LeaveState")]
	ActorBufActiveCondType_LeaveState = 95,
	[OriginalName("ActorBufActiveCondType_SrcActorMoveGridsCompare")]
	ActorBufActiveCondType_SrcActorMoveGridsCompare = 96,
	[OriginalName("ActorBufActiveCondType_IsInSkillCopyProcess")]
	ActorBufActiveCondType_IsInSkillCopyProcess = 97,
	[OriginalName("ActorBufActiveCondType_MoveRoute")]
	ActorBufActiveCondType_MoveRoute = 98,
	[OriginalName("ActorBufActiveCondType_SoulFireLevelCompare")]
	ActorBufActiveCondType_SoulFireLevelCompare = 99,
	[OriginalName("ActorBufActiveCondType_AttackSkillNotBeBreak")]
	ActorBufActiveCondType_AttackSkillNotBeBreak = 100,
	[OriginalName("ActorBufActiveCondType_InGarrisonAttackRange")]
	ActorBufActiveCondType_InGarrisonAttackRange = 101,
	[OriginalName("ActorBufActiveCondType_MoveDirectionSameAsRecord")]
	ActorBufActiveCondType_MoveDirectionSameAsRecord = 102,
	[OriginalName("ActorBufActiveCondType_BufOwnerSkillGroup")]
	ActorBufActiveCondType_BufOwnerSkillGroup = 103,
	[OriginalName("ActorBufActiveCondType_HasActionChanceInGroup")]
	ActorBufActiveCondType_HasActionChanceInGroup = 104,
	[OriginalName("ActorBufActiveCondType_LingMaiGuanZhuCompare")]
	ActorBufActiveCondType_LingMaiGuanZhuCompare = 105,
	[OriginalName("ActorBufActiveCondType_StandOnSPLandSet")]
	ActorBufActiveCondType_StandOnSPLandSet = 106,
	[OriginalName("ActorBufActiveCondType_IsAngerSkill")]
	ActorBufActiveCondType_IsAngerSkill = 107,
	[OriginalName("ActorBufActiveCondType_SixXuanXuActionCompare")]
	ActorBufActiveCondType_SixXuanXuActionCompare = 108,
	[OriginalName("ActorBufActiveCondType_AttackTargetContainsBufCategory")]
	ActorBufActiveCondType_AttackTargetContainsBufCategory = 109,
	[OriginalName("ActorBufActiveCondType_HasSpecialSkillFlag")]
	ActorBufActiveCondType_HasSpecialSkillFlag = 110,
	[OriginalName("ActorBufActiveCondType_IsAttackSrcActorInDir")]
	ActorBufActiveCondType_IsAttackSrcActorInDir = 111,
	[OriginalName("ActorBufActiveCondType_StandOnEnclosure")]
	ActorBufActiveCondType_StandOnEnclosure = 112,
	[OriginalName("ActorBufActiveCondType_AttackTargetStandOnSPLandSet")]
	ActorBufActiveCondType_AttackTargetStandOnSPLandSet = 113,
	[OriginalName("ActorBufActiveCondType_SelfCareer")]
	ActorBufActiveCondType_SelfCareer = 114,
	[OriginalName("ActorBufActiveCondType_SixXuanXuSingleActionCompare")]
	ActorBufActiveCondType_SixXuanXuSingleActionCompare = 115,
	[OriginalName("ActorBufActiveCondType_SelfHasDivineWeaponSkill")]
	ActorBufActiveCondType_SelfHasDivineWeaponSkill = 116,
	[OriginalName("ActorBufActiveCondType_InDangerZone")]
	ActorBufActiveCondType_InDangerZone = 252,
	[OriginalName("ActorBufActiveCondType_HpPercentProbability")]
	ActorBufActiveCondType_HpPercentProbability = 253,
	[OriginalName("ActorBufActiveCondType_SBSectOrganType")]
	ActorBufActiveCondType_SBSectOrganType = 254,
	[OriginalName("ActorBufActiveCondType_PositionDirection")]
	ActorBufActiveCondType_PositionDirection = 255,
	[OriginalName("ActorBufActiveCondType_TargetIsWuKong")]
	ActorBufActiveCondType_TargetIsWuKong = 256,
	[OriginalName("ActorBufActiveCondType_ActiveSkillOverHealEffect")]
	ActorBufActiveCondType_ActiveSkillOverHealEffect = 257,
	[OriginalName("ActorBufActiveCondType_TargetIsSummon")]
	ActorBufActiveCondType_TargetIsSummon = 258
}
