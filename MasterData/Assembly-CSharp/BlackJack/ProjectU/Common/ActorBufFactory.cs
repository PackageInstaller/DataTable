using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorBufFactory
{
	public static ActorBufBase _0024YO(int _1, int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1)
	{
		ActorBufBase actorBufBase = null;
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo != null)
		{
			switch (configDataActorBufInfo.FuncType)
			{
			case BufFuncType.BufFuncType_Common:
				actorBufBase = new ActorBufPropertiesModify(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CooperateAttack:
				actorBufBase = new ActorBufCooperateAttack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CooperateDefend:
				actorBufBase = new ActorBufCooperateDefend(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReduceCooperateDefend:
				actorBufBase = new ActorBufReduceCooperateDefend(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Aura:
				actorBufBase = new ActorBufAura(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CreateAreaBySelfLocation:
				actorBufBase = new ActorBufCreateAreaBySelfLocation(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Pack:
				actorBufBase = new ActorBufPack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SkillSignChange:
				actorBufBase = new ActorBufSkillSignChange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SignChange:
				actorBufBase = new ActorBufSignChange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Immune:
				actorBufBase = new ActorBufImmune(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal2Damage:
				actorBufBase = new ActorBufHeal2Damage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnStage:
				actorBufBase = new ActorBufAttachBuf4SelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfOnStage:
				actorBufBase = new ActorBufAttachBufBySelf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBuf4SelfOnStage:
				actorBufBase = new ActorBufDisperseBuf4Self(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill:
				actorBufBase = new ActorBufDuplicateBufBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivertBufBeforeCastSkill:
				actorBufBase = new ActorBufDivertBufBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivertBufAfterCastSkill:
				actorBufBase = new ActorBufDivertBufAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivertBufBySelfOnStage:
				actorBufBase = new ActorBufDivertBufBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill:
				actorBufBase = new ActorBufDivertBuf2SrcActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DuplicateBufAfterCastSkill:
				actorBufBase = new ActorBufDuplicateBufAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufDuplicateBufBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DuplicateBufBySelfImm:
				actorBufBase = new ActorBufDuplicateBufBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill:
				actorBufBase = new ActorBufStealBufFromOpponentsBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill:
				actorBufBase = new ActorBufStealBufFromOpponentsAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfOnStage:
				actorBufBase = new ActorBufDisperseBufBySelf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttackTypeExchange:
				actorBufBase = new ActorBufAttackTypeExchange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombat:
				actorBufBase = new ActorBufPropertiesModifyCombat(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatConversion:
				actorBufBase = new ActorBufPropertiesModifyCombatConversion(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatConversionBySrcActor:
				actorBufBase = new ActorBufPropertiesModifyCombatConversionBySrcActor(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByHpLoss:
				actorBufBase = new ActorBufPropertiesModifyCombatByHpLoss(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByMoveDistanceOnlyAttacker:
				actorBufBase = new ActorBufPropertiesModifyCombatByMoveDistanceOnlyAttacker(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByTargetDistance:
				actorBufBase = new ActorBufPropertiesModifyCombatByTargetDistance(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillType(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillId(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillIdImm:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillIdImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4CurActiveSkill:
				actorBufBase = new ActorBufRemoveCD4CurActiveSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_GotoOrgPosition:
				actorBufBase = new ActorBufGotoOrgPosition(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExchangePosition:
				actorBufBase = new ActorBufExchangePosition(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufBeforeCastSkill:
				actorBufBase = new ActorBufDisperseBufBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufAfterCastSkill:
				actorBufBase = new ActorBufDisperseBufAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealBySelfBeforeCastSkill:
				actorBufBase = new ActorBufHealBySelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealBySelfAfterCastSkill:
				actorBufBase = new ActorBufHealBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfBeforeCastSkill:
				actorBufBase = new ActorBufDamageBySelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill:
				actorBufBase = new ActorBufDamageBySpecialActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySpecialActorImm:
				actorBufBase = new ActorBufDamageBySpecialActorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill:
				actorBufBase = new ActorBufDamage2OpponentsBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill:
				actorBufBase = new ActorBufDamage2OpponentsAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkill:
				actorBufBase = new ActorBufAttachBufAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2:
				actorBufBase = new ActorBufAttachBufAfterCastSkillVersion2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkillStage2:
				actorBufBase = new ActorBufAttachBufAfterCastSkillStage2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack:
				actorBufBase = new ActorBufAttachBuf4SelfBeforeAttack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack:
				actorBufBase = new ActorBufAttachBuf4SelfAfterAttack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Bloodsuck:
				actorBufBase = new ActorBufBloodsuck(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BloodSuckImm:
				actorBufBase = new ActorBufBloodsuckImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Rebound:
				actorBufBase = new ActorBufRebound(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufBySelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufAttachBufBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill:
				actorBufBase = new ActorBufAttachBufByTargetAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill:
				actorBufBase = new ActorBufAttachBufBySpecialActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufByTargetOnStage:
				actorBufBase = new ActorBufAttachBufByTargetOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage:
				actorBufBase = new ActorBufAttachBufBySpecialActorOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill:
				actorBufBase = new ActorBufDisperseBufBySelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufDisperseBufBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill:
				actorBufBase = new ActorBufDisperseBufByTargetAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal4SelfOnStage:
				actorBufBase = new ActorBufHeal4Self(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage4SelfOnStage:
				actorBufBase = new ActorBufDamage4Self(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealBySelfOnStage:
				actorBufBase = new ActorBufHealBySelf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage:
				actorBufBase = new ActorBufHealBySelfAndFacilitie(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemainMovepointTransfer2MovepointMax:
				actorBufBase = new ActorBufRemainMovepointTransfer2MovepointMax(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill:
				actorBufBase = new ActorBufHeal4SelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal4SelfAfterCastSkill:
				actorBufBase = new ActorBufHeal4SelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage4SelfImm:
				actorBufBase = new ActorBufDamage4SelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage4ActionInitiatorImm:
				actorBufBase = new ActorBufDamage4ActionInitiatorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill:
				actorBufBase = new ActorBufDamage4SelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage4SelfAfterCastSkill:
				actorBufBase = new ActorBufDamage4SelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CastSkillBySelfOnSelfDead:
				actorBufBase = new ActorBufCastSkillBySelfOnSelfDead(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDead:
				actorBufBase = new ActorBufAttachBuf4SelfOnOtherDead(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfOnStage:
				actorBufBase = new ActorBufDamageBySelf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySPLandOnStage:
				actorBufBase = new ActorBufDamageBySPLandOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfImm:
				actorBufBase = new ActorBufDamageBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill:
				actorBufBase = new ActorBufHeal2OpponentsAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealByTargetAfterCastSkill:
				actorBufBase = new ActorBufHealByTargetAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealByTargetOnStage:
				actorBufBase = new ActorBufHealByTargetOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealBySpecialActorOnStage:
				actorBufBase = new ActorBufHealBySpecialActorOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageByTargetAfterCastSkill:
				actorBufBase = new ActorBufDamageByTargetAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageByTargetImm:
				actorBufBase = new ActorBufDamageByTargetImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraMove:
				actorBufBase = new ActorBufExtraMove(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraMoveVersion2:
				actorBufBase = new ActorBufExtraMoveVersion2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraAction:
				actorBufBase = new ActorBufExtraAction(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ModifyP1OnExtraAction:
				actorBufBase = new ActorBufModifyP1OnExtraAction(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability:
				actorBufBase = new ActorBufAttachBufAfterCastSkill2Probability(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealSource2Damage:
				actorBufBase = new ActorBufHealSource2Damage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange:
				actorBufBase = new ActorBufAttachBufAfterCastSkillByDamage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonOnStage:
				actorBufBase = new ActorBufSummon(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonAfterCastSkill:
				actorBufBase = new ActorBufSummonAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonByTargetAfterCastSkill:
				actorBufBase = new ActorBufSummonByTargetAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufImm:
				actorBufBase = new ActorBufAttachBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufImm:
				actorBufBase = new ActorBufDisperseBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DetachBufImm:
				actorBufBase = new ActorBufDetachBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4Self:
				actorBufBase = new ActorBufAttachBuf4Self(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBuf4Self:
				actorBufBase = new ActorBufDisperseBuf4Self(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2Opponents:
				actorBufBase = new ActorBufAttachBuf2Opponents(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2OpponentsOnDeath:
				actorBufBase = new ActorBufAttachBuf2OpponentsOnDeath(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2MyKillerOnDeath:
				actorBufBase = new ActorBufAttachBuf2MyKillerOnDeath(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBuf2Opponents:
				actorBufBase = new ActorBufDisperseBuf2Opponents(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceByAttrOnStage:
				actorBufBase = new ActorBufReplaceByAttr(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BloodsuckBySelf:
				actorBufBase = new ActorBufBloodsuckBySelf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill:
				actorBufBase = new ActorBufReplaceBufBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceBufAfterCastSkill:
				actorBufBase = new ActorBufReplaceBufAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceBufImm:
				actorBufBase = new ActorBufReplaceBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceBufImmVersion2:
				actorBufBase = new ActorBufReplaceBufImmVersion2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReviveAfterDead:
				actorBufBase = new ActorBufReviveAfterDead(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilityOnStage:
				actorBufBase = new ActorBufSummonFacilityOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage:
				actorBufBase = new ActorBufSummonFacilityBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySelfImm:
				actorBufBase = new ActorBufSummonFacilitiesBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill:
				actorBufBase = new ActorBufSummonFacilityBySelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DeleteFacilityBySelfImm:
				actorBufBase = new ActorBufDeleteFacilityBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BanSpecificActiveSkill:
				actorBufBase = new ActorBufBanSpecificActiveSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BanSpecificActiveSkillBySkillGroup:
				actorBufBase = new ActorBufBanSpecificActiveSkillBySkillGroup(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReviveAfterDeadWithSlaver:
				actorBufBase = new ActorBufReviveAfterDeadWithSlaver(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceOnMasterRevive:
				actorBufBase = new ActorBufReplaceOnMasterRevive(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_MirrorSkill:
				actorBufBase = new ActorBufMirrorSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RetreatImm:
				actorBufBase = new ActorBufRetreatImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeTeam:
				actorBufBase = new ActorBufChangeTeam(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillImm:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerSrcFacilitieImm:
				actorBufBase = new ActorBufTriggerSrcFacilitieImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerFacilitieImm:
				actorBufBase = new ActorBufTriggerFacilitieImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeFacilitieStateOnGroundBuf:
				actorBufBase = new ActorBufChangeFacilitieStateOnGroundBuf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByMoveDistance:
				actorBufBase = new ActorBufDamageBySelfByMoveDistance(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CostSelfHpBeforeCastSkill:
				actorBufBase = new ActorBufCostSelfHpBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CostSelfHpAfterCastSkill:
				actorBufBase = new ActorBufCostSelfHpAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CostSelfHpImm:
				actorBufBase = new ActorBufCostSelfHpImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvertBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvertAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage:
				actorBufBase = new ActorBufAttachBufOrConvert4SelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvert2SrcActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvert2SrcActorBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveFacilitieAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveFacilitieAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfImm:
				actorBufBase = new ActorBufPassiveMoveBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfOnStage:
				actorBufBase = new ActorBufPassiveMoveBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetAfterCastSkill:
				actorBufBase = new ActorBufTeleportToRandomTargetAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetOnStage:
				actorBufBase = new ActorBufTeleportToRandomTargetOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill:
				actorBufBase = new ActorBufTeleportOpponentsNearSelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill:
				actorBufBase = new ActorBufSpreadBufBySelfBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufSpreadBufBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfOnStage:
				actorBufBase = new ActorBufSpreadBufBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill:
				actorBufBase = new ActorBufSpreadBufByOpponentAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelf:
				actorBufBase = new ActorBufSpreadBufBySelf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfImm:
				actorBufBase = new ActorBufSpreadBufBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RandomShiftSingleBySelfOnStage:
				actorBufBase = new ActorBufRandomShiftSingleBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill:
				actorBufBase = new ActorBufRandomShiftSingleAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveByTargetAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill:
				actorBufBase = new ActorBufReduceBufLvlAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReduceBufLvlImm:
				actorBufBase = new ActorBufReduceBufLvlImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReduceBufLvlOnStage:
				actorBufBase = new ActorBufReduceBufLvlOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillByPetsOnStage:
				actorBufBase = new ActorBufRemove4ActiveSkillByPetsOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill:
				actorBufBase = new ActorBufAddAnger4CurActiveSkillAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill:
				actorBufBase = new ActorBufRemoveCD4CurActiveAOESkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill:
				actorBufBase = new ActorBufReplaceOtherBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage:
				actorBufBase = new ActorBufReplaceOtherBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceOnDeath:
				actorBufBase = new ActorBufReplaceOnDeath(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Replace4SelfImm:
				actorBufBase = new ActorBufReplace4SelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraSkill:
				actorBufBase = new ActorBufExtraSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfFromCooperateAfterCastSkill:
				actorBufBase = new ActorBufAttachBuf4SelfFromCooperateAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByOtherCharacter:
				actorBufBase = new ActorBufPropertiesModifyCombatByOtherCharacter(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReviveAfterDeadFinal:
				actorBufBase = new ActorBufReviveAfterDeadFinal(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatBySrcHpLoss:
				actorBufBase = new ActorBufPropertiesModifyCombatBySrcHpLoss(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatBySrcHpRemain:
				actorBufBase = new ActorBufPropertiesModifyCombatBySrcHpRemain(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CreateSPLandformAfterCastSkill:
				actorBufBase = new ActorBufCreateSPLandformAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CreateSPLandformByMove:
				actorBufBase = new ActorBufCreateSPLandformByMove(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealBySelfImm:
				actorBufBase = new ActorBufHealBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_MetamorphosisImm:
				actorBufBase = new ActorBufMetamorphosisImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BanlanceHpOnStage:
				actorBufBase = new ActorBufBanlanceHpOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill:
				actorBufBase = new ActorBufDamageSrcActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill:
				actorBufBase = new ActorBufDisperseSrcActorBufAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseSrcActorBufOnStage:
				actorBufBase = new ActorBufDisperseSrcActorBufOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseSrcActorBufImm:
				actorBufBase = new ActorBufDisperseSrcActorBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterRevive:
				actorBufBase = new ActorBufAttachBufAfterRevive(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage:
				actorBufBase = new ActorBufBanlanceHpAndHealByMagitAttackOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill:
				actorBufBase = new ActorBufHeal4SelfBySrcActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveByMoveDistanceAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveByMoveDistanceAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByBufCategorySet:
				actorBufBase = new ActorBufPropertiesModifyCombatByBufCategorySet(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ProvideExtraBufWhenAttachBuf:
				actorBufBase = new ActorBufProvideExtraBufWhenAttachBuf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill:
				actorBufBase = new ActorBufHeal4SelfByHitNumberAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ImmuneSelectSrcActor:
				actorBufBase = new ActorBufImmuneSelectSrcActor(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByAttackTargetHpRemain:
				actorBufBase = new ActorBufPropertiesModifyCombatByAttackTargetHpRemain(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage:
				actorBufBase = new ActorBufHeal4SrcActorBySelf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement:
				actorBufBase = new ActorBufAttachBuf4SelfFromAccumulatedMovement(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CanGuardAttack:
				actorBufBase = new ActorBufCanGuardAttack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveGuardAttack:
				actorBufBase = new ActorBufPassiveGuardAttack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnDefaultActorActive:
				actorBufBase = new ActorBufAttachBuf4SelfOnDefaultActorActive(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill:
				actorBufBase = new ActorBufTriggerBuffBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerBuffImm:
				actorBufBase = new ActorBufTriggerBuffImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveActionInitiatorImm:
				actorBufBase = new ActorBufPassiveMoveActionInitiatorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDeadAndKillByMe:
				actorBufBase = new ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill:
				actorBufBase = new ActorBufAttachBuf2SrcActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage:
				actorBufBase = new ActorBufAttachBuf2SrcActorOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill:
				actorBufBase = new ActorBufAttachBuf2SrcActorBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorImm:
				actorBufBase = new ActorBufAttachBuf2SrcActorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByOtherCharacterSkillCDNum:
				actorBufBase = new ActorBufPropertiesModifyCombatByOtherCharacterSkillCDNum(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnExtraAction:
				actorBufBase = new ActorBufAttachBuf4SelfOnExtraAction(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnExtraActive:
				actorBufBase = new ActorBufAttachBuf4SelfOnExtraActive(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PauseBufTicking:
				actorBufBase = new ActorBufPauseBufTicking(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerBuffAfterCastSkill:
				actorBufBase = new ActorBufTriggerBuffAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert4SelfFromCooperateAfterCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvert4SelfFromCooperateAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddAnger4MyAngerSkillImm:
				actorBufBase = new ActorBufAddAnger4MyAngerSkillImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraSkillListActionEnd:
				actorBufBase = new ActorBufExtraSkillListActionEnd(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillTypeVersion2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillImmVersion2:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillImmVersion2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufReplaceBufBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraActive2Other:
				actorBufBase = new ActorBufExtraActive2Other(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraActive2OtherImm:
				actorBufBase = new ActorBufExtraActive2OtherImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerOnlyByTriggerBuff:
				actorBufBase = new ActorBufTriggerOnlyByTriggerBuff(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill:
				actorBufBase = new ActorBufSummonWeatherBufAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe:
				actorBufBase = new ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_NoSensation:
				actorBufBase = new ActorBufNoSensation(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PreventDisperseBufProcessWithBufLevel:
				actorBufBase = new ActorBufPreventDisperseBufProcessWithBufLevel(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_KillMeOnStage:
				actorBufBase = new ActorBufKillMe(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkillAndBeforePosChange:
				actorBufBase = new ActorBufAttachBuf2SrcActorAfterCastSkillAndBeforePosChange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SkillCanBeATrigerSrcFinalDamageMult:
				actorBufBase = new ActorBufSkillCanBeATrigerSrcFinalDamageMult(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent:
				actorBufBase = new ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByStoreValueBuffPercentImm:
				actorBufBase = new ActorBufDamageBySelfByStoreValueBuffPercentImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StoreValueDamageValueChangeTo:
				actorBufBase = new ActorBufStoreValueDamageValueChangeTo(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StoreValueForShow:
				actorBufBase = new ActorBufStoreValueForShow(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfByMovePassThroughTargetImm:
				actorBufBase = new ActorBufAttachBuf4SelfByMovePassThroughTargetImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealBuffByMovePassThroughTargetImm:
				actorBufBase = new ActorBufStealBuffByMovePassThroughTargetImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget:
				actorBufBase = new ActorBufAttachBuf4SelfAfterCastSkillByDamangeTarget(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget:
				actorBufBase = new ActorBufStealBuffAfterCastSkillByDamangeTarget(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealBuffBySelfImm:
				actorBufBase = new ActorBufStealBuffBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySpecialActorImm:
				actorBufBase = new ActorBufAttachBufBySpecialActorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBySpecialActorImm:
				actorBufBase = new ActorBufCreateGroundBufBySpecialActorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBySelfImm:
				actorBufBase = new ActorBufCreateGroundBufBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill:
				actorBufBase = new ActorBufAttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill:
				actorBufBase = new ActorBufStealBuffByTeleportToFarPassThroughAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_MovementLimit:
				actorBufBase = new ActorBufMovementLimit(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfImm:
				actorBufBase = new ActorBufDisperseBufBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySpecialActorImm:
				actorBufBase = new ActorBufSummonFacilitiesBySpecialActorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySpecialActorImmV2:
				actorBufBase = new ActorBufSummonFacilitiesBySpecialActorImmV2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfByPosChange:
				actorBufBase = new ActorBufAttachBuf4SelfByPosChange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufByTargetImm:
				actorBufBase = new ActorBufAttachBufByTargetImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TurnBackTime:
				actorBufBase = new ActorBufTurnBackTime(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveTrigerCD4BufByBufIdImm:
				actorBufBase = new ActorBufRemoveTrigerCD4BufByBufIdImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget:
				actorBufBase = new ActorBufAttachBufBySelfAfterCastSkillByDamangeTarget(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufBeforeDamageBuffBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2:
				actorBufBase = new ActorBufAttachBufBeforeDamageBuffBeforeCastSkillV2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget:
				actorBufBase = new ActorBufAttachBufBySelfAfterCastSkillByKillTarget(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvertBySelfImm:
				actorBufBase = new ActorBufAttachBufOrConvertBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffImm:
				actorBufBase = new ActorBufDeleteFacilityAndGroundBuffImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage:
				actorBufBase = new ActorBufDeleteFacilityAndGroundBuffOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeBufLifetimeImm:
				actorBufBase = new ActorBufChangeBufLifetimeImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_LifetimeNotReduceAfterPostImm:
				actorBufBase = new ActorBufLifetimeNotReduceAfterPostImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RankUpBuf2OtherBufImm:
				actorBufBase = new ActorBufRankUpBuf2OtherBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExchangeHpImm:
				actorBufBase = new ActorBufExchangeHpImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfHurtAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForRhombus:
				actorBufBase = new ActorBufSummonFacilitieInSkillEdgeGridForRhombus(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForSquare:
				actorBufBase = new ActorBufSummonFacilitieInSkillEdgeGridForSquare(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RecalcMovePointImm:
				actorBufBase = new ActorBufRecalcMovePointImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Zoc:
				actorBufBase = new ActorBufZoc(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SkillBatchChange:
				actorBufBase = new ActorBufSkillBatchChange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ShieldHeal4SelfImm:
				actorBufBase = new ActorBufShieldHeal4SelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ShieldLifetimeChange4SelfImm:
				actorBufBase = new ActorBufShieldLifetimeChange4SelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ShieldHeal4SelfImmVersion2:
				actorBufBase = new ActorBufShieldHeal4SelfImmVersion2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddEnergy4MyFaBaoSkillImm:
				actorBufBase = new ActorBufAddEnergy4MyFaBaoSkillImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonDuplicatedActorOnStage:
				actorBufBase = new ActorBufSummonDuplicatedActorOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill:
				actorBufBase = new ActorBufSummonDuplicatedActorAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonWeatherBufOnStage:
				actorBufBase = new ActorBufSummonWeatherBufOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonEnclosureBufOnStage:
				actorBufBase = new ActorBufSummonEnclosureBufOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StoreValueofSpecialActorSkillParamImm:
				actorBufBase = new ActorBufStoreValueofSpecialActorSkillParamImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SetSkillParamofSkillIDByStoreValue:
				actorBufBase = new ActorBufSetSkillParamofSkillIDByStoreValue(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ArtifactActiveSkillImm:
				actorBufBase = new ActorBufRemoveCD4ArtifactActiveSkillImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealSpecialActorByHurtImm:
				actorBufBase = new ActorBufHealSpecialActorByHurtImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealBySelfByStoreValueBuffPercentImm:
				actorBufBase = new ActorBufHealBySelfByStoreValueBuffPercentImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeAllGroundImm:
				actorBufBase = new ActorBufChangeAllGroundImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddStoreValueBySpecialActorImm:
				actorBufBase = new ActorBufAddStoreValueBySpecialActorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill:
				actorBufBase = new ActorBufHealSpecialActorByHurtAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_MovementLimitToSpecialActor:
				actorBufBase = new ActorBufMovementLimitToSpecialActor(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByOtherCharacterProperties:
				actorBufBase = new ActorBufPropertiesModifyCombatByOtherCharacterProperties(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpecialShieldChangeImm:
				actorBufBase = new ActorBufSpecialShieldChangeImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfOnDeath:
				actorBufBase = new ActorBufSpreadBufBySelfOnDeath(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill:
				actorBufBase = new ActorBufDamageShareByOtherAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddEnergy4MyHuanShouImm:
				actorBufBase = new ActorBufAddEnergy4MyHuanShouImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill:
				actorBufBase = new ActorBufSummonFacilitiesOnGridSelectAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_MoveableExtraGrid:
				actorBufBase = new ActorBufMoveableExtraGrid(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerBuffBySelfOnStage:
				actorBufBase = new ActorBufTriggerBuffBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage4SelfOnFatigue:
				actorBufBase = new ActorBufDamage4SelfOnFatigue(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnShieldBreak:
				actorBufBase = new ActorBufAttachBuf4SelfOnShieldBreak(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachGridBuf:
				actorBufBase = new ActorBufAttachGridBuf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_NoSensationCategorySet:
				actorBufBase = new ActorBufNoSensationCategorySet(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveByDirImm:
				actorBufBase = new ActorBufPassiveMoveByDirImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfByShieldAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatBySrcMaxHp:
				actorBufBase = new ActorBufPropertiesModifyCombatBySrcMaxHp(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivertBufBySelfImm:
				actorBufBase = new ActorBufDivertBufBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivertBufBySelf4ActionInitiatorImm:
				actorBufBase = new ActorBufDivertBufBySelf4ActionInitiatorImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SyncHpBySelfImm:
				actorBufBase = new ActorBufSyncHpBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverHealPercent:
				actorBufBase = new ActorBufStoreValueBySkillCanBeATrigerOverHealPercent(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_YinYangDivertOnStage:
				actorBufBase = new ActorBufYinYangDivertOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterImm:
				actorBufBase = new ActorBufTransformToCharacterImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterBack:
				actorBufBase = new ActorBufTransformToCharacterBack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReplaceOnDeathWithBuf:
				actorBufBase = new ActorBufReplaceOnDeathWithBuf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterNewImm:
				actorBufBase = new ActorBufTransformToCharacterNewImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BounceFlyingObjectHit:
				actorBufBase = new ActorBufBounceFlyingObjectHit(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonImm:
				actorBufBase = new ActorBufSummonImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonBySrcImm:
				actorBufBase = new ActorBufSummonBySrcImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExchangeCdImm:
				actorBufBase = new ActorBufExchangeCdImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage:
				actorBufBase = new ActorBufAttachBufBySelfToFacilitieOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ShieldHealBySelfImm:
				actorBufBase = new ActorBufShieldHealBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBuffByMovePassThroughTargetImm:
				actorBufBase = new ActorBufAttachBuffByMovePassThroughTargetImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeMoralePointImm:
				actorBufBase = new ActorBufChangeMoralePointImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CooperateAttackHitAndAttachBuf:
				actorBufBase = new ActorBufCooperateAttackHitAndAttachBuf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterNew:
				actorBufBase = new ActorBufTransformToCharacterNew(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonWeatherBufImm:
				actorBufBase = new ActorBufSummonWeatherBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonEnclosureBufImm:
				actorBufBase = new ActorBufSummonEnclosureBufImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Damage2Heal:
				actorBufBase = new ActorBufDamage2Heal(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeBufLifetimeWhenAttachBuf:
				actorBufBase = new ActorBufChangeBufLifetimeWhenAttachBuf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RankUpBuf2OtherBufWhenAttachBuf:
				actorBufBase = new ActorBufRankUpBuf2OtherBufWhenAttachBuf(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttackAndBounceFlyingObjectHit:
				actorBufBase = new ActorBufAttackAndBounceFlyingObjectHit(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddTempSkill:
				actorBufBase = new ActorBufAddTempSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraHpBar:
				actorBufBase = new ActorBufExtraHpBar(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeWeatherLifeTimeImm:
				actorBufBase = new ActorBufChangeWeatherLifeTimeImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeEnclosureLifeTimeImm:
				actorBufBase = new ActorBufChangeEnclosureLifeTimeImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraSkillRange:
				actorBufBase = new ActorBufExtraSkillRange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveImm:
				actorBufBase = new ActorBufPassiveMoveImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DirectionalChaos:
				actorBufBase = new ActorBufDirectionalChaos(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerBuffByCategoryImm:
				actorBufBase = new ActorBufTriggerBuffByCategoryImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverDamagePercent:
				actorBufBase = new ActorBufStoreValueBySkillCanBeATrigerOverDamagePercent(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_FixBufOnBufAttach:
				actorBufBase = new ActorBufFixBufOnBufAttach(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_MovementLimitBySpecialActor:
				actorBufBase = new ActorBufMovementLimitBySpecialActor(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage:
				actorBufBase = new ActorBufCreateGroundBufBetweenOwnerAndSrcOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcImm:
				actorBufBase = new ActorBufCreateGroundBufBetweenOwnerAndSrcImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage:
				actorBufBase = new ActorBufAttachBufBetweenMasterAndSummonsOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByStoreValueBuffPercentTriggerable:
				actorBufBase = new ActorBufDamageBySelfByStoreValueBuffPercentTriggerable(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageByTargetLocationAfterOtherCastSkill:
				actorBufBase = new ActorBufDamageByTargetLocationAfterOtherCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_UpdateTargetCollectorRange:
				actorBufBase = new ActorBufUpdateTargetCollectorRange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeMoveType:
				actorBufBase = new ActorBufChangeMoveType(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ShieldHeal4SelfOnOverHeal:
				actorBufBase = new ActorBufShieldHeal4SelfOnOverHeal(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill:
				actorBufBase = new ActorBufDamageBySelfByShieldBeforeCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill:
				actorBufBase = new ActorBufRemoveCD4TargetSwapSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AIMovementLimitToSourceActor:
				actorBufBase = new ActorBufAIMovementLimitToSourceActor(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RandomShiftSingleBySelfImm:
				actorBufBase = new ActorBufRandomShiftSingleBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetImm:
				actorBufBase = new ActorBufTeleportToRandomTargetImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BattleExpAddImm:
				actorBufBase = new ActorBufBattleExpAddImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DisperseBuf4SelfImm:
				actorBufBase = new ActorBufDisperseBuf4SelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill:
				actorBufBase = new ActorBufAttachBufToTeleportToFarPassThroughAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChangeBufAccumulateLevelImm:
				actorBufBase = new ActorBufChangeBufAccumulateLevelImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillVertexGrid:
				actorBufBase = new ActorBufSummonFacilitieInSkillVertexGrid(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilityImm:
				actorBufBase = new ActorBufSummonFacilityImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerFacilitieInTargetRangeImm:
				actorBufBase = new ActorBufTriggerFacilitieInTargetRangeImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SyncBufBySelfImm:
				actorBufBase = new ActorBufSyncBufBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraFogVisualFieldRange:
				actorBufBase = new ActorBufExtraFogVisualFieldRange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ClearFogInRange:
				actorBufBase = new ActorBufClearFogInRange(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExclusiveCooperateDefend:
				actorBufBase = new ActorBufExclusiveCooperateDefend(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetAfterOtherCastSkill:
				actorBufBase = new ActorBufTeleportToRandomTargetAfterOtherCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2:
				actorBufBase = new ActorBufAttachBufBySelfOnStageVersion2(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DepriveActionImm:
				actorBufBase = new ActorBufDepriveActionImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill:
				actorBufBase = new ActorBufAddOtherSkillCDAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealGroundBySelfImm:
				actorBufBase = new ActorBufStealGroundBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StealAngerBySelfImm:
				actorBufBase = new ActorBufStealAngerBySelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfToDirectionAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForDir:
				actorBufBase = new ActorBufSummonFacilitieInSkillEdgeGridForDir(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfWithTargetsImm:
				actorBufBase = new ActorBufPassiveMoveBySelfWithTargetsImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOnBufAttach:
				actorBufBase = new ActorBufAttachBufOnBufAttach(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufOnBufDisperse:
				actorBufBase = new ActorBufAttachBufOnBufDisperse(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ActorShareHp:
				actorBufBase = new ActorBufActorShareHp(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_BanCDByBuffLevel:
				actorBufBase = new ActorBufBanCDByBuffLevel(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByCustomLevel:
				actorBufBase = new ActorBufPropertiesModifyCombatByCustomLevel(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DetachBufBySelfOnStage:
				actorBufBase = new ActorBufDetachBufBySelfOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4CurActiveSkillImm:
				actorBufBase = new ActorBufRemoveCD4CurActiveSkillImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillFromMoveGrids:
				actorBufBase = new ActorBufStoreValueBySkillFromMoveGrids(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillByMoveGridsOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_GridBurstImm:
				actorBufBase = new ActorBufGridBurstImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ConPassiveMoveAfterCastSkill:
				actorBufBase = new ActorBufConPassiveMoveAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillTerminalGridForDir:
				actorBufBase = new ActorBufSummonFacilitieInSkillTerminalGridForDir(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_FixedAttackDirOnStage:
				actorBufBase = new ActorBufFixedAttackDirOnStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraActiveSelfImm:
				actorBufBase = new ActorBufExtraActiveSelfImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivideMapAura:
				actorBufBase = new ActorBufDivideMapAura(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill:
				actorBufBase = new ActorBufDamageByFixedLocationAfterOtherCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_TriggerGarrisonAttack:
				actorBufBase = new ActorBufTriggerGarrisonAttack(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DodgeAOE:
				actorBufBase = new ActorBufDodgeAOE(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RetreatOnTwoStage:
				actorBufBase = new ActorBufRetreatOnTwoStage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RandomBounceFlyingObjectHit:
				actorBufBase = new ActorBufRandomBounceFlyingObjectHit(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReverseMoralePointImm:
				actorBufBase = new ActorBufReverseMoralePointImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Replace4Self2facilitiesImm:
				actorBufBase = new ActorBufReplace4Self2FacilitiesImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_Replace4Self2CharactersImm:
				actorBufBase = new ActorBufReplace4Self2CharactersImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DepriveSummonBySelfAfterCastSkill:
				actorBufBase = new ActorBufDepriveSummonBySelfAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ReverseMoralePointPositiveAndNegativeImm:
				actorBufBase = new ActorBufReverseMoralePointPositiveAndNegativeImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DivideMapAuraFixedDir:
				actorBufBase = new ActorBufDivideMapAuraFixedDir(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_SummonFacilityByShapeImm:
				actorBufBase = new ActorBufSummonFacilityByShapeImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_RecordDirectionAfterCastSkill:
				actorBufBase = new ActorBufRecordDirectionAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_PreventDeleteFacilitie:
				actorBufBase = new ActorBufPreventDeleteFacilitie(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AddOriginalSkillCDImm:
				actorBufBase = new ActorBufAddOriginalSkillCDImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ChainDamage:
				actorBufBase = new ActorBufChainDamage(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_IgnoreFacility:
				actorBufBase = new ActorBufIgnoreFacility(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill:
				actorBufBase = new ActorBufDamageByTargetLocationWithSwitchAfterOtherCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_DamageBySelfToTargetSummonsAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfToTargetSummonsAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_ExtraActiveSelfNewImm:
				actorBufBase = new ActorBufExtraActiveSelfNewImm(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_LingMaiGuanZhu:
				actorBufBase = new ActorBufLingMaiGuanZhu(_1, configDataActorBufInfo, _1, _1);
				break;
			case BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill:
				actorBufBase = new ActorBufAttachBufBySuccessiveSkillAfterCastSkill(_1, configDataActorBufInfo, _1, _1);
				break;
			}
		}
		if (actorBufBase != null)
		{
			actorBufBase._0024uK(_1, _1, _1, _1, _1);
			actorBufBase._0024UK();
		}
		return actorBufBase;
	}
}
