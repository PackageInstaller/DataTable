using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufActiveCondFactory
{
	public static ActorBufActiveCondBase _0024pj(ConfigDataActorBufActiveCondInfo p1)
	{
		switch (p1.ActiveCondType)
		{
		case ActorBufActiveCondType.ActorBufActiveCondType_HpPercent:
			return new ActorBufActiveCondHpPercent(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActorSignRestraint:
			return new ActorBufActiveCondActorSignRestraint(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearbyFriendlyCount:
			return new ActorBufActiveCondNearbyFriendlyCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearbyEnemyCount:
			return new ActorBufActiveCondNearbyEnemyCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetEthnic:
			return new ActorBufActiveCondActiveSkillTargetsContainsEthnic(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Probability:
			return new ActorBufActiveCondProbability(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackSkillGroup:
			return new ActorBufActiveCondAttackSkillGroup(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackSkillSign:
			return new ActorBufActiveCondAttackSkillSign(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillAttackEffect:
			return new ActorBufActiveCondActiveSkillAttackEffect(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillGroup:
			return new ActorBufActiveCondActiveSkillGroup(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HasSpecialSkillFlag:
			return new ActorBufActiveCondHasSpecialSkillFlag(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsAttackSrcActorInDir:
			return new ActorBufActiveCondIsAttackSrcActorInDir(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TriggerStageTypeStage:
			return new ActorBufActiveCondTriggerStage(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetHpPercent:
			return new ActorBufActiveCondAttackTargetHpPercent(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetContainsBufCategory:
			return new ActorBufActiveCondAttackTargetContainsBufCategory(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiator:
			return new ActorBufActiveCondActionInitiator(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsSkillOwner:
			return new ActorBufActiveCondIsSkillOwner(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsSkillTarget:
			return new ActorBufActiveCondIsSkillTarget(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackStage:
			return new ActorBufActiveCondAttackStage(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Compare2Target:
			return new ActorBufActiveCondCompare2Target(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsBufCategory:
			return new ActorBufActiveCondContainsBufCategory(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetClique:
			return new ActorBufActiveCondTargetClique(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetGender:
			return new ActorBufActiveCondTargetGender(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCareer:
			return new ActorBufActiveCondTargetCareer(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SelfCareer:
			return new ActorBufActiveCondSelfCareer(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SelfHasDivineWeaponSkill:
			return new ActorBufActiveCondSelfHasDivineWeaponSkill(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetSign:
			return new ActorBufActiveCondTargetSign(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCamp:
			return new ActorBufActiveCondTargetCamp(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCountDamage:
			return new ActorBufActiveCondTargetCountDamage(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCountDamageNearSrcActor:
			return new ActorBufActiveCondTargetCountDamageNearSrcActor(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SkillID:
			return new ActorBufActiveCondSkillId(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DeadState:
			return new ActorBufActiveCondDeadState(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ShieldEffective:
			return new ActorBufActiveCondShieldEffective(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DmgHpPercent:
			return new ActorBufActiveCondDmgHpPercent(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_CanAction:
			return new ActorBufActiveCondCanAction(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillCastDistance:
			return new ActorBufActiveCondActiveSkillCastDistance(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillCastDistanceCenter:
			return new ActorBufActiveCondActiveSkillCastDistanceCenter(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DmgBySrcActor:
			return new ActorBufActiveCondDmgBySrcActor(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DmgBySrcActorTeamType:
			return new ActorBufActiveCondDmgBySrcActorTeamType(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OpponentInCommonSkillRange:
			return new ActorBufActiveCondInNAttRange(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearTargetCount:
			return new ActorBufActiveCondNearbyTargetCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MovePoint:
			return new ActorBufActiveCondMovementPoint(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufLevel:
			return new ActorBufActiveCondBufLevel(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufCategoryLevel:
			return new ActorBufActiveCondBufCategoryLevel(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DissatisfyCareerAttackFast:
			return new ActorBufActiveCondDissatisfyCareerAttackFast(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SrcActorAlive:
			return new ActorBufActiveCondSrcActorAlive(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetIsSrcActor:
			return new ActorBufActiveCondTargetIsSrcActor(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_FacilitieCount:
			return new ActorBufActiveCondFacilitieCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearFacilitiesCount:
			return new ActorBufActiveCondNearFacilitieCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NumberOfSkillInCD:
			return new ActorBufActiveCondNumberOfSkillInCD(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnSPLandform:
			return new ActorBufActiveCondStandOnSPLandform(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_KillByHeal2DamageIfDie:
			return new ActorBufActiveCondKillByHeal2DamageIfDie(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetBufLevel:
			return new ActorBufActiveCondTargetBufLevel(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorHasExtraMoveChance:
			return new ActorBufActiveCondActionInitiatorHasExtraMoveChance(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorIsMyCamp:
			return new ActorBufActiveCondActionInitiatorIsMyCamp(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorIsActiveSkillOwner:
			return new ActorBufActiveCondActionInitiatorIsActiveSkillOwner(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorIsDead:
			return new ActorBufActiveCondActionInitiatorIsDead(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetSumNumberOfSkillInCD:
			return new ActorBufActiveCondAttackTargetSumNumberOfSkillInCD(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsSkillOwnerIngoreBattleActionStage:
			return new ActorBufActiveCondIsSkillOwnerIngoreBattleActionStage(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsBufAndSrcIsMe:
			return new ActorBufActiveCondContainsBufAndSrcIsMe(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SpecailBuffIsNotInCd:
			return new ActorBufActiveCondSpecailBuffIsNotInCd(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetDeadState:
			return new ActorBufActiveCondTargetDeadState(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetDeadStateAndKillByMe:
			return new ActorBufActiveCondTargetDeadStateAndKillByMe(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AnyEnermyDeadState:
			return new ActorBufActiveCondAnyEnermyDeadState(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AnyEnermyDeadStateAndKillByMe:
			return new ActorBufActiveCondAnyEnermyDeadStateAndKillByMe(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SpecailEnermyDeadStateAndKillByMe:
			return new ActorBufActiveCondSpecailEnermyDeadStateAndKillByMe(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OriginalPosNearbyFriendlyCount:
			return new ActorBufActiveCondOriginalPosNearbyFriendlyCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OriginalPosNearbyEnemyCount:
			return new ActorBufActiveCondOriginalPosNearbyEnemyCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillCasterAndMeDistance:
			return new ActorBufActiveCondActiveSkillCasterAndMeDistance(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsSkillIDNotInCd:
			return new ActorBufActiveCondContainsSkillIDNotInCd(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsSkillID:
			return new ActorBufActiveCondContainsSkillID(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SkillAngerSlotStatus:
			return new ActorBufActiveCondSkillAngerSlotStatus(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsStandOnCountlessTiesSegment:
			return new ActorBufActiveCondIsStandOnCountlessTiesSegment(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AllSkillInCD:
			return new ActorBufActiveCondAllSkillInCD(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetAndMeOnSameLine:
			return new ActorBufActiveCondTargetAndMeOnSameLine(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SpecailActorCountBetweenTargetAndMeOnSameLine:
			return new ActorBufActiveCondSpecailActorCountBetweenTargetAndMeOnSameLine(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsActionInitiatorSkillOwner:
			return new ActorBufActiveCondIsActionInitiatorSkillOwner(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InDangerZone:
			return new ActorBufActiveCondInDangerZone(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Compare2TargetPlus:
			return new ActorBufActiveCondCompare2TargetPlus(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Compare2TargetUseBeforeCastSkillValue:
			return new ActorBufActiveCondCompare2TargetUseBeforeCastSkillValue(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoveGrids:
			return new ActorBufActiveCondMoveGrids(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearTargetCountCompare:
			return new ActorBufActiveCondNearTargetCountCompare(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_CondAndCombine:
			return new ActorBufActiveCondAnd(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_CondOrCombine:
			return new ActorBufActiveCondOr(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnWeather:
			return new ActorBufActiveCondStandOnWeather(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnEnclosure:
			return new ActorBufActiveCondStandOnEnclosure(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HpPercentProbability:
			return new ActorBufActiveCondHpPercentProbability(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetRevive:
			return new ActorBufActiveCondTargetRevive(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetNearbyActorCount:
			return new ActorBufActiveCondTargetNearbyActorCount(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetStandOnSPLandform:
			return new ActorBufActiveCondTargetStandOnSPLandform(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SBSectOrganType:
			return new ActorBufActiveCondSBSectOrganType(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_PositionDirection:
			return new ActorBufActiveCondPositionDirection(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BanPassiveSkill:
			return new ActorBufActiveCondBanPassiveSkill(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetIsWuKong:
			return new ActorBufActiveCondTargetIsWuKong(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillOverHealEffect:
			return new ActorBufActiveCondActiveSkillOverHealEffect(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnAir:
			return new ActorBufActiveCondStandOnAir(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoralePointCompare:
			return new ActorBufActiveCondMoralePointCompare(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OwnerSign:
			return new ActorBufActiveCondOwnerSign(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_PositionDirectionCheckDiagonal:
			return new ActorBufActiveCondPositionDirectionCheckDiagonal(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HasActionChance:
			return new ActorBufActiveCondHasActionChance(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HasActionChanceInGroup:
			return new ActorBufActiveCondHasActionChanceInGroup(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InOpenSpace:
			return new ActorBufActiveCondInOpenSpace(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SelfGodDemonLinkSign:
			return new ActorBufActiveCondSelfGodDemonLinkSign(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InWarFog:
			return new ActorBufActiveCondInWarFog(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufCategoryCountCompare:
			return new ActorBufActiveCondBufCategoryCountCompare(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufOwnerSkillGroup:
			return new ActorBufActiveCondBufOwnerSkillGroup(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_LeaveState:
			return new ActorBufActiveCondLeaveState(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SrcActorMoveGridsCompare:
			return new ActorBufActiveCondSrcActorMoveGridsCompare(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsInSkillCopyProcess:
			return new ActorBufActiveCondIsInSkillCopyProcess(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoveRoute:
			return new ActorBufActiveCondMoveRoute(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SoulFireLevelCompare:
			return new ActorBufActiveCondSoulFireLevelCompare(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackSkillNotBeBreak:
			return new ActorBufActiveCondAttackSkillNotBeBreak(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InGarrisonAttackRange:
			return new ActorBufActiveCondInGarrisonAttackRange(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoveDirectionSameAsRecord:
			return new ActorBufActiveCondMoveDirectionSameAsRecord(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetIsSummon:
			return new ActorBufActiveCondTargetIsSummon(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_LingMaiGuanZhuCompare:
			return new ActorBufActiveCondLingMaiGuanZhuCompare(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnSPLandSet:
			return new ActorBufActiveCondStandOnSPLandSet(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetStandOnSPLandSet:
			return new ActorBufActiveCondAttackTargetStandOnSPLandSet(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsAngerSkill:
			return new ActorBufActiveCondIsAngerSkill(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SixXuanXuSingleActionCompare:
			return new ActorBufActiveCondSixXuanXuSingleActionCompare(p1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SixXuanXuActionCompare:
			return new ActorBufActiveCondSixXuanXuActionCompare(p1);
		default:
			throw new ArgumentOutOfRangeException();
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillIsOugi:
		case ActorBufActiveCondType.ActorBufActiveCondType_InvolveFinalCalc:
			return null;
		}
	}
}
