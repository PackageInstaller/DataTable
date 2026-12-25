using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorBufFactory
{
	public static ActorBufBase _0024YO(int p1, int p2, int p3, int p4, BufSrcType p5, BattleActorChar p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9)
	{
		ActorBufBase actorBufBase = null;
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
		if (configDataActorBufInfo != null)
		{
			switch (configDataActorBufInfo.FuncType)
			{
			case BufFuncType.BufFuncType_Common:
				actorBufBase = new ActorBufPropertiesModify(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CooperateAttack:
				actorBufBase = new ActorBufCooperateAttack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CooperateDefend:
				actorBufBase = new ActorBufCooperateDefend(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReduceCooperateDefend:
				actorBufBase = new ActorBufReduceCooperateDefend(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Aura:
				actorBufBase = new ActorBufAura(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CreateAreaBySelfLocation:
				actorBufBase = new ActorBufCreateAreaBySelfLocation(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Pack:
				actorBufBase = new ActorBufPack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SkillSignChange:
				actorBufBase = new ActorBufSkillSignChange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SignChange:
				actorBufBase = new ActorBufSignChange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Immune:
				actorBufBase = new ActorBufImmune(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal2Damage:
				actorBufBase = new ActorBufHeal2Damage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnStage:
				actorBufBase = new ActorBufAttachBuf4SelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfOnStage:
				actorBufBase = new ActorBufAttachBufBySelf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBuf4SelfOnStage:
				actorBufBase = new ActorBufDisperseBuf4Self(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill:
				actorBufBase = new ActorBufDuplicateBufBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivertBufBeforeCastSkill:
				actorBufBase = new ActorBufDivertBufBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivertBufAfterCastSkill:
				actorBufBase = new ActorBufDivertBufAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivertBufBySelfOnStage:
				actorBufBase = new ActorBufDivertBufBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill:
				actorBufBase = new ActorBufDivertBuf2SrcActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DuplicateBufAfterCastSkill:
				actorBufBase = new ActorBufDuplicateBufAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufDuplicateBufBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DuplicateBufBySelfImm:
				actorBufBase = new ActorBufDuplicateBufBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill:
				actorBufBase = new ActorBufStealBufFromOpponentsBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill:
				actorBufBase = new ActorBufStealBufFromOpponentsAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfOnStage:
				actorBufBase = new ActorBufDisperseBufBySelf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttackTypeExchange:
				actorBufBase = new ActorBufAttackTypeExchange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombat:
				actorBufBase = new ActorBufPropertiesModifyCombat(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatConversion:
				actorBufBase = new ActorBufPropertiesModifyCombatConversion(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatConversionBySrcActor:
				actorBufBase = new ActorBufPropertiesModifyCombatConversionBySrcActor(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByHpLoss:
				actorBufBase = new ActorBufPropertiesModifyCombatByHpLoss(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByMoveDistanceOnlyAttacker:
				actorBufBase = new ActorBufPropertiesModifyCombatByMoveDistanceOnlyAttacker(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByTargetDistance:
				actorBufBase = new ActorBufPropertiesModifyCombatByTargetDistance(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillType(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillId(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillIdImm:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillIdImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4CurActiveSkill:
				actorBufBase = new ActorBufRemoveCD4CurActiveSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_GotoOrgPosition:
				actorBufBase = new ActorBufGotoOrgPosition(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExchangePosition:
				actorBufBase = new ActorBufExchangePosition(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufBeforeCastSkill:
				actorBufBase = new ActorBufDisperseBufBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufAfterCastSkill:
				actorBufBase = new ActorBufDisperseBufAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealBySelfBeforeCastSkill:
				actorBufBase = new ActorBufHealBySelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealBySelfAfterCastSkill:
				actorBufBase = new ActorBufHealBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfBeforeCastSkill:
				actorBufBase = new ActorBufDamageBySelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill:
				actorBufBase = new ActorBufDamageBySpecialActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySpecialActorImm:
				actorBufBase = new ActorBufDamageBySpecialActorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill:
				actorBufBase = new ActorBufDamage2OpponentsBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill:
				actorBufBase = new ActorBufDamage2OpponentsAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkill:
				actorBufBase = new ActorBufAttachBufAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2:
				actorBufBase = new ActorBufAttachBufAfterCastSkillVersion2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkillStage2:
				actorBufBase = new ActorBufAttachBufAfterCastSkillStage2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack:
				actorBufBase = new ActorBufAttachBuf4SelfBeforeAttack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack:
				actorBufBase = new ActorBufAttachBuf4SelfAfterAttack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Bloodsuck:
				actorBufBase = new ActorBufBloodsuck(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BloodSuckImm:
				actorBufBase = new ActorBufBloodsuckImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Rebound:
				actorBufBase = new ActorBufRebound(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufBySelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufAttachBufBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill:
				actorBufBase = new ActorBufAttachBufByTargetAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill:
				actorBufBase = new ActorBufAttachBufBySpecialActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufByTargetOnStage:
				actorBufBase = new ActorBufAttachBufByTargetOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage:
				actorBufBase = new ActorBufAttachBufBySpecialActorOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill:
				actorBufBase = new ActorBufDisperseBufBySelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufDisperseBufBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill:
				actorBufBase = new ActorBufDisperseBufByTargetAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal4SelfOnStage:
				actorBufBase = new ActorBufHeal4Self(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage4SelfOnStage:
				actorBufBase = new ActorBufDamage4Self(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealBySelfOnStage:
				actorBufBase = new ActorBufHealBySelf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage:
				actorBufBase = new ActorBufHealBySelfAndFacilitie(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemainMovepointTransfer2MovepointMax:
				actorBufBase = new ActorBufRemainMovepointTransfer2MovepointMax(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill:
				actorBufBase = new ActorBufHeal4SelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal4SelfAfterCastSkill:
				actorBufBase = new ActorBufHeal4SelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage4SelfImm:
				actorBufBase = new ActorBufDamage4SelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage4ActionInitiatorImm:
				actorBufBase = new ActorBufDamage4ActionInitiatorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill:
				actorBufBase = new ActorBufDamage4SelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage4SelfAfterCastSkill:
				actorBufBase = new ActorBufDamage4SelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CastSkillBySelfOnSelfDead:
				actorBufBase = new ActorBufCastSkillBySelfOnSelfDead(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDead:
				actorBufBase = new ActorBufAttachBuf4SelfOnOtherDead(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfOnStage:
				actorBufBase = new ActorBufDamageBySelf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySPLandOnStage:
				actorBufBase = new ActorBufDamageBySPLandOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfImm:
				actorBufBase = new ActorBufDamageBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill:
				actorBufBase = new ActorBufHeal2OpponentsAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealByTargetAfterCastSkill:
				actorBufBase = new ActorBufHealByTargetAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealByTargetOnStage:
				actorBufBase = new ActorBufHealByTargetOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealBySpecialActorOnStage:
				actorBufBase = new ActorBufHealBySpecialActorOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageByTargetAfterCastSkill:
				actorBufBase = new ActorBufDamageByTargetAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageByTargetImm:
				actorBufBase = new ActorBufDamageByTargetImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraMove:
				actorBufBase = new ActorBufExtraMove(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraMoveVersion2:
				actorBufBase = new ActorBufExtraMoveVersion2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraAction:
				actorBufBase = new ActorBufExtraAction(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ModifyP1OnExtraAction:
				actorBufBase = new ActorBufModifyP1OnExtraAction(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability:
				actorBufBase = new ActorBufAttachBufAfterCastSkill2Probability(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealSource2Damage:
				actorBufBase = new ActorBufHealSource2Damage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange:
				actorBufBase = new ActorBufAttachBufAfterCastSkillByDamage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonOnStage:
				actorBufBase = new ActorBufSummon(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonAfterCastSkill:
				actorBufBase = new ActorBufSummonAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonByTargetAfterCastSkill:
				actorBufBase = new ActorBufSummonByTargetAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufImm:
				actorBufBase = new ActorBufAttachBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufImm:
				actorBufBase = new ActorBufDisperseBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DetachBufImm:
				actorBufBase = new ActorBufDetachBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4Self:
				actorBufBase = new ActorBufAttachBuf4Self(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBuf4Self:
				actorBufBase = new ActorBufDisperseBuf4Self(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2Opponents:
				actorBufBase = new ActorBufAttachBuf2Opponents(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2OpponentsOnDeath:
				actorBufBase = new ActorBufAttachBuf2OpponentsOnDeath(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2MyKillerOnDeath:
				actorBufBase = new ActorBufAttachBuf2MyKillerOnDeath(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBuf2Opponents:
				actorBufBase = new ActorBufDisperseBuf2Opponents(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceByAttrOnStage:
				actorBufBase = new ActorBufReplaceByAttr(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BloodsuckBySelf:
				actorBufBase = new ActorBufBloodsuckBySelf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill:
				actorBufBase = new ActorBufReplaceBufBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceBufAfterCastSkill:
				actorBufBase = new ActorBufReplaceBufAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceBufImm:
				actorBufBase = new ActorBufReplaceBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceBufImmVersion2:
				actorBufBase = new ActorBufReplaceBufImmVersion2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReviveAfterDead:
				actorBufBase = new ActorBufReviveAfterDead(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilityOnStage:
				actorBufBase = new ActorBufSummonFacilityOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage:
				actorBufBase = new ActorBufSummonFacilityBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySelfImm:
				actorBufBase = new ActorBufSummonFacilitiesBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill:
				actorBufBase = new ActorBufSummonFacilityBySelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DeleteFacilityBySelfImm:
				actorBufBase = new ActorBufDeleteFacilityBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BanSpecificActiveSkill:
				actorBufBase = new ActorBufBanSpecificActiveSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BanSpecificActiveSkillBySkillGroup:
				actorBufBase = new ActorBufBanSpecificActiveSkillBySkillGroup(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReviveAfterDeadWithSlaver:
				actorBufBase = new ActorBufReviveAfterDeadWithSlaver(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceOnMasterRevive:
				actorBufBase = new ActorBufReplaceOnMasterRevive(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_MirrorSkill:
				actorBufBase = new ActorBufMirrorSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RetreatImm:
				actorBufBase = new ActorBufRetreatImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeTeam:
				actorBufBase = new ActorBufChangeTeam(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillImm:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerSrcFacilitieImm:
				actorBufBase = new ActorBufTriggerSrcFacilitieImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerFacilitieImm:
				actorBufBase = new ActorBufTriggerFacilitieImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeFacilitieStateOnGroundBuf:
				actorBufBase = new ActorBufChangeFacilitieStateOnGroundBuf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByMoveDistance:
				actorBufBase = new ActorBufDamageBySelfByMoveDistance(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CostSelfHpBeforeCastSkill:
				actorBufBase = new ActorBufCostSelfHpBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CostSelfHpAfterCastSkill:
				actorBufBase = new ActorBufCostSelfHpAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CostSelfHpImm:
				actorBufBase = new ActorBufCostSelfHpImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvertBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvertAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage:
				actorBufBase = new ActorBufAttachBufOrConvert4SelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvert2SrcActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvert2SrcActorBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveFacilitieAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveFacilitieAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfImm:
				actorBufBase = new ActorBufPassiveMoveBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfOnStage:
				actorBufBase = new ActorBufPassiveMoveBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetAfterCastSkill:
				actorBufBase = new ActorBufTeleportToRandomTargetAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetOnStage:
				actorBufBase = new ActorBufTeleportToRandomTargetOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill:
				actorBufBase = new ActorBufTeleportOpponentsNearSelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill:
				actorBufBase = new ActorBufSpreadBufBySelfBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufSpreadBufBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfOnStage:
				actorBufBase = new ActorBufSpreadBufBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill:
				actorBufBase = new ActorBufSpreadBufByOpponentAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelf:
				actorBufBase = new ActorBufSpreadBufBySelf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfImm:
				actorBufBase = new ActorBufSpreadBufBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RandomShiftSingleBySelfOnStage:
				actorBufBase = new ActorBufRandomShiftSingleBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill:
				actorBufBase = new ActorBufRandomShiftSingleAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveByTargetAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill:
				actorBufBase = new ActorBufReduceBufLvlAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReduceBufLvlImm:
				actorBufBase = new ActorBufReduceBufLvlImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReduceBufLvlOnStage:
				actorBufBase = new ActorBufReduceBufLvlOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillByPetsOnStage:
				actorBufBase = new ActorBufRemove4ActiveSkillByPetsOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill:
				actorBufBase = new ActorBufAddAnger4CurActiveSkillAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill:
				actorBufBase = new ActorBufRemoveCD4CurActiveAOESkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill:
				actorBufBase = new ActorBufReplaceOtherBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage:
				actorBufBase = new ActorBufReplaceOtherBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceOnDeath:
				actorBufBase = new ActorBufReplaceOnDeath(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Replace4SelfImm:
				actorBufBase = new ActorBufReplace4SelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraSkill:
				actorBufBase = new ActorBufExtraSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfFromCooperateAfterCastSkill:
				actorBufBase = new ActorBufAttachBuf4SelfFromCooperateAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByOtherCharacter:
				actorBufBase = new ActorBufPropertiesModifyCombatByOtherCharacter(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReviveAfterDeadFinal:
				actorBufBase = new ActorBufReviveAfterDeadFinal(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatBySrcHpLoss:
				actorBufBase = new ActorBufPropertiesModifyCombatBySrcHpLoss(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatBySrcHpRemain:
				actorBufBase = new ActorBufPropertiesModifyCombatBySrcHpRemain(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CreateSPLandformAfterCastSkill:
				actorBufBase = new ActorBufCreateSPLandformAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CreateSPLandformByMove:
				actorBufBase = new ActorBufCreateSPLandformByMove(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealBySelfImm:
				actorBufBase = new ActorBufHealBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_MetamorphosisImm:
				actorBufBase = new ActorBufMetamorphosisImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BanlanceHpOnStage:
				actorBufBase = new ActorBufBanlanceHpOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill:
				actorBufBase = new ActorBufDamageSrcActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill:
				actorBufBase = new ActorBufDisperseSrcActorBufAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseSrcActorBufOnStage:
				actorBufBase = new ActorBufDisperseSrcActorBufOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseSrcActorBufImm:
				actorBufBase = new ActorBufDisperseSrcActorBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufAfterRevive:
				actorBufBase = new ActorBufAttachBufAfterRevive(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage:
				actorBufBase = new ActorBufBanlanceHpAndHealByMagitAttackOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill:
				actorBufBase = new ActorBufHeal4SelfBySrcActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveByMoveDistanceAfterCastSkill:
				actorBufBase = new ActorBufPassiveMoveByMoveDistanceAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByBufCategorySet:
				actorBufBase = new ActorBufPropertiesModifyCombatByBufCategorySet(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ProvideExtraBufWhenAttachBuf:
				actorBufBase = new ActorBufProvideExtraBufWhenAttachBuf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill:
				actorBufBase = new ActorBufHeal4SelfByHitNumberAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ImmuneSelectSrcActor:
				actorBufBase = new ActorBufImmuneSelectSrcActor(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByAttackTargetHpRemain:
				actorBufBase = new ActorBufPropertiesModifyCombatByAttackTargetHpRemain(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage:
				actorBufBase = new ActorBufHeal4SrcActorBySelf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement:
				actorBufBase = new ActorBufAttachBuf4SelfFromAccumulatedMovement(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CanGuardAttack:
				actorBufBase = new ActorBufCanGuardAttack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveGuardAttack:
				actorBufBase = new ActorBufPassiveGuardAttack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnDefaultActorActive:
				actorBufBase = new ActorBufAttachBuf4SelfOnDefaultActorActive(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill:
				actorBufBase = new ActorBufTriggerBuffBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerBuffImm:
				actorBufBase = new ActorBufTriggerBuffImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveActionInitiatorImm:
				actorBufBase = new ActorBufPassiveMoveActionInitiatorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDeadAndKillByMe:
				actorBufBase = new ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill:
				actorBufBase = new ActorBufAttachBuf2SrcActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage:
				actorBufBase = new ActorBufAttachBuf2SrcActorOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill:
				actorBufBase = new ActorBufAttachBuf2SrcActorBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorImm:
				actorBufBase = new ActorBufAttachBuf2SrcActorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByOtherCharacterSkillCDNum:
				actorBufBase = new ActorBufPropertiesModifyCombatByOtherCharacterSkillCDNum(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnExtraAction:
				actorBufBase = new ActorBufAttachBuf4SelfOnExtraAction(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnExtraActive:
				actorBufBase = new ActorBufAttachBuf4SelfOnExtraActive(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PauseBufTicking:
				actorBufBase = new ActorBufPauseBufTicking(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerBuffAfterCastSkill:
				actorBufBase = new ActorBufTriggerBuffAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvert4SelfFromCooperateAfterCastSkill:
				actorBufBase = new ActorBufAttachBufOrConvert4SelfFromCooperateAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddAnger4MyAngerSkillImm:
				actorBufBase = new ActorBufAddAnger4MyAngerSkillImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraSkillListActionEnd:
				actorBufBase = new ActorBufExtraSkillListActionEnd(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillBySkillTypeVersion2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillImmVersion2:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillImmVersion2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill:
				actorBufBase = new ActorBufReplaceBufBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraActive2Other:
				actorBufBase = new ActorBufExtraActive2Other(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraActive2OtherImm:
				actorBufBase = new ActorBufExtraActive2OtherImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerOnlyByTriggerBuff:
				actorBufBase = new ActorBufTriggerOnlyByTriggerBuff(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill:
				actorBufBase = new ActorBufSummonWeatherBufAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe:
				actorBufBase = new ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_NoSensation:
				actorBufBase = new ActorBufNoSensation(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PreventDisperseBufProcessWithBufLevel:
				actorBufBase = new ActorBufPreventDisperseBufProcessWithBufLevel(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_KillMeOnStage:
				actorBufBase = new ActorBufKillMe(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkillAndBeforePosChange:
				actorBufBase = new ActorBufAttachBuf2SrcActorAfterCastSkillAndBeforePosChange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SkillCanBeATrigerSrcFinalDamageMult:
				actorBufBase = new ActorBufSkillCanBeATrigerSrcFinalDamageMult(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent:
				actorBufBase = new ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByStoreValueBuffPercentImm:
				actorBufBase = new ActorBufDamageBySelfByStoreValueBuffPercentImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StoreValueDamageValueChangeTo:
				actorBufBase = new ActorBufStoreValueDamageValueChangeTo(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StoreValueForShow:
				actorBufBase = new ActorBufStoreValueForShow(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfByMovePassThroughTargetImm:
				actorBufBase = new ActorBufAttachBuf4SelfByMovePassThroughTargetImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealBuffByMovePassThroughTargetImm:
				actorBufBase = new ActorBufStealBuffByMovePassThroughTargetImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget:
				actorBufBase = new ActorBufAttachBuf4SelfAfterCastSkillByDamangeTarget(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget:
				actorBufBase = new ActorBufStealBuffAfterCastSkillByDamangeTarget(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealBuffBySelfImm:
				actorBufBase = new ActorBufStealBuffBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySpecialActorImm:
				actorBufBase = new ActorBufAttachBufBySpecialActorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBySpecialActorImm:
				actorBufBase = new ActorBufCreateGroundBufBySpecialActorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBySelfImm:
				actorBufBase = new ActorBufCreateGroundBufBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill:
				actorBufBase = new ActorBufAttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill:
				actorBufBase = new ActorBufStealBuffByTeleportToFarPassThroughAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_MovementLimit:
				actorBufBase = new ActorBufMovementLimit(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBufBySelfImm:
				actorBufBase = new ActorBufDisperseBufBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySpecialActorImm:
				actorBufBase = new ActorBufSummonFacilitiesBySpecialActorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesBySpecialActorImmV2:
				actorBufBase = new ActorBufSummonFacilitiesBySpecialActorImmV2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfByPosChange:
				actorBufBase = new ActorBufAttachBuf4SelfByPosChange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufByTargetImm:
				actorBufBase = new ActorBufAttachBufByTargetImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TurnBackTime:
				actorBufBase = new ActorBufTurnBackTime(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveTrigerCD4BufByBufIdImm:
				actorBufBase = new ActorBufRemoveTrigerCD4BufByBufIdImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget:
				actorBufBase = new ActorBufAttachBufBySelfAfterCastSkillByDamangeTarget(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill:
				actorBufBase = new ActorBufAttachBufBeforeDamageBuffBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2:
				actorBufBase = new ActorBufAttachBufBeforeDamageBuffBeforeCastSkillV2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget:
				actorBufBase = new ActorBufAttachBufBySelfAfterCastSkillByKillTarget(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOrConvertBySelfImm:
				actorBufBase = new ActorBufAttachBufOrConvertBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffImm:
				actorBufBase = new ActorBufDeleteFacilityAndGroundBuffImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage:
				actorBufBase = new ActorBufDeleteFacilityAndGroundBuffOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeBufLifetimeImm:
				actorBufBase = new ActorBufChangeBufLifetimeImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_LifetimeNotReduceAfterPostImm:
				actorBufBase = new ActorBufLifetimeNotReduceAfterPostImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RankUpBuf2OtherBufImm:
				actorBufBase = new ActorBufRankUpBuf2OtherBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExchangeHpImm:
				actorBufBase = new ActorBufExchangeHpImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfHurtAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForRhombus:
				actorBufBase = new ActorBufSummonFacilitieInSkillEdgeGridForRhombus(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForSquare:
				actorBufBase = new ActorBufSummonFacilitieInSkillEdgeGridForSquare(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RecalcMovePointImm:
				actorBufBase = new ActorBufRecalcMovePointImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Zoc:
				actorBufBase = new ActorBufZoc(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SkillBatchChange:
				actorBufBase = new ActorBufSkillBatchChange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ShieldHeal4SelfImm:
				actorBufBase = new ActorBufShieldHeal4SelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ShieldLifetimeChange4SelfImm:
				actorBufBase = new ActorBufShieldLifetimeChange4SelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ShieldHeal4SelfImmVersion2:
				actorBufBase = new ActorBufShieldHeal4SelfImmVersion2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddEnergy4MyFaBaoSkillImm:
				actorBufBase = new ActorBufAddEnergy4MyFaBaoSkillImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonDuplicatedActorOnStage:
				actorBufBase = new ActorBufSummonDuplicatedActorOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill:
				actorBufBase = new ActorBufSummonDuplicatedActorAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonWeatherBufOnStage:
				actorBufBase = new ActorBufSummonWeatherBufOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonEnclosureBufOnStage:
				actorBufBase = new ActorBufSummonEnclosureBufOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StoreValueofSpecialActorSkillParamImm:
				actorBufBase = new ActorBufStoreValueofSpecialActorSkillParamImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SetSkillParamofSkillIDByStoreValue:
				actorBufBase = new ActorBufSetSkillParamofSkillIDByStoreValue(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ArtifactActiveSkillImm:
				actorBufBase = new ActorBufRemoveCD4ArtifactActiveSkillImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealSpecialActorByHurtImm:
				actorBufBase = new ActorBufHealSpecialActorByHurtImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealBySelfByStoreValueBuffPercentImm:
				actorBufBase = new ActorBufHealBySelfByStoreValueBuffPercentImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeAllGroundImm:
				actorBufBase = new ActorBufChangeAllGroundImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddStoreValueBySpecialActorImm:
				actorBufBase = new ActorBufAddStoreValueBySpecialActorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill:
				actorBufBase = new ActorBufHealSpecialActorByHurtAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_MovementLimitToSpecialActor:
				actorBufBase = new ActorBufMovementLimitToSpecialActor(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByOtherCharacterProperties:
				actorBufBase = new ActorBufPropertiesModifyCombatByOtherCharacterProperties(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpecialShieldChangeImm:
				actorBufBase = new ActorBufSpecialShieldChangeImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SpreadBufBySelfOnDeath:
				actorBufBase = new ActorBufSpreadBufBySelfOnDeath(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill:
				actorBufBase = new ActorBufDamageShareByOtherAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddEnergy4MyHuanShouImm:
				actorBufBase = new ActorBufAddEnergy4MyHuanShouImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill:
				actorBufBase = new ActorBufSummonFacilitiesOnGridSelectAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_MoveableExtraGrid:
				actorBufBase = new ActorBufMoveableExtraGrid(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerBuffBySelfOnStage:
				actorBufBase = new ActorBufTriggerBuffBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage4SelfOnFatigue:
				actorBufBase = new ActorBufDamage4SelfOnFatigue(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuf4SelfOnShieldBreak:
				actorBufBase = new ActorBufAttachBuf4SelfOnShieldBreak(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachGridBuf:
				actorBufBase = new ActorBufAttachGridBuf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_NoSensationCategorySet:
				actorBufBase = new ActorBufNoSensationCategorySet(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveByDirImm:
				actorBufBase = new ActorBufPassiveMoveByDirImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfByShieldAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatBySrcMaxHp:
				actorBufBase = new ActorBufPropertiesModifyCombatBySrcMaxHp(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivertBufBySelfImm:
				actorBufBase = new ActorBufDivertBufBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivertBufBySelf4ActionInitiatorImm:
				actorBufBase = new ActorBufDivertBufBySelf4ActionInitiatorImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SyncHpBySelfImm:
				actorBufBase = new ActorBufSyncHpBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverHealPercent:
				actorBufBase = new ActorBufStoreValueBySkillCanBeATrigerOverHealPercent(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_YinYangDivertOnStage:
				actorBufBase = new ActorBufYinYangDivertOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterImm:
				actorBufBase = new ActorBufTransformToCharacterImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterBack:
				actorBufBase = new ActorBufTransformToCharacterBack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReplaceOnDeathWithBuf:
				actorBufBase = new ActorBufReplaceOnDeathWithBuf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterNewImm:
				actorBufBase = new ActorBufTransformToCharacterNewImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BounceFlyingObjectHit:
				actorBufBase = new ActorBufBounceFlyingObjectHit(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonImm:
				actorBufBase = new ActorBufSummonImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonBySrcImm:
				actorBufBase = new ActorBufSummonBySrcImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExchangeCdImm:
				actorBufBase = new ActorBufExchangeCdImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage:
				actorBufBase = new ActorBufAttachBufBySelfToFacilitieOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ShieldHealBySelfImm:
				actorBufBase = new ActorBufShieldHealBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBuffByMovePassThroughTargetImm:
				actorBufBase = new ActorBufAttachBuffByMovePassThroughTargetImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeMoralePointImm:
				actorBufBase = new ActorBufChangeMoralePointImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CooperateAttackHitAndAttachBuf:
				actorBufBase = new ActorBufCooperateAttackHitAndAttachBuf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TransformToCharacterNew:
				actorBufBase = new ActorBufTransformToCharacterNew(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonWeatherBufImm:
				actorBufBase = new ActorBufSummonWeatherBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonEnclosureBufImm:
				actorBufBase = new ActorBufSummonEnclosureBufImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Damage2Heal:
				actorBufBase = new ActorBufDamage2Heal(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeBufLifetimeWhenAttachBuf:
				actorBufBase = new ActorBufChangeBufLifetimeWhenAttachBuf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RankUpBuf2OtherBufWhenAttachBuf:
				actorBufBase = new ActorBufRankUpBuf2OtherBufWhenAttachBuf(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttackAndBounceFlyingObjectHit:
				actorBufBase = new ActorBufAttackAndBounceFlyingObjectHit(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddTempSkill:
				actorBufBase = new ActorBufAddTempSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraHpBar:
				actorBufBase = new ActorBufExtraHpBar(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeWeatherLifeTimeImm:
				actorBufBase = new ActorBufChangeWeatherLifeTimeImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeEnclosureLifeTimeImm:
				actorBufBase = new ActorBufChangeEnclosureLifeTimeImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraSkillRange:
				actorBufBase = new ActorBufExtraSkillRange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveImm:
				actorBufBase = new ActorBufPassiveMoveImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DirectionalChaos:
				actorBufBase = new ActorBufDirectionalChaos(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerBuffByCategoryImm:
				actorBufBase = new ActorBufTriggerBuffByCategoryImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverDamagePercent:
				actorBufBase = new ActorBufStoreValueBySkillCanBeATrigerOverDamagePercent(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_FixBufOnBufAttach:
				actorBufBase = new ActorBufFixBufOnBufAttach(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_MovementLimitBySpecialActor:
				actorBufBase = new ActorBufMovementLimitBySpecialActor(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage:
				actorBufBase = new ActorBufCreateGroundBufBetweenOwnerAndSrcOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcImm:
				actorBufBase = new ActorBufCreateGroundBufBetweenOwnerAndSrcImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage:
				actorBufBase = new ActorBufAttachBufBetweenMasterAndSummonsOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByStoreValueBuffPercentTriggerable:
				actorBufBase = new ActorBufDamageBySelfByStoreValueBuffPercentTriggerable(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageByTargetLocationAfterOtherCastSkill:
				actorBufBase = new ActorBufDamageByTargetLocationAfterOtherCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_UpdateTargetCollectorRange:
				actorBufBase = new ActorBufUpdateTargetCollectorRange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeMoveType:
				actorBufBase = new ActorBufChangeMoveType(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ShieldHeal4SelfOnOverHeal:
				actorBufBase = new ActorBufShieldHeal4SelfOnOverHeal(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill:
				actorBufBase = new ActorBufDamageBySelfByShieldBeforeCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill:
				actorBufBase = new ActorBufRemoveCD4TargetSwapSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AIMovementLimitToSourceActor:
				actorBufBase = new ActorBufAIMovementLimitToSourceActor(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RandomShiftSingleBySelfImm:
				actorBufBase = new ActorBufRandomShiftSingleBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetImm:
				actorBufBase = new ActorBufTeleportToRandomTargetImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BattleExpAddImm:
				actorBufBase = new ActorBufBattleExpAddImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DisperseBuf4SelfImm:
				actorBufBase = new ActorBufDisperseBuf4SelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill:
				actorBufBase = new ActorBufAttachBufToTeleportToFarPassThroughAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChangeBufAccumulateLevelImm:
				actorBufBase = new ActorBufChangeBufAccumulateLevelImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillVertexGrid:
				actorBufBase = new ActorBufSummonFacilitieInSkillVertexGrid(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilityImm:
				actorBufBase = new ActorBufSummonFacilityImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerFacilitieInTargetRangeImm:
				actorBufBase = new ActorBufTriggerFacilitieInTargetRangeImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SyncBufBySelfImm:
				actorBufBase = new ActorBufSyncBufBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraFogVisualFieldRange:
				actorBufBase = new ActorBufExtraFogVisualFieldRange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ClearFogInRange:
				actorBufBase = new ActorBufClearFogInRange(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExclusiveCooperateDefend:
				actorBufBase = new ActorBufExclusiveCooperateDefend(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TeleportToRandomTargetAfterOtherCastSkill:
				actorBufBase = new ActorBufTeleportToRandomTargetAfterOtherCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2:
				actorBufBase = new ActorBufAttachBufBySelfOnStageVersion2(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DepriveActionImm:
				actorBufBase = new ActorBufDepriveActionImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill:
				actorBufBase = new ActorBufAddOtherSkillCDAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealGroundBySelfImm:
				actorBufBase = new ActorBufStealGroundBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StealAngerBySelfImm:
				actorBufBase = new ActorBufStealAngerBySelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfToDirectionAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForDir:
				actorBufBase = new ActorBufSummonFacilitieInSkillEdgeGridForDir(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PassiveMoveBySelfWithTargetsImm:
				actorBufBase = new ActorBufPassiveMoveBySelfWithTargetsImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOnBufAttach:
				actorBufBase = new ActorBufAttachBufOnBufAttach(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufOnBufDisperse:
				actorBufBase = new ActorBufAttachBufOnBufDisperse(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ActorShareHp:
				actorBufBase = new ActorBufActorShareHp(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_BanCDByBuffLevel:
				actorBufBase = new ActorBufBanCDByBuffLevel(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PropertiesModifyCombatByCustomLevel:
				actorBufBase = new ActorBufPropertiesModifyCombatByCustomLevel(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DetachBufBySelfOnStage:
				actorBufBase = new ActorBufDetachBufBySelfOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4CurActiveSkillImm:
				actorBufBase = new ActorBufRemoveCD4CurActiveSkillImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_StoreValueBySkillFromMoveGrids:
				actorBufBase = new ActorBufStoreValueBySkillFromMoveGrids(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage:
				actorBufBase = new ActorBufRemoveCD4ActiveSkillByMoveGridsOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_GridBurstImm:
				actorBufBase = new ActorBufGridBurstImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ConPassiveMoveAfterCastSkill:
				actorBufBase = new ActorBufConPassiveMoveAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilitieInSkillTerminalGridForDir:
				actorBufBase = new ActorBufSummonFacilitieInSkillTerminalGridForDir(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_FixedAttackDirOnStage:
				actorBufBase = new ActorBufFixedAttackDirOnStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraActiveSelfImm:
				actorBufBase = new ActorBufExtraActiveSelfImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivideMapAura:
				actorBufBase = new ActorBufDivideMapAura(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill:
				actorBufBase = new ActorBufDamageByFixedLocationAfterOtherCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_TriggerGarrisonAttack:
				actorBufBase = new ActorBufTriggerGarrisonAttack(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DodgeAOE:
				actorBufBase = new ActorBufDodgeAOE(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DodgeBySkillGroup:
				actorBufBase = new ActorBufDodgeBySkillGroup(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RetreatOnTwoStage:
				actorBufBase = new ActorBufRetreatOnTwoStage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RandomBounceFlyingObjectHit:
				actorBufBase = new ActorBufRandomBounceFlyingObjectHit(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReverseMoralePointImm:
				actorBufBase = new ActorBufReverseMoralePointImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Replace4Self2facilitiesImm:
				actorBufBase = new ActorBufReplace4Self2FacilitiesImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_Replace4Self2CharactersImm:
				actorBufBase = new ActorBufReplace4Self2CharactersImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DepriveSummonBySelfAfterCastSkill:
				actorBufBase = new ActorBufDepriveSummonBySelfAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ReverseMoralePointPositiveAndNegativeImm:
				actorBufBase = new ActorBufReverseMoralePointPositiveAndNegativeImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DivideMapAuraFixedDir:
				actorBufBase = new ActorBufDivideMapAuraFixedDir(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_SummonFacilityByShapeImm:
				actorBufBase = new ActorBufSummonFacilityByShapeImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_RecordDirectionAfterCastSkill:
				actorBufBase = new ActorBufRecordDirectionAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_PreventDeleteFacilitie:
				actorBufBase = new ActorBufPreventDeleteFacilitie(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AddOriginalSkillCDImm:
				actorBufBase = new ActorBufAddOriginalSkillCDImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ChainDamage:
				actorBufBase = new ActorBufChainDamage(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_IgnoreFacility:
				actorBufBase = new ActorBufIgnoreFacility(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill:
				actorBufBase = new ActorBufDamageByTargetLocationWithSwitchAfterOtherCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_DamageBySelfToTargetSummonsAfterCastSkill:
				actorBufBase = new ActorBufDamageBySelfToTargetSummonsAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_ExtraActiveSelfNewImm:
				actorBufBase = new ActorBufExtraActiveSelfNewImm(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_LingMaiGuanZhu:
				actorBufBase = new ActorBufLingMaiGuanZhu(p1, configDataActorBufInfo, p3, p4);
				break;
			case BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill:
				actorBufBase = new ActorBufAttachBufBySuccessiveSkillAfterCastSkill(p1, configDataActorBufInfo, p3, p4);
				break;
			}
		}
		if (actorBufBase != null)
		{
			actorBufBase._0024uK(p5, p6, p7, p8, p9);
			actorBufBase._0024UK();
		}
		return actorBufBase;
	}
}
