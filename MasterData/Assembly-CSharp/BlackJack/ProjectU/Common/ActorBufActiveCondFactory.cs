using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufActiveCondFactory
{
	public static ActorBufActiveCondBase _0024pj(ConfigDataActorBufActiveCondInfo _1)
	{
		switch (_1.ActiveCondType)
		{
		case ActorBufActiveCondType.ActorBufActiveCondType_HpPercent:
			return new ActorBufActiveCondHpPercent(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActorSignRestraint:
			return new ActorBufActiveCondActorSignRestraint(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearbyFriendlyCount:
			return new ActorBufActiveCondNearbyFriendlyCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearbyEnemyCount:
			return new ActorBufActiveCondNearbyEnemyCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetEthnic:
			return new ActorBufActiveCondActiveSkillTargetsContainsEthnic(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Probability:
			return new ActorBufActiveCondProbability(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackSkillGroup:
			return new ActorBufActiveCondAttackSkillGroup(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackSkillSign:
			return new ActorBufActiveCondAttackSkillSign(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillAttackEffect:
			return new ActorBufActiveCondActiveSkillAttackEffect(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillGroup:
			return new ActorBufActiveCondActiveSkillGroup(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HasSpecialSkillFlag:
			return new ActorBufActiveCondHasSpecialSkillFlag(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsAttackSrcActorInDir:
			return new ActorBufActiveCondIsAttackSrcActorInDir(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TriggerStageTypeStage:
			return new ActorBufActiveCondTriggerStage(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetHpPercent:
			return new ActorBufActiveCondAttackTargetHpPercent(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetContainsBufCategory:
			return new ActorBufActiveCondAttackTargetContainsBufCategory(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiator:
			return new ActorBufActiveCondActionInitiator(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsSkillOwner:
			return new ActorBufActiveCondIsSkillOwner(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsSkillTarget:
			return new ActorBufActiveCondIsSkillTarget(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackStage:
			return new ActorBufActiveCondAttackStage(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Compare2Target:
			return new ActorBufActiveCondCompare2Target(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsBufCategory:
			return new ActorBufActiveCondContainsBufCategory(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetClique:
			return new ActorBufActiveCondTargetClique(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetGender:
			return new ActorBufActiveCondTargetGender(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCareer:
			return new ActorBufActiveCondTargetCareer(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SelfCareer:
			return new ActorBufActiveCondSelfCareer(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetSign:
			return new ActorBufActiveCondTargetSign(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCamp:
			return new ActorBufActiveCondTargetCamp(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCountDamage:
			return new ActorBufActiveCondTargetCountDamage(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetCountDamageNearSrcActor:
			return new ActorBufActiveCondTargetCountDamageNearSrcActor(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SkillID:
			return new ActorBufActiveCondSkillId(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DeadState:
			return new ActorBufActiveCondDeadState(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ShieldEffective:
			return new ActorBufActiveCondShieldEffective(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DmgHpPercent:
			return new ActorBufActiveCondDmgHpPercent(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_CanAction:
			return new ActorBufActiveCondCanAction(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillCastDistance:
			return new ActorBufActiveCondActiveSkillCastDistance(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillCastDistanceCenter:
			return new ActorBufActiveCondActiveSkillCastDistanceCenter(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DmgBySrcActor:
			return new ActorBufActiveCondDmgBySrcActor(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DmgBySrcActorTeamType:
			return new ActorBufActiveCondDmgBySrcActorTeamType(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OpponentInCommonSkillRange:
			return new ActorBufActiveCondInNAttRange(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearTargetCount:
			return new ActorBufActiveCondNearbyTargetCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MovePoint:
			return new ActorBufActiveCondMovementPoint(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufLevel:
			return new ActorBufActiveCondBufLevel(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufCategoryLevel:
			return new ActorBufActiveCondBufCategoryLevel(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_DissatisfyCareerAttackFast:
			return new ActorBufActiveCondDissatisfyCareerAttackFast(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SrcActorAlive:
			return new ActorBufActiveCondSrcActorAlive(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetIsSrcActor:
			return new ActorBufActiveCondTargetIsSrcActor(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_FacilitieCount:
			return new ActorBufActiveCondFacilitieCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearFacilitiesCount:
			return new ActorBufActiveCondNearFacilitieCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NumberOfSkillInCD:
			return new ActorBufActiveCondNumberOfSkillInCD(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnSPLandform:
			return new ActorBufActiveCondStandOnSPLandform(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_KillByHeal2DamageIfDie:
			return new ActorBufActiveCondKillByHeal2DamageIfDie(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetBufLevel:
			return new ActorBufActiveCondTargetBufLevel(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorHasExtraMoveChance:
			return new ActorBufActiveCondActionInitiatorHasExtraMoveChance(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorIsMyCamp:
			return new ActorBufActiveCondActionInitiatorIsMyCamp(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorIsActiveSkillOwner:
			return new ActorBufActiveCondActionInitiatorIsActiveSkillOwner(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActionInitiatorIsDead:
			return new ActorBufActiveCondActionInitiatorIsDead(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetSumNumberOfSkillInCD:
			return new ActorBufActiveCondAttackTargetSumNumberOfSkillInCD(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsSkillOwnerIngoreBattleActionStage:
			return new ActorBufActiveCondIsSkillOwnerIngoreBattleActionStage(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsBufAndSrcIsMe:
			return new ActorBufActiveCondContainsBufAndSrcIsMe(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SpecailBuffIsNotInCd:
			return new ActorBufActiveCondSpecailBuffIsNotInCd(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetDeadState:
			return new ActorBufActiveCondTargetDeadState(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetDeadStateAndKillByMe:
			return new ActorBufActiveCondTargetDeadStateAndKillByMe(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AnyEnermyDeadState:
			return new ActorBufActiveCondAnyEnermyDeadState(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AnyEnermyDeadStateAndKillByMe:
			return new ActorBufActiveCondAnyEnermyDeadStateAndKillByMe(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SpecailEnermyDeadStateAndKillByMe:
			return new ActorBufActiveCondSpecailEnermyDeadStateAndKillByMe(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OriginalPosNearbyFriendlyCount:
			return new ActorBufActiveCondOriginalPosNearbyFriendlyCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OriginalPosNearbyEnemyCount:
			return new ActorBufActiveCondOriginalPosNearbyEnemyCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillCasterAndMeDistance:
			return new ActorBufActiveCondActiveSkillCasterAndMeDistance(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsSkillIDNotInCd:
			return new ActorBufActiveCondContainsSkillIDNotInCd(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ContainsSkillID:
			return new ActorBufActiveCondContainsSkillID(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SkillAngerSlotStatus:
			return new ActorBufActiveCondSkillAngerSlotStatus(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsStandOnCountlessTiesSegment:
			return new ActorBufActiveCondIsStandOnCountlessTiesSegment(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AllSkillInCD:
			return new ActorBufActiveCondAllSkillInCD(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetAndMeOnSameLine:
			return new ActorBufActiveCondTargetAndMeOnSameLine(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SpecailActorCountBetweenTargetAndMeOnSameLine:
			return new ActorBufActiveCondSpecailActorCountBetweenTargetAndMeOnSameLine(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsActionInitiatorSkillOwner:
			return new ActorBufActiveCondIsActionInitiatorSkillOwner(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InDangerZone:
			return new ActorBufActiveCondInDangerZone(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Compare2TargetPlus:
			return new ActorBufActiveCondCompare2TargetPlus(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_Compare2TargetUseBeforeCastSkillValue:
			return new ActorBufActiveCondCompare2TargetUseBeforeCastSkillValue(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoveGrids:
			return new ActorBufActiveCondMoveGrids(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_NearTargetCountCompare:
			return new ActorBufActiveCondNearTargetCountCompare(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_CondAndCombine:
			return new ActorBufActiveCondAnd(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_CondOrCombine:
			return new ActorBufActiveCondOr(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnWeather:
			return new ActorBufActiveCondStandOnWeather(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnEnclosure:
			return new ActorBufActiveCondStandOnEnclosure(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HpPercentProbability:
			return new ActorBufActiveCondHpPercentProbability(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetRevive:
			return new ActorBufActiveCondTargetRevive(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetNearbyActorCount:
			return new ActorBufActiveCondTargetNearbyActorCount(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetStandOnSPLandform:
			return new ActorBufActiveCondTargetStandOnSPLandform(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SBSectOrganType:
			return new ActorBufActiveCondSBSectOrganType(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_PositionDirection:
			return new ActorBufActiveCondPositionDirection(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BanPassiveSkill:
			return new ActorBufActiveCondBanPassiveSkill(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetIsWuKong:
			return new ActorBufActiveCondTargetIsWuKong(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillOverHealEffect:
			return new ActorBufActiveCondActiveSkillOverHealEffect(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnAir:
			return new ActorBufActiveCondStandOnAir(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoralePointCompare:
			return new ActorBufActiveCondMoralePointCompare(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_OwnerSign:
			return new ActorBufActiveCondOwnerSign(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_PositionDirectionCheckDiagonal:
			return new ActorBufActiveCondPositionDirectionCheckDiagonal(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HasActionChance:
			return new ActorBufActiveCondHasActionChance(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_HasActionChanceInGroup:
			return new ActorBufActiveCondHasActionChanceInGroup(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InOpenSpace:
			return new ActorBufActiveCondInOpenSpace(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SelfGodDemonLinkSign:
			return new ActorBufActiveCondSelfGodDemonLinkSign(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InWarFog:
			return new ActorBufActiveCondInWarFog(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufCategoryCountCompare:
			return new ActorBufActiveCondBufCategoryCountCompare(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_BufOwnerSkillGroup:
			return new ActorBufActiveCondBufOwnerSkillGroup(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_LeaveState:
			return new ActorBufActiveCondLeaveState(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SrcActorMoveGridsCompare:
			return new ActorBufActiveCondSrcActorMoveGridsCompare(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsInSkillCopyProcess:
			return new ActorBufActiveCondIsInSkillCopyProcess(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoveRoute:
			return new ActorBufActiveCondMoveRoute(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SoulFireLevelCompare:
			return new ActorBufActiveCondSoulFireLevelCompare(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackSkillNotBeBreak:
			return new ActorBufActiveCondAttackSkillNotBeBreak(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_InGarrisonAttackRange:
			return new ActorBufActiveCondInGarrisonAttackRange(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_MoveDirectionSameAsRecord:
			return new ActorBufActiveCondMoveDirectionSameAsRecord(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_TargetIsSummon:
			return new ActorBufActiveCondTargetIsSummon(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_LingMaiGuanZhuCompare:
			return new ActorBufActiveCondLingMaiGuanZhuCompare(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_StandOnSPLandSet:
			return new ActorBufActiveCondStandOnSPLandSet(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_AttackTargetStandOnSPLandSet:
			return new ActorBufActiveCondAttackTargetStandOnSPLandSet(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_IsAngerSkill:
			return new ActorBufActiveCondIsAngerSkill(_1);
		case ActorBufActiveCondType.ActorBufActiveCondType_SixXuanXuActionCompare:
			return new ActorBufActiveCondSixXuanXuActionCompare(_1);
		default:
			throw new ArgumentOutOfRangeException();
		case ActorBufActiveCondType.ActorBufActiveCondType_ActiveSkillIsOugi:
		case ActorBufActiveCondType.ActorBufActiveCondType_InvolveFinalCalc:
			return null;
		}
	}
}
